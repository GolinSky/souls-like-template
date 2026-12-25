using NUnit.Framework;
using SoulsLike.Composition;
using SoulsLike.Platform.Assets;
using SoulsLike.Ui.Fade;
using UnityEditor;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace SoulsLike.Editor.Tests.DependencyInjection
{
    public sealed class UiFactoryTests
    {
        private GameObject _rootObject;
        private GameObject _uiParent;

        [SetUp]
        public void SetUp()
        {
            _rootObject = new GameObject("UiFactory_Root");
            _uiParent = new GameObject("UiFactory_UiParent");
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_uiParent);
            Object.DestroyImmediate(_rootObject);
        }

        [Test]
        public void CreateUi_ScreenOwnsItsScope_SoBothAreDestroyedTogether()
        {
            LifetimeScope root = _rootObject.AddComponent<LifetimeScope>();
            var builder = new ContainerBuilder();
            builder.RegisterInstance(root);
            using IObjectResolver container = builder.Build();
            var factory = new UiFactory(container, new FadeUiAssetService());

            FadeUi screen = factory.CreateUi<FadeUi>(_uiParent.transform);

            LifetimeScope screenScope = screen.GetComponentInChildren<LifetimeScope>(true);
            Assert.That(screenScope, Is.Not.Null);
            Object.DestroyImmediate(screen.gameObject);
            Assert.That(screenScope == null, Is.True);
            Assert.That(_rootObject.transform.childCount, Is.Zero);
        }

        private sealed class FadeUiAssetService : IAssetService
        {
            private const string MAPPING_PATH = "Assets/Settings/Data/AssetMappingData.asset";
            private const string FADE_UI_PATH = "Assets/Prefabs/Ui/Fade/FadeUi.prefab";

            public TSource Load<TSource>(string key) where TSource : Object =>
                AssetDatabase.LoadAssetAtPath<TSource>(
                    typeof(TSource) == typeof(AssetMappingData) ? MAPPING_PATH : FADE_UI_PATH);

            public GameObject LoadPrefab(string key) => Load<GameObject>(key);
        }
    }
}
