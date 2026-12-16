using Content.Shared._Starlight.Radio;
using Content.Shared.CartridgeLoader;
using Robust.Shared.Serialization;

namespace Content.Shared._Starlight.CartridgeLoader.Cartridges;

[Serializable, NetSerializable]
public sealed class TelecomLogPage(List<MessageRecord> messages, int firstNumber, int page, int pageCount)
{
    public const int PageSize = 30;

    public readonly List<MessageRecord> Messages = messages;

    /// <summary>
    /// The log number shown for the first message on this page, e.g. 31 on page 2.
    /// </summary>
    public readonly int FirstNumber = firstNumber;

    public readonly int Page = page;
    public readonly int PageCount = pageCount;
}

[Serializable, NetSerializable]
public sealed class LogProbeTelecomPageMessage(int page) : CartridgeMessageEvent
{
    public readonly int Page = page;
}
