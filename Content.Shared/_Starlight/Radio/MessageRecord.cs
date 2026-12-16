using Content.Shared.Radio;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Starlight.Radio;

/// <summary>
/// One radio message as logged by a telecom server.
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

    public string FormatTime()
    {
        return TimeSpan.FromSeconds(Math.Truncate(MessageTime.TotalSeconds)).ToString();
    }

    public string FormatText(IPrototypeManager proto)
    {
        var channel = proto.TryIndex(Channel, out var channelProto) ? channelProto.LocalizedName : Channel.Id;
        return Loc.GetString("log-probe-radio-format", ("channel", channel), ("speaker", Speaker), ("message", Message));
    }
}
