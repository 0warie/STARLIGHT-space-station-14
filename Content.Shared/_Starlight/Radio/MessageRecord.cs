using Content.Shared.Radio;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Starlight.Radio;

/// <summary>
/// One radio message as logged by a telecom server. Shared so the LogProbe can send it to the PDA UI.
/// </summary>
[DataDefinition, Serializable, NetSerializable]
public readonly partial record struct MessageRecord(
    [property: DataField] TimeSpan MessageTime,
    [property: DataField] ProtoId<RadioChannelPrototype> Channel,
    [property: DataField] string Speaker,
    [property: DataField] string Message)
{
    public MessageRecord() : this(TimeSpan.Zero, default, string.Empty, string.Empty)
    {
    }
}
