using SoulsLike.Core;
using SoulsLike.Flow;
using SoulsLike.Gameplay.Entities;
using SoulsLike.Gameplay.World;
using SoulsLike.Platform.Assets;
using SoulsLike.Platform.Audio;
using SoulsLike.Platform.Cameras;
using SoulsLike.Platform.Input;
using SoulsLike.Platform.Layer;
using SoulsLike.Platform.Save;
using SoulsLike.Platform.Scenes;
using SoulsLike.Platform.Settings;
using SoulsLike.Platform.Storage;
using SoulsLike.Ui.FpsCounter;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace SoulsLike.Composition
{
    public class ProjectScope: LifetimeScope
    {
        [Header("UI Components")]
        [SerializeField] private OnGuiFpsCounter fpsCounter;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<GameOrchestrator>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            builder.Register<InputService>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();
            
            // scene system
            builder.RegisterScriptableObject<SceneData>();
            builder.RegisterScriptableObject<LocationData>();
            builder.Register<SceneModel>(Lifetime.Singleton).AsSelf();
            builder.Register<SceneService>(Lifetime.Singleton).As<ISceneService>();
            builder.Register<GameplayClock>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<SaveService>(Lifetime.Singleton).As<ISaveService>();
            builder.RegisterScriptableObject<SettingsDefaultsData>();
            builder.Register<GraphicsSettingsApplier>(Lifetime.Singleton).AsSelf().As<IGraphicsSettingsApplier>();
            builder.RegisterEntryPoint<SettingsService>(Lifetime.Singleton).AsSelf().As<ISettingsService>();
            builder.Register<CharacterSpawnService>(Lifetime.Singleton);
            
            // layer system
            builder.RegisterScriptableObject<LayerData>();
            builder.Register<LayerService>(Lifetime.Singleton).As<ILayerService>();
            
            // audio system
            builder.RegisterScriptableObject<AudioData>();
            builder.RegisterScriptableObject<AmbienceData>();
            builder.Register<AudioService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<AmbienceSystem>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<CombatStateNotifier>(Lifetime.Singleton).As<ICombatStateNotifier>();

            builder.RegisterScriptableObject<CameraData>();

            builder.Register<AddressableAssetService>(Lifetime.Singleton).As<IAssetService>();
            builder.Register<StorageRegistry>(Lifetime.Singleton).As<IStorageRegistry>();
            builder.Register<UniqueIdGenerator>(Lifetime.Singleton).As<IUniqueIdGenerator>();
            builder.Register<EntityLocator>(Lifetime.Singleton).As<IEntityLocator>();

            // Wire OnGuiFpsCounter in ProjectScope
            if (fpsCounter != null)
            {
                builder.RegisterComponent(fpsCounter);
            }
            else
            {
                builder.RegisterComponentOnNewGameObject<OnGuiFpsCounter>(Lifetime.Singleton, "OnGUI_FPS_Counter");
            }
        }
    }
}
