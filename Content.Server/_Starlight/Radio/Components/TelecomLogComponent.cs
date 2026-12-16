using Content.Server._Starlight.Radio.Systems;
using Content.Shared._Starlight.Radio;

namespace Content.Server._Starlight.Radio.Components;

/// <summary>
/// Radio messages relayed by this telecom server, readable with the LogProbe.
/// </summary>
[RegisterComponent, Access(typeof(TelecomLogSystem))]
public sealed partial class TelecomLogComponent : Component
{
    [DataField]
    public bool Enabled = true;

    [DataField]
    public Queue<MessageRecord> RadioLog = new();

    [DataField]
    public int TelecomLogLimit = 2048;
}
