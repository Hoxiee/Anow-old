using Game.Scripts.Core.MenuManagement;
using Game.Scripts.UI.ModManager.Pages;
using UnityEngine;

namespace Game.Scripts.UI.ModManager
{
    public class ModManagerMenu : Menu
    {
        [Header("General")]
        [SerializeField] private ModManagerCollection modManagerCollection;
        [SerializeField] private ModManagerDiscover modManagerDiscover;

        public void Button_Control_Enable()
        {
            
        }
    }
}