using System;
using Game.Scripts.UI.Base;
using Game.Scripts.UI.CharacterSelectorUI;
using Game.Scripts.UI.DataPackManagementUI;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Scripts.UI.MainMenu
{
    public class MainMenuBehaviour : Menu
    {
        private MenuManager _menuManager;
        
        private void Start()
        {
            _menuManager = FindObjectOfType<MenuManager>();
        }

        protected override void Init()
        {
            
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
            Debug.Log("Settings");
        }

        public void ButtonExit()
        {
            Debug.Log("Quit");
            Application.Quit();
        }
    }
}