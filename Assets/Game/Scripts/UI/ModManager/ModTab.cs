using Game.Scripts.Core.Mods;
using Game.Scripts.UI.ModManager.Pages;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.ModManager
{
    [RequireComponent(typeof(TabButton))]
    public class ModTab : MonoBehaviour
    {
        [Header("Visual")]
        [SerializeField] private Image tabImage;
        [SerializeField] private Text tabText;
        
        private ModManagerCollection _menu;
        private ModInfo _modInfo;

        public void Init(ModManagerCollection menu, ModInfo modInfo)
        {
            _menu = menu;
            _modInfo = modInfo;

            if (_modInfo.Icon != null)
            {
                tabImage.sprite = _modInfo.Icon;
            }
            tabText.text = _modInfo.Name;
        }

        public void UpdateModDetails()
        {
            _menu.UpdateDetails(_modInfo);
            Debug.Log($"Add - {_modInfo.Name}");
        }

        public void ClearModDetails()
        {
            _menu.ClearDetails();
            Debug.Log($"Clear - {_modInfo.Name}");
        }
    }
}