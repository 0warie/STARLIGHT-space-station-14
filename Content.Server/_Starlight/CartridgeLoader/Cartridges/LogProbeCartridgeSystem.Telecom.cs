using System.Text;
using Content.Server._Starlight.Radio.Components;
using Content.Server._Starlight.Radio.Systems;
using Content.Shared._Starlight.CartridgeLoader.Cartridges;
using Content.Shared.CartridgeLoader;
using Content.Shared.Database;
using Content.Shared.Paper;
using Content.Shared.Radio;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

// ReSharper disable once CheckNamespace
namespace Content.Server.CartridgeLoader.Cartridges;

public sealed partial class LogProbeCartridgeSystem
{
    [Dependency] private IPrototypeManager _proto = default!;
    [Dependency] private TelecomLogSystem _telecomLog = default!;

    private bool TryScanTelecomServer(Entity<LogProbeCartridgeComponent> ent, CartridgeAfterInteractEvent args, EntityUid target)
    {
        if (!TryComp<TelecomLogComponent>(target, out var log))
            return false;

        _audio.PlayEntity(ent.Comp.SoundScan, args.InteractEvent.User, target);
        _popup.PopupCursor(Loc.GetString("log-probe-scan", ("device", target)), args.InteractEvent.User);

        ent.Comp.EntityName = Name(target);
        ent.Comp.PulledAccessLogs.Clear();
        ent.Comp.ScannedNanoChatData = null;
        ent.Comp.PulledTelecomLog = [.. _telecomLog.GetLog((target, log))];

        UpdateUiState(ent, args.Loader);
        return true;
    }

    private void PrintTelecomLog(Entity<LogProbeCartridgeComponent> ent, LogProbePrintTelecomMessage msg)
    {
        if (ent.Comp.PulledTelecomLog is not { Count: > 0 } log || _timing.CurTime < ent.Comp.NextPrintAllowed)
            return;

        // The range comes from the client, so clamp it rather than trust it.
        var from = Math.Clamp(msg.From, 1, log.Count);
        var to = Math.Clamp(msg.To, from, Math.Min(log.Count, from + LogProbePrintTelecomMessage.MaxMessages - 1));

        ent.Comp.NextPrintAllowed = _timing.CurTime + ent.Comp.PrintCooldown;

        var paper = Spawn(ent.Comp.PaperPrototype, _transform.GetMapCoordinates(msg.User));
        _label.Label(paper, ent.Comp.EntityName);
        _audio.PlayEntity(ent.Comp.PrintSound, msg.User, paper);
        _hands.PickupOrDrop(msg.User, paper, checkActionBlocker: false);

        var builder = new StringBuilder();
        builder.AppendLine(Loc.GetString("log-probe-printout-device", ("name", ent.Comp.EntityName)));
        builder.AppendLine(Loc.GetString("log-probe-printout-radio-header", ("from", from), ("to", to)));
        for (var number = from; number <= to; number++)
        {
            var record = log[number - 1];
            var channel = _proto.TryIndex<RadioChannelPrototype>(record.Channel, out var proto)
                ? proto.LocalizedName
                : record.Channel.Id;

            var text = Loc.GetString("log-probe-radio-format",
                ("channel", channel),
                ("speaker", record.Speaker),
                ("message", record.Message));

            var time = TimeSpan.FromSeconds(Math.Truncate(record.MessageTime.TotalSeconds)).ToString();

            // Paper is markup: escape so the [Channel] brackets and anything players typed show as text.
            builder.AppendLine(Loc.GetString("log-probe-printout-entry",
                ("number", number),
                ("time", time),
                ("accessor", FormattedMessage.EscapeText(text))));
        }

        _paper.SetContent((paper, Comp<PaperComponent>(paper)), builder.ToString());

        _adminLogger.Add(LogType.EntitySpawn, LogImpact.Low, $"{ToPrettyString(msg.User):user} printed out LogProbe radio logs #{from}-#{to} ({paper}) of {ent.Comp.EntityName}");
    }
}
