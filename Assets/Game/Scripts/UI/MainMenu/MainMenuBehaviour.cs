using System;
using Game.Scripts.UI.Base;
using Game.Scripts.UI.CharacterSelectorUI;
using Game.Scripts.UI.DataPackManagementUI;
using Game.Scripts.UI.SettingsUI;
using UnityEngine;

namespace Game.Scripts.UI.MainMenu
{
    public class MainMenuBehaviour : Menu
    {
        private MenuManager _menuManager;
        
        private void Start()
        {
            _menuManager = FindObjectOfType<MenuManager>();
        }

        public void ButtonStart()
        {
            _menuManager.Show<CharacterSelectorMenu>();
        }

        public void ButtonDataPack()
        {
            _menuManager.Show<DataPackManagementMenu>();
        }
        
        public void ButtonSettings()
        {
            _menuManager.Show<SettingsMenu>();
        }

        public void ButtonExit()
        {
            Application.Quit();
        }
    }
}