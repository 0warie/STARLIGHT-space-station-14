using System.Linq;
using Content.Server._Starlight.Radio.Components;
using Content.Server._Starlight.TextToSpeech;
using Content.Server.Power.Components;
using Content.Server.Radio.EntitySystems;
using Content.Shared.Chat;
using Content.Shared.GameTicking;
using Content.Shared.Radio.Components;

namespace Content.Server._Starlight.Radio.Systems;

/// <summary>
/// Records radio messages onto every powered telecom server that relays the message's channel.
/// </summary>
public sealed partial class TelecomLogSystem : EntitySystem
{
    [Dependency] private SharedGameTicker _gameTicker = default!;
    [Dependency] private RadioSystem _radio = default!;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeLocalEvent<RadioSpokeEvent>(OnRadioSpoke);
    }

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

    /// <summary>
    /// Adds a message to the server's log, dropping the oldest once it is full.
    /// </summary>
    public void AddMessage(Entity<TelecomLogComponent?> ent, MessageRecord record)
    {
        if (!Resolve(ent, ref ent.Comp))
            return;

        if (ent.Comp.RadioLog.Count >= ent.Comp.TelecomLogLimit)
            ent.Comp.RadioLog.Dequeue();

        ent.Comp.RadioLog.Enqueue(record);
    }

    /// <summary>
    /// The server's logged messages, oldest first. Empty if it has no log.
    /// </summary>
    public IReadOnlyCollection<MessageRecord> GetLog(Entity<TelecomLogComponent?> ent)
    {
        return Resolve(ent, ref ent.Comp, false) ? ent.Comp.RadioLog : [];
    }

    private static bool HasKey(EncryptionKeyHolderComponent keys, string channel)
    {
        return keys.Channels.Contains(channel) || keys.CustomChannels.Any(c => c.Id == channel);
    }

    /// <summary>
    /// The name listeners heard, so voice masks and anonymous channels are respected.
    /// </summary>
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
