using Game.Scripts.Core.DiscordIntegration;
using Game.Scripts.Core.Settings;
using Game.Scripts.Gameplay.Player.Character;
using Game.Scripts.UI.CharacterSelectorUI;
using Game.Scripts.UI.DataPackUI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts._DEBUG_
{
    public class DebugInputBehaviour : MonoBehaviour
    {
        public DataPackMenu _menuDataPack;
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.I))
                _menuDataPack.OpenMenu();
            else if (Input.GetKeyDown(KeyCode.O))
                _menuDataPack.CloseMenu();
        }
    }
}