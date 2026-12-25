using System;
using SoulsLike.Ui.Base;
using SoulsLike.Ui.Popups;

namespace SoulsLike.Ui.Popups
{
    public interface IGenericPopupService
    {
        void ShowAcceptPopup(string title, string message, Action<bool> callback);
    }
    
    public class GenericPopupService : IGenericPopupService
    {
        private readonly IUiService _uiService;
        private AcceptPopup _acceptPopup;
        
        public GenericPopupService(IUiService uiService)
        {
            _uiService = uiService;
        }
        
        public void ShowAcceptPopup(string title, string message, Action<bool> callback)
        {
            if (_acceptPopup == null)
            {
                _acceptPopup = _uiService.CreateUi<AcceptPopup>();
                _uiService.MarkUiAsOverlay(_acceptPopup);
            }

            _acceptPopup.Show(callback, title, message);
        }
    }
}
