using BattleBase.Gameplay.Actors;
using BattleBase.Gameplay.Actors.AI;
using BattleBase.Gameplay.Actors.AI.Transition;
using BattleBase.Gameplay.Actors.AttackSystem;
using BattleBase.Gameplay.Actors.AttackSystem.Ammo;
using BattleBase.Gameplay.Actors.AttackSystem.Multiple;
using BattleBase.Gameplay.Actors.Availability;
using BattleBase.Gameplay.Actors.Building;
using BattleBase.Gameplay.Actors.Colored;
using BattleBase.Gameplay.Actors.ComponentImprovement;
using BattleBase.Gameplay.Actors.DamageSystem.Modifiers;
using BattleBase.Gameplay.Actors.DamageSystem.Removal;
using BattleBase.Gameplay.Actors.DeploymentSystem;
using BattleBase.Gameplay.Actors.Economy;
using BattleBase.Gameplay.Actors.Energy;
using BattleBase.Gameplay.Actors.HealthSystem;
using BattleBase.Gameplay.Actors.ImproveSystem;
using BattleBase.Gameplay.Actors.Movement;
using BattleBase.Gameplay.Actors.Movement.Air;
using BattleBase.Gameplay.Actors.Movement.Hunt;
using BattleBase.Gameplay.Actors.Production;
using BattleBase.Gameplay.Actors.Spawn;
using BattleBase.Gameplay.Actors.Visual.Particle;
using BattleBase.Gameplay.Actors.Visual.Sound;
using BattleBase.Gameplay.AI;
using BattleBase.Gameplay.AI.Factories.Deactevator;
using BattleBase.Gameplay.AI.Factories.Modifier;
using BattleBase.Gameplay.AI.Factories.Tactic;
using BattleBase.Gameplay.AI.Tactics;
using BattleBase.Gameplay.Audio;
using BattleBase.Gameplay.Levels;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace BattleBase.DI
{
    public class ActorsLifetimeScope : LifetimeScope
    {
        [SerializeField] private AudioListnerPositionSetter _audioListnerPositionSetter;
        [SerializeField] private ActorPoolsRegistrator _poolsRegistrator;
        [SerializeField] private ActorsController _actorController;
        [SerializeField] private WaypointController _waypointController;
        [SerializeField] private ProjectileSpawner _projectileSpawner;
        [SerializeField] private TrailParticleSpawner _trailParticleSpawner;
        [SerializeField] private ParticleSpawner _particleSpawner;
        [SerializeField] private SoundEffectSpawner _soundEffectSpawner;
        [SerializeField] private SoundLimiterController _soundLimiterController;
        [SerializeField] private MainAreaDefenseAI _areaDefenseAI;
        [SerializeField] private UpgraderConfig _upgradeConfig;

        private IContainerBuilder _builder;

        protected override void Configure(IContainerBuilder builder)
        {
            _builder = builder ?? throw new System.ArgumentNullException(nameof(builder));

            _builder.RegisterComponent<IActorPoolsRegistrator>(_poolsRegistrator);
            _builder.RegisterComponent(_actorController)
                .As<IActorsController>()
                .As<IActorsStorage>()
                .As<IActorsControllerEvents>();

            _builder.RegisterInstance<IAudioListner>(_audioListnerPositionSetter);
            _builder.RegisterInstance<IWaypointController>(_waypointController);
            _builder.RegisterInstance<IProjectileSpawner>(_projectileSpawner);
            _builder.RegisterInstance<ITrailParticleSpawner>(_trailParticleSpawner);
            _builder.RegisterInstance<IParticleSpawner>(_particleSpawner);
            _builder.RegisterInstance<ISoundEffectSpawner>(_soundEffectSpawner);
            _builder.RegisterInstance<ISoundLimiterController>(_soundLimiterController);
            _builder.RegisterInstance<IUpgraderConfig>(_upgradeConfig);

            _builder.Register<IActorSpawnService, ActorSpawnService>(Lifetime.Scoped);
            _builder.Register<IActorColorService, ActorColorService>(Lifetime.Scoped);
            _builder.Register<IActorPoolRegistry, ActorPoolRegistry>(Lifetime.Scoped);
            _builder.Register<IActorComposer, ActorComposer>(Lifetime.Scoped);
            _builder.Register<IDamageModifierFactory, DamageModifierFactory>(Lifetime.Scoped);
            _builder.Register<IWinStateController, WinStateController>(Lifetime.Scoped);
            _builder.Register<IScoreCalculator, ScoreCalculator>(Lifetime.Scoped);
            _builder.Register<IActorCreator, ActorCreator>(Lifetime.Scoped);

            RegisterComponentFactoryRegistry();
            RegisterActorBinderRegistry();
            RegisterActorConnectorRegistry();
            RegisterStateMachineInitializer();
            RegisterActorUpgraderRegistry();
            RegisterAI();

            RegisterAvailabilityActors(builder);
        }

        protected virtual void RegisterAvailabilityActors(IContainerBuilder builder)
        {
            builder.Register<IAvailabilityActors, PlayerAvailabilityActors>(Lifetime.Scoped);
            builder.Register<IAvailabilityActors, EnemyAvailabilityActors>(Lifetime.Scoped);
            builder.Register<IEnemyAvailableActorProvider, EnemyAvailableActorProvider>(Lifetime.Scoped);
            builder.Register<IAvailabilityActorsRegistry, AvailabilityActorsRegistry>(Lifetime.Scoped);
        }

        private void RegisterComponentFactoryRegistry()
        {
            _builder.Register<IComponentFactory, HealthFactory>(Lifetime.Scoped);
            _builder.Register<IComponentFactory, AttackerFactory>(Lifetime.Scoped);
            _builder.Register<IComponentFactory, MoverFactory>(Lifetime.Scoped);
            _builder.Register<IComponentFactory, AirMoverFactory>(Lifetime.Scoped);
            _builder.Register<IComponentFactory, HuntMoverFactory>(Lifetime.Scoped);
            _builder.Register<IComponentFactory, SingleActorSpawnerFactory>(Lifetime.Scoped);
            _builder.Register<IComponentFactory, MultiActorSpawnerFactory>(Lifetime.Scoped);
            _builder.Register<IComponentFactory, ActorStateMachineFactory>(Lifetime.Scoped);
            _builder.Register<IComponentFactory, ImproverFactory>(Lifetime.Scoped);
            _builder.Register<IComponentFactory, DemolitionFactory>(Lifetime.Scoped);
            _builder.Register<IComponentFactory, PowerGeneratorFactory>(Lifetime.Scoped);
            _builder.Register<IComponentFactory, MaterialCreatorFactory>(Lifetime.Scoped);
            _builder.Register<IComponentFactory, ProductionServiceFactory>(Lifetime.Scoped);
            _builder.Register<IComponentFactory, DeploymentFactory>(Lifetime.Scoped);
            _builder.Register<IComponentFactoryRegistry, ComponentFactoryRegistry>(Lifetime.Scoped);
        }

        private void RegisterActorBinderRegistry()
        {
            _builder.Register<AttackerInitializer>(Lifetime.Scoped);
            _builder.Register<IActorComponentBinder, HealthBinder>(Lifetime.Scoped);
            _builder.Register<IActorComponentBinder, AttackerBinder>(Lifetime.Scoped);
            _builder.Register<IActorComponentBinder, MultyAttackerBinder>(Lifetime.Scoped);
            _builder.Register<IActorComponentBinder, MoverBinder>(Lifetime.Scoped);
            _builder.Register<IActorComponentBinder, HuntMoverBinder>(Lifetime.Scoped);
            _builder.Register<IActorComponentBinder, ActorSpawnerBinder>(Lifetime.Scoped);
            _builder.Register<IActorComponentBinder, ColoredActorBinder>(Lifetime.Scoped);
            _builder.Register<IActorComponentBinder, ImproverBinder>(Lifetime.Scoped);
            _builder.Register<IActorComponentBinder, DemolitionBinder>(Lifetime.Scoped);
            _builder.Register<IActorComponentBinder, PowerGeneratorBinder>(Lifetime.Scoped);
            _builder.Register<IActorComponentBinder, MaterialCreatorBinder>(Lifetime.Scoped);
            _builder.Register<IActorComponentBinder, ProductionServiceBinder>(Lifetime.Scoped);
            _builder.Register<IActorComponentBinder, DeploymentBinder>(Lifetime.Scoped);
            _builder.Register<IActorBinderRegistry, ActorBinderRegistry>(Lifetime.Scoped);
        }

        private void RegisterActorConnectorRegistry()
        {
            _builder.Register<IActorComponentConnector, ProductionServiceConnector>(Lifetime.Scoped);
            _builder.Register<IActorComponentConnector, DemolitionServiceConnector>(Lifetime.Scoped);
            _builder.Register<IActorComponentConnector, PowerCleanerConnector>(Lifetime.Scoped);
            _builder.Register<IActorConnectorRegistry, ActorConnectorRegistry>(Lifetime.Scoped);
        }

        private void RegisterStateMachineInitializer()
        {
            _builder.Register<IStateTransitionFactory, DeployToNextStateTransitionFactory>(Lifetime.Scoped);
            _builder.Register<IStateTransitionFactory, AttackStateTransitionFactory>(Lifetime.Scoped);
            _builder.Register<IStateTransitionFactory, AttackToMoveStateTransitionFactory>(Lifetime.Scoped);
            _builder.Register<IStateTransitionFactory, HunterStateTransitionFactory>(Lifetime.Scoped);
            _builder.Register<IStateMachineInitializer, StateMachineInitializer>(Lifetime.Scoped);
        }

        private void RegisterActorUpgraderRegistry()
        {
            _builder.Register<IEnemyActorsUpgrade, EnemyActorsUpgrade>(Lifetime.Scoped);
            _builder.Register<IActorComponentUpgrader, PlayerDamageUpgrader>(Lifetime.Scoped);
            _builder.Register<IActorComponentUpgrader, EnemyDamageUpgrader>(Lifetime.Scoped);
            _builder.Register<IActorComponentUpgrader, PlayerHealthUpgrader>(Lifetime.Scoped);
            _builder.Register<IActorComponentUpgrader, EnemyHealthUpgrader>(Lifetime.Scoped);
            _builder.Register<IActorComponentUpgrader, PlayerSpeedUpgrader>(Lifetime.Scoped);
            _builder.Register<IActorComponentUpgrader, EnemySpeedUpgrader>(Lifetime.Scoped);
            _builder.Register<IActorUpgrader, ActorUpgraderRegistry>(Lifetime.Scoped);
        }

        private void RegisterAI()
        {
            _builder.RegisterComponent(_areaDefenseAI)
                .As<IMainAreaDefenseAI>()
                .As<IAreaDefenseAI>();

            _builder.Register<ITacticFactory, RandomTacticFactory>(Lifetime.Scoped);
            _builder.Register<ITacticFactory, EconomyTacticFactory>(Lifetime.Scoped);
            _builder.Register<ITacticFactory, DemolitionEconomyTacticFactory>(Lifetime.Scoped);
            _builder.Register<ITacticFactory, PowerTacticFactory>(Lifetime.Scoped);
            _builder.Register<ITacticFactory, DefenseTacticFactory>(Lifetime.Scoped);
            _builder.Register<ITacticFactory, LineDefenseTacticFactory>(Lifetime.Scoped);
            _builder.Register<ITacticFactory, SpawnUnitsTacticFactory>(Lifetime.Scoped);
            _builder.Register<ITacticFactory, BuildTacticFactory>(Lifetime.Scoped);
            _builder.Register<ITacticFactory, ImproveTacticFactory>(Lifetime.Scoped);
            _builder.Register<ITacticsFactory, TacticsFactory>(Lifetime.Scoped);

            _builder.Register<IScoreModifierFactory, EconomyModifierFactory> (Lifetime.Scoped);
            _builder.Register<IScoreModifierFactory, PowerModifierFactory> (Lifetime.Scoped);
            _builder.Register<IScoreModifierFactory, DefenseModifierFactory> (Lifetime.Scoped);
            _builder.Register<IScoreModifierFactory, TickScoreModifierFactory> (Lifetime.Scoped);
            _builder.Register<IScoreModifiersFactory, ScoreModifiersFactory>(Lifetime.Scoped);
            
            _builder.Register<IDeactivatorFactory, DeactivatorByEconomicFactory>(Lifetime.Scoped);
            _builder.Register<ITacticDeactivatorFactory, TacticDeactivatorFactory>(Lifetime.Scoped);

            _builder.Register<TacticTool>(Lifetime.Transient);
            _builder.Register<IBrain, Brain>(Lifetime.Scoped);
        }
    }
}