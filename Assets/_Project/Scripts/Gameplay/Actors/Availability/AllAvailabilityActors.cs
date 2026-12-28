using BattleBase.Gameplay.Actors.Spawn;
using System;

namespace BattleBase.Gameplay.Actors.Availability
{
    public abstract class AllAvailabilityActors : IAvailabilityActors
    {
        protected AllAvailabilityActors(TeamType team)
        {
            Team = team;
        }

        public TeamType Team { get; }

        public void EstablishActors(IActorSpawner spawner)
        {
            if (spawner == null)
                throw new ArgumentNullException(nameof(spawner));

            ISpawnerDataController dataController = spawner.DataController;
            dataController.EstablishActors(dataController.AvailabilityActorDatas);
        }
    }
}