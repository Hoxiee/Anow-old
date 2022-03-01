using Game.Scripts.Core.Mods;
using UnityEngine;

namespace Game.Scripts.UI.ModManagerUI
{
    public class ModTab : MonoBehaviour
    {
        [SerializeField] private bool enabledMod;
        
        private ModManagerMenu _menu;
        private ModInfo _modInfo;

        public void Init(ModManagerMenu menu, ModInfo modInfo)
        {
            _menu = menu;
            _modInfo = modInfo;
        }

        public void SetEnable(bool value)
        {
            enabledMod = value;
        }
        
        public void UpdateModDetails()
        {
            _menu.UpdateDetails(_modInfo);
        }

        public void DisableModDetails()
        {
            _menu.DisableDetails(_modInfo);
        }
    }
}