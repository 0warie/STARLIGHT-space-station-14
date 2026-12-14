using Content.Client._Starlight.CartridgeLoader.Cartridges;
using Content.Shared._Starlight.CartridgeLoader.Cartridges;
using Content.Shared._Starlight.Radio;
using Content.Shared.Radio;
using Robust.Shared.Prototypes;

// ReSharper disable once CheckNamespace
namespace Content.Client.CartridgeLoader.Cartridges;

public sealed partial class LogProbeUiFragment
{
    [Dependency] private IPrototypeManager _proto = default!;

    private const int PageSize = LogProbePrintTelecomMessage.MaxMessages;

    /// <summary>
    /// Invoked with the current page's message range (1-based, inclusive) when printing a telecom log.
    /// </summary>
    public Action<int, int>? OnPrintTelecomPressed;

    private List<MessageRecord>? _telecomLog;
    private int _page = 1;

    private int PageCount => _telecomLog is { Count: > 0 } log ? (log.Count + PageSize - 1) / PageSize : 1;

    private void InitializeTelecom()
    {
        IoCManager.InjectDependencies(this);
        PrevPageButton.OnPressed += _ => SetPage(_page - 1);
        NextPageButton.OnPressed += _ => SetPage(_page + 1);
    }

    /// <summary>
    /// Switches the fragment to the telecom view if a server log was scanned, starting on the newest page.
    /// </summary>
    private bool TryShowTelecomLog(List<MessageRecord>? log)
    {
        _telecomLog = log;
        PageContainer.Visible = log != null;
        EntityName.Visible = log == null; // every server has the same long name and it overlaps the page controls
        LogScroll.HScrollEnabled = log == null; // telecom messages wrap instead
        if (log == null)
            return false;

        TitleLabel.Text = Loc.GetString("log-probe-header-telecom");
        ContentLabel.Text = Loc.GetString("log-probe-label-message");
        CardNumberLabel.Visible = false;
        PrintButton.Disabled = log.Count == 0;

        SetPage(PageCount);
        return true;
    }

    private void SetPage(int page)
    {
        _page = Math.Clamp(page, 1, PageCount);
        PrevPageButton.Disabled = _page <= 1;
        NextPageButton.Disabled = _page >= PageCount;
        PageLabel.Text = Loc.GetString("log-probe-page", ("page", _page), ("total", PageCount));
        DisplayTelecomLog();
    }

    private (int From, int To) PageRange()
    {
        return ((_page - 1) * PageSize + 1, Math.Min(_page * PageSize, _telecomLog?.Count ?? 0));
    }

    private void DisplayTelecomLog()
    {
        if (_telecomLog == null)
            return;

        ProbedDeviceContainer.RemoveAllChildren();

        var (from, to) = PageRange();
        for (var number = from; number <= to; number++)
        {
            var record = _telecomLog[number - 1];
            var channel = _proto.TryIndex<RadioChannelPrototype>(record.Channel, out var proto)
                ? proto.LocalizedName
                : record.Channel.Id;

            var text = Loc.GetString("log-probe-radio-format",
                ("channel", channel),
                ("speaker", record.Speaker),
                ("message", record.Message));

            var time = TimeSpan.FromSeconds(Math.Truncate(record.MessageTime.TotalSeconds)).ToString();
            ProbedDeviceContainer.AddChild(new TelecomLogEntry(number, time, text));
        }
    }

    private bool TryPrintTelecomLog()
    {
        if (_telecomLog == null)
            return false;

        var (from, to) = PageRange();
        OnPrintTelecomPressed?.Invoke(from, to);
        return true;
    }
}
