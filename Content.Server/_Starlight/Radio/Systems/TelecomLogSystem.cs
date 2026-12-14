using System.Linq;
using Content.Server._Starlight.Radio.Components;
using Content.Server._Starlight.TextToSpeech;
using Content.Server.Power.Components;
using Content.Server.Radio.EntitySystems;
using Content.Shared._Starlight.Radio;
using Content.Shared.Chat;
using Content.Shared.Emag.Systems;
using Content.Shared.GameTicking;
using Content.Shared.Radio.Components;

namespace Content.Server._Starlight.Radio.Systems;

public sealed partial class TelecomLogSystem : EntitySystem
{
    [Dependency] private SharedGameTicker _gameTicker = default!;
    [Dependency] private SharedAppearanceSystem _appearance = default!;
    [Dependency] private EmagSystem _emag = default!;
    [Dependency] private RadioSystem _radio = default!;

    [SubscribeLocalEvent]
    private void OnRadioSpoke(RadioSpokeEvent args)
    {
        // Long-range channels skip the telecom server entirely (see RadioSystem.SendRadioMessage).
        if (args.Channel.LongRange)
            return;

        var mapId = Transform(args.Source).MapID;
        MessageRecord? record = null; // built lazily, only if a server will log it

        // Same conditions as RadioSystem.HasActiveServer: same map, powered, holds the channel's key.
        var query = EntityQueryEnumerator<TelecomLogComponent, EncryptionKeyHolderComponent, ApcPowerReceiverComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var log, out var keys, out var power, out var xform))
        {
            if (!log.Enabled || !power.Powered || xform.MapID != mapId || !HasKey(keys, args.Channel.ID))
                continue;

            record ??= new MessageRecord(_gameTicker.RoundDuration(), args.Channel.ID, GetSpeakerName(args), args.Message.Text);
            AddMessage((uid, log), record.Value);
        }
    }

    // Emagging a server wipes its log, stops it logging for good and makes its steady lights flash red.
    [SubscribeLocalEvent]
    private void OnEmagged(Entity<TelecomLogComponent> ent, ref GotEmaggedEvent args)
    {
        if (!_emag.CompareFlag(args.Type, EmagType.Interaction)
            || _emag.CheckFlag(ent, EmagType.Interaction))
            return;

        ent.Comp.Enabled = false;
        ent.Comp.RadioLog.Clear();
        _appearance.SetData(ent, TelecomLogVisuals.Emagged, true);
        args.Handled = true;
    }

    public void AddMessage(Entity<TelecomLogComponent?> ent, MessageRecord record)
    {
        if (!Resolve(ent, ref ent.Comp))
            return;

        if (ent.Comp.RadioLog.Count >= ent.Comp.TelecomLogLimit)
            ent.Comp.RadioLog.Dequeue();

        ent.Comp.RadioLog.Enqueue(record);
    }

    public IReadOnlyCollection<MessageRecord> GetLog(Entity<TelecomLogComponent?> ent)
    {
        return Resolve(ent, ref ent.Comp, false) ? ent.Comp.RadioLog : [];
    }

    private static bool HasKey(EncryptionKeyHolderComponent keys, string channel)
    {
        return keys.Channels.Contains(channel) || keys.CustomChannels.Any(c => c.Id == channel);
    }

    // The name listeners heard, so voice masks and anonymous channels are respected.
    private string GetSpeakerName(RadioSpokeEvent args)
    {
        if (args.Channel.AnonymousAlias is { } alias)
            return _radio.ObfuscateName(alias, args.Source);

        var name = Name(args.Source);
        var nameEv = new TransformSpeakerNameEvent(args.Source, name);
        RaiseLocalEvent(args.Source, nameEv);
        return string.IsNullOrEmpty(nameEv.VoiceName) ? name : nameEv.VoiceName;
    }
}
