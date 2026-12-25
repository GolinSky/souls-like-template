using NUnit.Framework;
using SoulsLike.Gameplay.Animation;
using SoulsLike.Platform.Layer;
using SoulsLike.Platform.PreviewRender;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace SoulsLike.Editor.Tests.PreviewRender
{
    public sealed class PreviewRenderServiceTests
    {
        private const string CHARACTER_PREFAB_PATH = "Assets/Prefabs/Models/Character/Character.prefab";
        private const string LAYER_DATA_PATH = "Assets/Settings/Data/LayerData.asset";
        private const string PREVIEW_ROOT_NAME = "PreviewRoot";
        private const string GROUNDED_PARAMETER = "Grounded";

        private GameObject _serviceObject;
        private GameObject _imageObject;

        [SetUp]
        public void SetUp()
        {
            _serviceObject = new GameObject(nameof(PreviewRenderService));
            _imageObject = new GameObject(nameof(RawImage), typeof(RectTransform));
        }

        [TearDown]
        public void TearDown()
        {
            Texture renderTexture = _imageObject.GetComponent<RawImage>().texture;
            Object.DestroyImmediate(_serviceObject);
            Object.DestroyImmediate(_imageObject);
            Object.DestroyImmediate(renderTexture);
        }

        [Test]
        public void SetupPreview_CharacterAnimator_ShowsGroundedCloneOnPreviewLayer()
        {
            AnimatorComponent source = AssetDatabase.LoadAssetAtPath<GameObject>(CHARACTER_PREFAB_PATH)
                .GetComponent<AnimatorComponent>();
            var layerService = new LayerService(AssetDatabase.LoadAssetAtPath<LayerData>(LAYER_DATA_PATH));
            RawImage image = _imageObject.AddComponent<RawImage>();
            PreviewRenderService service = _serviceObject.AddComponent<PreviewRenderService>();
            service.Construct(layerService);

            service.SetupPreview(image, source);

            AnimatorComponent clone = _serviceObject.transform.Find(PREVIEW_ROOT_NAME)
                .GetComponentInChildren<AnimatorComponent>();
            Assert.That(clone, Is.Not.Null);
            Assert.That(clone, Is.Not.SameAs(source));
            Assert.That(clone.gameObject.layer, Is.EqualTo(layerService.GetLayer(LayerName.Preview)));
            Assert.That(clone.GetComponentInChildren<Animator>().GetBool(GROUNDED_PARAMETER), Is.True);
            Assert.That(image.texture, Is.Not.Null);
        }
    }
}
