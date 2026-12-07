using Robust.Shared.Serialization;

namespace Content.Shared._Starlight.DeviceLinking;

[Serializable, NetSerializable]
public enum IntervalGateUiKey : byte
{
    Key
}

/// <summary>
/// Appearance key holding how far the sand timer has run (int, 0 to the component's Stages).
/// </summary>
[Serializable, NetSerializable]
public enum IntervalGateVisuals : byte
{
    Stage
}

[Serializable, NetSerializable]
public enum IntervalGateLayers : byte
{
    Sand
}

[Serializable, NetSerializable]
public sealed class IntervalGateBoundUserInterfaceState(string currentDelayMinutes, string currentDelaySeconds) : BoundUserInterfaceState
{
    public string CurrentDelayMinutes = currentDelayMinutes;
    public string CurrentDelaySeconds = currentDelaySeconds;
}

[Serializable, NetSerializable]
public sealed class IntervalGateDelayChangedMessage(TimeSpan delay) : BoundUserInterfaceMessage
{
    public TimeSpan Delay = delay;
}
