using Content.Server._Starlight.TextToSpeech;
using Content.Server.Power.Components;
using Content.Shared._Starlight.Radio;
using Content.Shared.GameTicking;
using Content.Shared.Radio.Components;

namespace Content.Server._Starlight.Radio.Systems;

public sealed partial class TelecomLogSystem : SharedTelecomLogSystem
{
    [Dependency] private SharedGameTicker _gameTicker = default!;

    [SubscribeLocalEvent]
    private void OnRadioSpoke(RadioSpokeEvent args)
    {
        // Long-range channels don't go through telecom servers
        if (args.Channel.LongRange)
            return;

        var mapId = Transform(args.RadioSource).MapID;
        MessageRecord? record = null;

        var query = EntityQueryEnumerator<TelecomLogComponent, EncryptionKeyHolderComponent, ApcPowerReceiverComponent, TransformComponent>();
        while (query.MoveNext(out var uid, out var log, out var keys, out var power, out var xform))
        {
            if (!log.Enabled || !power.Powered || xform.MapID != mapId || !keys.Channels.Contains(args.Channel.ID))
                continue;

            record ??= new MessageRecord(_gameTicker.RoundDuration(), args.Channel.ID, args.Speaker, args.Message.Text);
            AddMessage((uid, log), record.Value);
        }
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
