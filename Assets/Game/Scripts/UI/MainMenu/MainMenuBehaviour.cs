using System;
using Game.Scripts.UI.Base;
using Game.Scripts.UI.CharacterSelectorUI;
using Game.Scripts.UI.ModManagerUI;
using Game.Scripts.UI.SettingsUI;
using UnityEngine;
using UnityEngine.SceneManagement;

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
            Application.Quit();
        }

        public void Button_Editor()
        {
            SceneManager.LoadSceneAsync("ModEditor", LoadSceneMode.Single);
        }
    }
}