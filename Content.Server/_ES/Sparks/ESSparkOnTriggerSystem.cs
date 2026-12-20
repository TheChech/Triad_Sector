using Content.Server.Explosion.EntitySystems;
using Content.Shared._ES.Sparks;
using Content.Shared._ES.Sparks.Components;

namespace Content.Server._ES.Sparks;

/// <summary>
/// Triad - Triad's <see cref="TriggerEvent"/> is server-only, so the spark-on-trigger handler lives here
/// instead of in the shared <see cref="ESSparksSystem"/>.
/// </summary>
public sealed class ESSparkOnTriggerSystem : EntitySystem
{
    [Dependency] private ESSparksSystem _sparks = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<ESSparkOnTriggerComponent, TriggerEvent>(OnTrigger);
    }

    private void OnTrigger(EntityUid uid, ESSparkOnTriggerComponent comp, TriggerEvent args)
    {
        _sparks.DoSparks(new Entity<ESSparkOnTriggerComponent>(uid, comp));
    }
}
