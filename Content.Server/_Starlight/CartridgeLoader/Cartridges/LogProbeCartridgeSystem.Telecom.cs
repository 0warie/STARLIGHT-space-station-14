using System.Linq;
using System.Text;
using Content.Server._Starlight.Language;
using Content.Server._Starlight.Radio.Components;
using Content.Server._Starlight.Radio.Systems;
using Content.Shared._Starlight.CartridgeLoader.Cartridges;
using Content.Shared._Starlight.Radio;
using Content.Shared.CartridgeLoader;
using Content.Shared.CartridgeLoader.Cartridges;
using Content.Shared.Database;
using Content.Shared.Paper;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

// ReSharper disable once CheckNamespace
namespace Content.Server.CartridgeLoader.Cartridges;

public sealed partial class LogProbeCartridgeSystem
{
    [Dependency] private IPrototypeManager _proto = default!;
    [Dependency] private TelecomLogSystem _telecomLog = default!;
    [Dependency] private LanguageSystem _language = default!;

    private bool TryScanTelecomServer(Entity<LogProbeCartridgeComponent> ent, CartridgeAfterInteractEvent args, EntityUid target)
    {
        if (!TryComp<TelecomLogComponent>(target, out var log))
            return false;

        _audio.PlayEntity(ent.Comp.SoundScan, args.InteractEvent.User, target);
        _popup.PopupCursor(Loc.GetString("log-probe-scan", ("device", target)), args.InteractEvent.User);

        ent.Comp.EntityName = Name(target);
        ent.Comp.PulledAccessLogs.Clear();
        ent.Comp.ScannedNanoChatData = null;
        ent.Comp.PulledTelecomLog = [.. _telecomLog.GetLog((target, log)).Select(r => AsHeardBy(args.InteractEvent.User, r))];
        ent.Comp.TelecomPage = int.MaxValue; // start on the newest page; GetTelecomPage clamps it

        UpdateUiState(ent, args.Loader);
        return true;
    }

    // Messages in a language the scanner doesn't understand come out garbled, as they did over the radio.
    private MessageRecord AsHeardBy(EntityUid user, MessageRecord record)
    {
        if (_language.CanUnderstand(user, record.Language) || _language.GetLanguagePrototype(record.Language) is not { } language)
            return record;

        return record with { Message = _language.ObfuscateSpeech(record.Message, language) };
    }

    private bool TryHandleTelecomMessage(Entity<LogProbeCartridgeComponent> ent, CartridgeMessageEvent args)
    {
        if (ent.Comp.PulledTelecomLog == null)
            return false;

        switch (args)
        {
            case LogProbeTelecomPageMessage page:
                ent.Comp.TelecomPage = page.Page;
                UpdateUiState(ent, GetEntity(args.LoaderUid));
                return true;
            case LogProbePrintMessage:
                PrintTelecomLog(ent, args.User);
                return true;
            default:
                return false;
        }
    }

    private TelecomLogPage? GetTelecomPage(LogProbeCartridgeComponent comp)
    {
        if (comp.PulledTelecomLog is not { } log)
            return null;

        var pageCount = Math.Max(1, (log.Count + TelecomLogPage.PageSize - 1) / TelecomLogPage.PageSize);
        comp.TelecomPage = Math.Clamp(comp.TelecomPage, 1, pageCount);

        var start = (comp.TelecomPage - 1) * TelecomLogPage.PageSize;
        var count = Math.Min(TelecomLogPage.PageSize, log.Count - start);
        return new TelecomLogPage(log.GetRange(start, count), start + 1, comp.TelecomPage, pageCount);
    }

    private void PrintTelecomLog(Entity<LogProbeCartridgeComponent> ent, EntityUid user)
    {
        if (GetTelecomPage(ent.Comp) is not { Messages.Count: > 0 } page || _timing.CurTime < ent.Comp.NextPrintAllowed)
            return;

        ent.Comp.NextPrintAllowed = _timing.CurTime + ent.Comp.PrintCooldown;

        var paper = Spawn(ent.Comp.PaperPrototype, _transform.GetMapCoordinates(user));
        _label.Label(paper, ent.Comp.EntityName);
        _audio.PlayEntity(ent.Comp.PrintSound, user, paper);
        _hands.PickupOrDrop(user, paper, checkActionBlocker: false);

        var from = page.FirstNumber;
        var to = page.FirstNumber + page.Messages.Count - 1;

        var builder = new StringBuilder();
        builder.AppendLine(Loc.GetString("log-probe-printout-device", ("name", ent.Comp.EntityName)));
        builder.AppendLine(Loc.GetString("log-probe-printout-radio-header", ("from", from), ("to", to)));
        for (var i = 0; i < page.Messages.Count; i++)
        {
            var record = page.Messages[i];

            // Paper is markup: escape so the [Channel] brackets and anything players typed show as text.
            builder.AppendLine(Loc.GetString("log-probe-printout-entry",
                ("number", from + i),
                ("time", record.FormatTime()),
                ("accessor", FormattedMessage.EscapeText(record.FormatText(_proto)))));
        }

        _paper.SetContent((paper, Comp<PaperComponent>(paper)), builder.ToString());

        _adminLogger.Add(LogType.EntitySpawn, LogImpact.Low, $"{ToPrettyString(user):user} printed out LogProbe radio logs #{from}-#{to} ({paper}) of {ent.Comp.EntityName}");
    }
}
