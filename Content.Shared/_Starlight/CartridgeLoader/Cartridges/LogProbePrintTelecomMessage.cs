using Content.Shared.CartridgeLoader;
using Robust.Shared.Serialization;

namespace Content.Shared._Starlight.CartridgeLoader.Cartridges;

/// <summary>
/// Asks the LogProbe to print telecom messages <see cref="From"/> to <see cref="To"/> (1-based, inclusive).
/// </summary>
[Serializable, NetSerializable]
public sealed class LogProbePrintTelecomMessage(int from, int to) : CartridgeMessageEvent
{
    /// <summary>
    /// The most messages that can be shown or printed at once.
    /// </summary>
    public const int MaxMessages = 30;

    public readonly int From = from;
    public readonly int To = to;
}
