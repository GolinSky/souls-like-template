using SoulsLike.Ui.Base;

namespace SoulsLike.Ui.Base
{
    public abstract class UiController
    {
        protected IUiService UiService { get; private set; }

        protected UiController(IUiService uiService)
        {
            UiService = uiService;
        }

        protected TUi CreateUi<TUi>()  where TUi:IBaseUi
        {
            return UiService.CreateUi<TUi>();
        }
    }
}