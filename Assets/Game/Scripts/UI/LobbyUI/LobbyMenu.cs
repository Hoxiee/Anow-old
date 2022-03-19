using Game.Scripts.Core.MenuManagement;
using Game.Scripts.UI.Base;

namespace Game.Scripts.UI.LobbyUI
{
    public class LobbyMenu : Menu
    {
        public void Button_Back()
        {
            FindObjectOfType<MenuManager>()?.ShowLast();
        }
    }
}