using Content.Server._Starlight.Radio.Components;
using Content.Server._Starlight.Radio.Systems;
using Content.Shared.CartridgeLoader;

// ReSharper disable once CheckNamespace
namespace Content.Server.CartridgeLoader.Cartridges;

public sealed partial class LogProbeCartridgeSystem
{
    [Dependency] private TelecomLogSystem _telecomLog = default!;

    private bool TryScanTelecomServer(Entity<LogProbeCartridgeComponent> ent, CartridgeAfterInteractEvent args, EntityUid target)
    {
        if (!TryComp<TelecomLogComponent>(target, out var log))
            return false;

        _audio.PlayEntity(ent.Comp.SoundScan, args.InteractEvent.User, target);
        _popup.PopupCursor(Loc.GetString("log-probe-scan", ("device", target)), args.InteractEvent.User);

        ent.Comp.EntityName = Name(target);
        ent.Comp.PulledAccessLogs.Clear();
        ent.Comp.ScannedNanoChatData = null;
        ent.Comp.PulledTelecomLog = [.. _telecomLog.GetLog((target, log))];

        UpdateUiState(ent, args.Loader);
        return true;
    }
}
