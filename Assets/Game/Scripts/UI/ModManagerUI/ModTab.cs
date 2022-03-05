using Game.Scripts.Core.Mods;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.ModManagerUI
{
    public class ModTab : MonoBehaviour
    {
        [SerializeField] private bool enabledMod;

        [Header("Visual")]
        [SerializeField] private Image tabImage;
        [SerializeField] private Text tabText;
        
        private ModManagerMenu _menu;
        private ModInfo _modInfo;

        public void Init(ModManagerMenu menu, ModInfo modInfo)
        {
            _menu = menu;
            _modInfo = modInfo;

            if (_modInfo.Icon != null)
            {
                tabImage.sprite = _modInfo.Icon;
            }
            tabText.text = _modInfo.Name;
        }

        public void SetEnable(bool value)
        {
            enabledMod = value;
        }
        
        public void UpdateModDetails()
        {
            _menu.UpdateDetails(_modInfo);
        }

        public void ClearModDetails()
        {
            _menu.ClearDetails();
        }
    }
}