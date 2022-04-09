using Game.Scripts.Core.MenuManagement;
using Game.Scripts.UI.Base.Components;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.SettingsUI
{
    public class SettingsMenu : Menu
    {
        [Header("General")]
        [SerializeField] private TabGroup tabGroupHeader;
        [SerializeField] private Button buttonBackMenu;

        private MenuManager _menuManager;

        private void Awake()
        {
            _menuManager = FindObjectOfType<MenuManager>();
        }

        private void OnEnable()
        {
            buttonBackMenu.interactable = _menuManager != null && _menuManager.HasLast();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                tabGroupHeader.SelectPreviousTab();
            }
            else if (Input.GetKeyDown(KeyCode.E))
            {
                tabGroupHeader.SelectNextTab();
            }
        }
    }
}
