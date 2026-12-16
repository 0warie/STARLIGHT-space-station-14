using Content.Server._Starlight.Radio.Components;
using Content.Server._Starlight.TextToSpeech;
using Content.Server.Power.Components;
using Content.Shared._Starlight.Radio;
using Content.Shared.Emag.Systems;
using Content.Shared.GameTicking;
using Content.Shared.Radio.Components;

namespace Content.Server._Starlight.Radio.Systems;

public sealed partial class TelecomLogSystem : EntitySystem
{
    [Dependency] private SharedGameTicker _gameTicker = default!;
    [Dependency] private SharedAppearanceSystem _appearance = default!;
    [Dependency] private EmagSystem _emag = default!;

    [SubscribeLocalEvent]
    private void OnRadioSpoke(RadioSpokeEvent args)
    {
        // Long-range channels never go through a telecom server. Telecom-exempt radios (intercoms, handhelds) are still
        // logged: a server holding the key hears the channel like any headset does.
        if (args.Channel.LongRange)
            return;

        var mapId = Transform(args.RadioSource).MapID;
        MessageRecord? record = null;

        // Same conditions as RadioSystem.HasActiveServer: same map, powered, holds the channel's key.
        // Custom channels are skipped: SendCustomRadioMessage never raises RadioSpokeEvent.
        var query = EntityQueryEnumerator<TelecomLogComponent, EncryptionKeyHolderComponent, ApcPowerReceiverComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var log, out var keys, out var power, out var xform))
        {
            if (!log.Enabled || !power.Powered || xform.MapID != mapId || !keys.Channels.Contains(args.Channel.ID))
                continue;

            record ??= new MessageRecord(_gameTicker.RoundDuration(), args.Channel.ID, args.Speaker, args.Message.Text, args.Language.ID);
            AddMessage((uid, log), record.Value);
        }
    }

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
}
