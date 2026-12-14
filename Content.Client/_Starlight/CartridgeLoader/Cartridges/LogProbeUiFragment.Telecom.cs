using Content.Client._CD.CartridgeLoader.Cartridges;
using Content.Shared._Starlight.Radio;
using Content.Shared.Radio;
using Robust.Shared.Prototypes;

// ReSharper disable once CheckNamespace
namespace Content.Client.CartridgeLoader.Cartridges;

public sealed partial class LogProbeUiFragment
{
    [Dependency] private IPrototypeManager _proto = default!;

    // shortcut: caps rendered rows because every row is a control; virtualize (ListContainer) if people need more on screen.
    private const int MaxShownTelecomMessages = 200;

    private List<MessageRecord>? _telecomLog;

    private void InitializeTelecom()
    {
        IoCManager.InjectDependencies(this);
        SearchBar.OnTextChanged += _ => DisplayTelecomLog();
    }

    /// <summary>
    /// Switches the fragment to the telecom view if a server log was scanned; otherwise hides the search bar.
    /// </summary>
    private bool TryShowTelecomLog(List<MessageRecord>? log)
    {
        _telecomLog = log;
        SearchBar.Visible = log != null;
        if (log == null)
            return false;

        TitleLabel.Text = Loc.GetString("log-probe-header-telecom");
        ContentLabel.Text = Loc.GetString("log-probe-label-message");
        CardNumberLabel.Visible = true;
        PrintButton.Disabled = true; // printing only knows door logs for now

        DisplayTelecomLog();
        return true;
    }

    private void DisplayTelecomLog()
    {
        if (_telecomLog == null)
            return;

        ProbedDeviceContainer.RemoveAllChildren();

        // Newest first; rows keep their log position as their number so it stays stable while searching.
        var search = SearchBar.Text.Trim();
        var matches = 0;
        for (var i = _telecomLog.Count - 1; i >= 0; i--)
        {
            var record = _telecomLog[i];
            var channel = _proto.TryIndex<RadioChannelPrototype>(record.Channel, out var proto)
                ? proto.LocalizedName
                : record.Channel.Id;

            var text = Loc.GetString("log-probe-radio-format",
                ("channel", channel),
                ("speaker", record.Speaker),
                ("message", record.Message));

            if (search.Length > 0 && !text.Contains(search, StringComparison.OrdinalIgnoreCase))
                continue;

            matches++;
            if (matches > MaxShownTelecomMessages)
                continue; // keep counting so the label shows the real total

            var time = TimeSpan.FromSeconds(Math.Truncate(record.MessageTime.TotalSeconds)).ToString();
            ProbedDeviceContainer.AddChild(new NanoChatLogEntry(i + 1, time, text));
        }

        CardNumberLabel.Text = Loc.GetString("log-probe-telecom-count",
            ("shown", Math.Min(matches, MaxShownTelecomMessages)),
            ("total", matches));
    }
}
