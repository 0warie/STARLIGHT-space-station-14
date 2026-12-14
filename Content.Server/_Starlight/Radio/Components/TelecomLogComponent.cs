using Content.Server._Starlight.Radio.Systems;
using Content.Shared._Starlight.Radio;

namespace Content.Server._Starlight.Radio.Components;

/// <summary>
/// Stores a transcript of radio messages relayed by this telecom server, for the channels of the keys it holds.
/// </summary>
[RegisterComponent, Access(typeof(TelecomLogSystem))]
public sealed partial class TelecomLogComponent : Component
{
    /// <summary>
    /// Whether messages are logged.
    /// </summary>
    [DataField]
    public bool Enabled = true;

    /// <summary>
    /// Stored messages, oldest first.
    /// </summary>
    [DataField]
    public Queue<MessageRecord> RadioLog = new();

    /// <summary>
    /// A limit on the max size of <see cref="RadioLog"/>
    /// </summary>
    [DataField]
    public int TelecomLogLimit = 2048;
}
