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
    /// The 1-based log number of <see cref="Messages"/>[0].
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
