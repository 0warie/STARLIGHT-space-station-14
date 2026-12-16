using Content.Client._Starlight.CartridgeLoader.Cartridges;
using Content.Shared._Starlight.CartridgeLoader.Cartridges;
using Robust.Shared.Prototypes;

// ReSharper disable once CheckNamespace
namespace Content.Client.CartridgeLoader.Cartridges;

public sealed partial class LogProbeUiFragment
{
    [Dependency] private IPrototypeManager _proto = default!;

    public Action<int>? OnTelecomPageRequested;

    private int _telecomPage = 1;

    private void InitializeTelecom()
    {
        IoCManager.InjectDependencies(this);
        PrevPageButton.OnPressed += _ => OnTelecomPageRequested?.Invoke(_telecomPage - 1);
        NextPageButton.OnPressed += _ => OnTelecomPageRequested?.Invoke(_telecomPage + 1);
    }

    private bool TryShowTelecomLog(TelecomLogPage? page)
    {
        PageContainer.Visible = page != null;
        EntityName.Visible = page == null; // every server has the same long name and it overlaps the page controls
        LogScroll.HScrollEnabled = page == null;

        if (page == null)
            return false;

        TitleLabel.Text = Loc.GetString("log-probe-header-telecom");
        ContentLabel.Text = Loc.GetString("log-probe-label-message");
        CardNumberLabel.Visible = false;
        PrintButton.Disabled = page.Messages.Count == 0;

        _telecomPage = page.Page;
        PrevPageButton.Disabled = page.Page <= 1;
        NextPageButton.Disabled = page.Page >= page.PageCount;
        PageLabel.Text = Loc.GetString("log-probe-page", ("page", page.Page), ("total", page.PageCount));

        for (var i = 0; i < page.Messages.Count; i++)
        {
            var record = page.Messages[i];
            ProbedDeviceContainer.AddChild(new TelecomLogEntry(page.FirstNumber + i, record.FormatTime(), record.FormatText(_proto)));
        }

        return true;
    }
}
