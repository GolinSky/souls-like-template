using UnityEngine;

namespace SoulsLike.Ui.Base
{
    public interface IUiFactory
    {
        TUi CreateUi<TUi>(Transform parent)
            where TUi : IBaseUi;
    }
}
