namespace Content.Shared._Starlight.Radio;

/// <summary>
/// Radio messages relayed by this telecom server, readable with the LogProbe.
/// </summary>
[RegisterComponent, Access(typeof(SharedTelecomLogSystem))]
public sealed partial class TelecomLogComponent : Component
{
    [DataField]
    public bool Enabled = true;

    [DataField]
    public Queue<MessageRecord> RadioLog = new();

    [DataField]
    public int TelecomLogLimit = 2048;
}
