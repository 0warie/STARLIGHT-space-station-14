using Content.Server._Starlight.DeviceLinking.Components;
using Content.Server.DeviceLinking.Systems;
using Content.Shared._Starlight.DeviceLinking;
using Content.Shared.DeviceLinking;
using Content.Shared.DeviceLinking.Events;
using Content.Shared.DeviceNetwork;
using Content.Shared.UserInterface;
using Robust.Shared.Timing;

namespace Content.Server._Starlight.DeviceLinking.Systems;

public sealed partial class IntervalGateSystem : EntitySystem
{
    [Dependency] private DeviceLinkSystem _deviceLink = default!;
    [Dependency] private IGameTiming _timing = default!;
    [Dependency] private SharedAppearanceSystem _appearance = default!;
    [Dependency] private SharedUserInterfaceSystem _ui = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<IntervalGateComponent, ComponentInit>(OnInit);
        SubscribeLocalEvent<IntervalGateComponent, SignalReceivedEvent>(OnSignalReceived);
        SubscribeLocalEvent<IntervalGateComponent, PortDisconnectedEvent>(OnPortDisconnected);
        SubscribeLocalEvent<IntervalGateComponent, AfterActivatableUIOpenEvent>(OnUIOpen);
        SubscribeLocalEvent<IntervalGateComponent, IntervalGateDelayChangedMessage>(OnDelayChanged);
    }

    private void OnInit(Entity<IntervalGateComponent> ent, ref ComponentInit args)
    {
        _deviceLink.EnsureSinkPorts(ent, ent.Comp.InputPort);
        _deviceLink.EnsureSourcePorts(ent, ent.Comp.OutputPort);
    }

    private void OnSignalReceived(Entity<IntervalGateComponent> ent, ref SignalReceivedEvent args)
    {
        if (args.Port != ent.Comp.InputPort)
            return;

        // level input like the edge detector: runs while high, pulses are ignored
        var state = SignalState.Momentary;
        if (args.Data == null ||
            !args.Data.TryGetValue(DeviceNetworkConstants.LogicState, out state) ||
            state == SignalState.Momentary)
            return;

        var enabled = state == SignalState.High;
        if (enabled == ent.Comp.Enabled)
            return;

        ent.Comp.Enabled = enabled;
        Restart(ent);
    }

    private void OnPortDisconnected(Entity<IntervalGateComponent> ent, ref PortDisconnectedEvent args)
    {
        if (args.Port != ent.Comp.InputPort || !ent.Comp.Enabled)
            return;

        ent.Comp.Enabled = false;
        Restart(ent);
    }

    private void OnUIOpen(Entity<IntervalGateComponent> ent, ref AfterActivatableUIOpenEvent args)
    {
        _ui.SetUiState(ent.Owner, IntervalGateUiKey.Key, new IntervalGateBoundUserInterfaceState(
            ((int) ent.Comp.Interval.TotalMinutes).ToString("D2"),
            ent.Comp.Interval.Seconds.ToString("D2")));
    }

    private void OnDelayChanged(Entity<IntervalGateComponent> ent, ref IntervalGateDelayChangedMessage args)
    {
        ent.Comp.Interval = TimeSpan.FromSeconds(Math.Clamp(args.Delay.TotalSeconds, 0, ent.Comp.MaxDuration));
        Restart(ent);
    }

    private void Restart(Entity<IntervalGateComponent> ent)
    {
        ent.Comp.NextPulse = _timing.CurTime + ent.Comp.Interval;
        _appearance.SetData(ent, IntervalGateVisuals.Stage, ent.Comp.Enabled ? 0 : IntervalGateComponent.OffStage);
    }

    public override void Update(float frameTime)
    {
        base.Update(frameTime);

        var now = _timing.CurTime;
        var query = EntityQueryEnumerator<IntervalGateComponent>();
        while (query.MoveNext(out var uid, out var comp))
        {
            if (!comp.Enabled)
                continue;

            if (now >= comp.NextPulse)
            {
                _deviceLink.InvokePort(uid, comp.OutputPort);
                comp.NextPulse = now + comp.Interval;
            }

            // SetData skips unchanged values, so this only dirties when the stage moves
            if (comp.Interval <= TimeSpan.Zero) // 00:00 pulses every tick
            {
                _appearance.SetData(uid, IntervalGateVisuals.Stage, IntervalGateComponent.Stages);
                continue;
            }

            // Stages + 1 equal steps so the empty-top frame shows for a moment before the pulse
            var progress = 1 - (comp.NextPulse - now) / comp.Interval;
            var stage = Math.Clamp((int) (progress * (IntervalGateComponent.Stages + 1)), 0, IntervalGateComponent.Stages);
            _appearance.SetData(uid, IntervalGateVisuals.Stage, stage);
        }
    }
}
