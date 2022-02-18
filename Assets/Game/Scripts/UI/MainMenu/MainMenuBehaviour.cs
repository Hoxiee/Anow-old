using System;
using Game.Scripts.UI.Base;
using Game.Scripts.UI.CharacterSelectorUI;
using Game.Scripts.UI.DataPackManagementUI;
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

        public void Button_DataPack()
        {
            _menuManager.Show<DataPackManagementMenu>();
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
            SceneManager.LoadSceneAsync("DataPackEditor", LoadSceneMode.Single);
        }
    }
}