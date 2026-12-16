using Content.Shared.Emag.Systems;

namespace Content.Shared._Starlight.Radio;

public abstract partial class SharedTelecomLogSystem : EntitySystem
{
    [Dependency] private SharedAppearanceSystem _appearance = default!;
    [Dependency] private EmagSystem _emag = default!;

    [SubscribeLocalEvent]
    private void OnEmagged(Entity<TelecomLogComponent> ent, ref GotEmaggedEvent args)
    {
        if (!_emag.CompareFlag(args.Type, EmagType.Interaction)
            || _emag.CheckFlag(ent, EmagType.Interaction))
            return;

        ent.Comp.Enabled = false;
        ent.Comp.RadioLog.Clear();
        _appearance.SetData(ent, TelecomLogVisuals.Emagged, true);
        args.Handled = true;
    }
}
