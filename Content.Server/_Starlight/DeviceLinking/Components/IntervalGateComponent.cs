using Content.Server._Starlight.DeviceLinking.Systems;
using Content.Shared.DeviceLinking;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom;

namespace Content.Server._Starlight.DeviceLinking.Components;

/// <summary>
/// Interval timer: while the input is high it pulses the output once every <see cref="Interval"/>.
/// </summary>
[RegisterComponent, Access(typeof(IntervalGateSystem)), AutoGenerateComponentPause]
public sealed partial class IntervalGateComponent : Component
{
    [DataField]
    public ProtoId<SinkPortPrototype> InputPort = "IntervalGateInput";

    [DataField]
    public ProtoId<SourcePortPrototype> OutputPort = "IntervalGateOutput";

    [DataField]
    public TimeSpan Interval = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Longest interval in seconds, same as the signal timer (59m 59s).
    /// </summary>
    [DataField]
    public double MaxDuration = 3599;

    /// <summary>
    /// Number of sand levels on the sprite (running frames minus one); fixed by the RSI and visualizer.
    /// </summary>
    public const int Stages = 4;

    /// <summary>
    /// Appearance stage shown while the input is low (grey sand).
    /// </summary>
    public const int OffStage = -1;

    [DataField]
    public bool Enabled;

    [DataField(customTypeSerializer: typeof(TimeOffsetSerializer)), AutoPausedField]
    public TimeSpan NextPulse;
}
