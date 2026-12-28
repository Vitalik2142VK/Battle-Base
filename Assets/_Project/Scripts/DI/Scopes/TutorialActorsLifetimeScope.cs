using BattleBase.Gameplay.Actors.Availability;
using VContainer;

namespace BattleBase.DI
{
    public class TutorialActorsLifetimeScope : ActorsLifetimeScope
    {
        protected override void RegisterAvailabilityActors(IContainerBuilder builder)
        {
            builder.Register<IAvailabilityActors, TutorialPlayerAvailabilityActors>(Lifetime.Scoped);
            builder.Register<IAvailabilityActors, TutorialEnemyAvailabilityActors>(Lifetime.Scoped);
            builder.Register<IEnemyAvailableActorProvider, EnemyAvailableActorProvider>(Lifetime.Scoped);
            builder.Register<IAvailabilityActorsRegistry, AvailabilityActorsRegistry>(Lifetime.Scoped);
        }
    }
}