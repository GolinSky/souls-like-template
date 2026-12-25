using System;
using SoulsLike.Ui.PauseNavigation;

namespace SoulsLike.Ui.SystemMenu
{
    public interface ISystemRoute : IPauseNavigationRoute
    {
        event Action ResumeRequested;
        event Action OptionsRequested;
    }
}
