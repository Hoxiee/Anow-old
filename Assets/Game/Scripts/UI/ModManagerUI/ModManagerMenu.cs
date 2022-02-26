using Game.Scripts.UI.Base;

namespace Game.Scripts.UI.ModManagerUI
{
    public class ModManagerMenu : Menu
    {
        private MenuManager _menuManager;

        private void Start()
        {
            _menuManager = FindObjectOfType<MenuManager>();
        }

        public override void Show()
        {
            base.Show();
            
            
        }

        public override void Hide()
        {
            base.Hide();
            
            
        }

        public void Button_Back()
        {
            _menuManager.ShowLast();
        }
    }
}