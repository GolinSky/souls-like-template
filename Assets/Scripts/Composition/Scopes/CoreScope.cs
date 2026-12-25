using System;
using SoulsLike.Flow;
using SoulsLike.Gameplay.Combat;
using SoulsLike.Gameplay.Enemy;
using SoulsLike.Gameplay.Equipment;
using SoulsLike.Gameplay.World;
using SoulsLike.Platform.Cameras;
using SoulsLike.Platform.Navigation;
using SoulsLike.Ui.EnemyHealth;
using SoulsLike.Ui.Cheats;
using SoulsLike.Ui.Grace;
using SoulsLike.Ui.Travel;
using SoulsLike.Ui.Settings;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace SoulsLike.Composition
{
    public class CoreScope : LifetimeScope
    {
        [SerializeField] private CameraService cameraService;
        [SerializeField] private GraceSystem graceSystem;
        [SerializeField] private EnemyService enemyService;
        [SerializeField] private CharacterScopeInstaller characterScopePrefab;
        [SerializeField] private EnemyScopeInstaller enemyScopePrefab;
        [SerializeField] private PlayerSpawnPositionProvider playerSpawnPositionProvider;
        [SerializeField] private ElevatorView[] elevatorViews = Array.Empty<ElevatorView>();

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterComponent(cameraService).AsSelf().As<ICameraService>();
            builder.RegisterComponent(graceSystem).AsSelf().AsImplementedInterfaces();
            builder.RegisterComponent(enemyService).AsSelf().AsImplementedInterfaces();
            builder.RegisterComponent(playerSpawnPositionProvider).AsSelf();
            builder.RegisterComponentOnNewGameObject<LadderSystem>(Lifetime.Singleton, nameof(LadderSystem)).AsSelf().AsImplementedInterfaces();
            builder.RegisterComponentOnNewGameObject<ElevatorSystem>(Lifetime.Singleton, nameof(ElevatorSystem)).AsSelf().AsImplementedInterfaces();
            builder.RegisterBuildCallback(resolver =>
            {
                IElevatorPresenter presenter = resolver.Resolve<IElevatorPresenter>();
                foreach (ElevatorView elevator in elevatorViews)
                {
                    presenter.Register(elevator);
                }
            });
            builder.RegisterComponentOnNewGameObject<GroundItemSystem>(Lifetime.Singleton, nameof(GroundItemSystem)).AsSelf().AsImplementedInterfaces();
            builder.Register<TargetingService>(Lifetime.Singleton).As<ITargetingService>();
            builder.Register<EnemyHealthUiController>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<CheatsUiController>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<TravelService>(Lifetime.Singleton);
            builder.Register<TravelUiController>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<SettingsUiController>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<CharacterFactory>(Lifetime.Singleton).As<ICharacterFactory>()
                .WithParameter(characterScopePrefab);
            builder.Register<NavMeshService>(Lifetime.Singleton).As<INavMeshService>();
            builder.Register<EnemyFactory>(Lifetime.Singleton).As<IEnemyFactory>()
                .WithParameter(enemyScopePrefab);
            builder.RegisterEntryPoint<CoreGameOrchestrator>();
        }
    }
}
