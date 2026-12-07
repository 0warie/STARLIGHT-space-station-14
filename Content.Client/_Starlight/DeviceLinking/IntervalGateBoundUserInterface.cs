using Content.Shared._Starlight.DeviceLinking;
using JetBrains.Annotations;
using Robust.Client.UserInterface;

namespace Content.Client._Starlight.DeviceLinking;

[UsedImplicitly]
public sealed class IntervalGateBoundUserInterface(EntityUid owner, Enum uiKey) : BoundUserInterface(owner, uiKey)
{
    private IntervalGateWindow? _window;

    protected override void Open()
    {
        base.Open();
        _window = this.CreateWindow<IntervalGateWindow>();
        _window.OnDelayChanged += OnDelayChanged;
    }

    private void OnDelayChanged()
    {
        if (_window == null)
            return;
        SendMessage(new IntervalGateDelayChangedMessage(_window.GetDelay()));
    }

    protected override void UpdateState(BoundUserInterfaceState state)
    {
        base.UpdateState(state);
        if (_window == null || state is not IntervalGateBoundUserInterfaceState cast)
            return;

        _window.SetCurrentDelayMinutes(cast.CurrentDelayMinutes);
        _window.SetCurrentDelaySeconds(cast.CurrentDelaySeconds);
    }
}
