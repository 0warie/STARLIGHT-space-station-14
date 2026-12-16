using Content.Shared._CD.CartridgeLoader.Cartridges; // CD
using Content.Shared._Starlight.CartridgeLoader.Cartridges;
using Robust.Shared.Serialization;

namespace Content.Shared.CartridgeLoader.Cartridges;

[Serializable, NetSerializable]
public sealed class LogProbeUiState : BoundUserInterfaceState
{
    /// <summary>
    /// The name of the scanned entity.
    /// </summary>
    public string EntityName;

    /// <summary>
    /// The list of probed network devices
    /// </summary>
    public List<PulledAccessLog> PulledLogs;

    /// <summary>
    /// CD: The NanoChat data if a card was scanned, null otherwise
    /// </summary>
    public NanoChatData? NanoChatData { get; }

    #region Starlight
    /// <summary>
    /// The shown page of the telecom server log if a server was scanned, null otherwise
    /// </summary>
    public TelecomLogPage? TelecomLog { get; }
    #endregion

    public LogProbeUiState(string entityName, List<PulledAccessLog> pulledLogs, NanoChatData? nanoChatData = null, TelecomLogPage? telecomLog = null) // CD - NanoChat support // Starlight-edit: telecom log
    {
        EntityName = entityName;
        PulledLogs = pulledLogs;
        NanoChatData = nanoChatData; // CD
        TelecomLog = telecomLog; // Starlight-edit: telecom log
    }
}

[Serializable, NetSerializable, DataRecord]
public sealed partial class PulledAccessLog
{
    public readonly TimeSpan Time;
    public readonly string Accessor;

    public PulledAccessLog(TimeSpan time, string accessor)
    {
        Time = time;
        Accessor = accessor;
    }
}
