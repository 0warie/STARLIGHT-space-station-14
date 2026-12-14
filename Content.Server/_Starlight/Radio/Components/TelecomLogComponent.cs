using Robust.Shared.Serialization;

namespace Content.Server._Starlight.Radio.Components;

public sealed partial class TelecomLogComponent : Component
{
    /// <summary>
    /// Whether messages are logged.
    /// </summary>
    [DataField] public bool Enabled = true;

    /// <summary>
    /// A list of stored messages.
    /// </summary>
    [DataField] public Queue<MessageRecord> RadioLog = new();

    /// <summary>
    /// A limit on the max size of <see cref="RadioLog"/>
    /// </summary>
    [DataField]
    public int TelecomLogLimit = 2048;

}

[DataDefinition, Serializable, NetSerializable]
public readonly partial record struct MessageRecord(
    [property: DataField, ViewVariables(VVAccess.ReadWrite)]
    TimeSpan MessageTime,
    [property: DataField, ViewVariables(VVAccess.ReadWrite)]
    string Accessor,
    [property: DataField, ViewVariables(VVAccess.ReadWrite)]
    string Message
)
{
    public MessageRecord() : this(TimeSpan.Zero, string.Empty, string.Empty)
    {
    }
}

[Serializable, NetSerializable]
public sealed class TelecomLogComponentState(
    bool enabled,
    Queue<MessageRecord> radioLog,
    int telecomLogLimit)
    : ComponentState
{
    public bool Enabled = enabled;
    public Queue<MessageRecord> RadioLog = radioLog;
    public int TelecomLogLimit = telecomLogLimit;
}
