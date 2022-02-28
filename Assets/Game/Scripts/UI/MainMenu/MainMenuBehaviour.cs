using Game.Scripts.UI.Base;
using Game.Scripts.UI.CharacterSelectorUI;
using Game.Scripts.UI.ModManagerUI;
using Game.Scripts.UI.SettingsUI;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Menu = Game.Scripts.UI.Base.Menu;

namespace Game.Scripts.UI.MainMenu
{
    public class MainMenuBehaviour : Menu
    {
        private MenuManager _menuManager;
        
        private void Start()
        {
            _menuManager = FindObjectOfType<MenuManager>();
        }

        public void Button_Start()
        {
            _menuManager.Show<CharacterSelectorMenu>();
        }

        public void Button_Mods()
        {
            _menuManager.Show<ModManagerMenu>();
        }
        
        public void Button_Settings()
        {
            _menuManager.Show<SettingsMenu>();
        }

        public void Button_Exit()
        {
#if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        public void Button_Editor()
        {
            SceneManager.LoadSceneAsync("ModEditor", LoadSceneMode.Single);
        }
    }
}