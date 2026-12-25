using SoulsLike.Platform.PreviewRender;
using SoulsLike.Services;
using SoulsLike.Services.Fade;
using SoulsLike.Services.GenericPopupService;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace SoulsLike.Composition
{
    public class SharedSceneScope : LifetimeScope
    {
        [Header("Can be null")]
        [SerializeField] private UiService uiService;
        [SerializeField] private PreviewRenderService previewRenderService;

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<UiFactory>(Lifetime.Singleton).AsSelf().AsImplementedInterfaces();

            builder.RegisterComponent(uiService).As<IUiService>();
            builder.Register<GenericPopupService>(Lifetime.Singleton).As<IGenericPopupService>();
            builder.Register<FadeService>(Lifetime.Singleton).As<IFadeService>();
        }
    }
}
