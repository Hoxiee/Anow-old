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
        public CharacterSelectorMenu _menuSelector;
        public DataPackMenu _menuDataPack;
        public CharacterBehaviour _character;
        public DiscordBehaviour _discord;
        [Header("Components")]
        public Text debugText;

        private bool _startRender;
        
        private void Update()
        {
            
            if (Input.GetKeyDown(KeyCode.K))
                _menuSelector.OpenMenu();
            else if (Input.GetKeyDown(KeyCode.L))
                _menuSelector.CloseMenu();
            
            if (Input.GetKeyDown(KeyCode.I))
                _menuDataPack.OpenMenu();
            else if (Input.GetKeyDown(KeyCode.O))
                _menuDataPack.CloseMenu();
            
            if (Input.GetKeyDown(KeyCode.R))
                _character.ApplyDamage(1);
            if (Input.GetKeyDown(KeyCode.T))
                _character.ApplyDamage(2);
            
            if (Input.GetKeyDown(KeyCode.Minus))
                _discord.SetState("In Game");
            if (Input.GetKeyDown(KeyCode.Equals))
                _discord.SetState("In Menu");

            if (_startRender && _character.CurrentState() != null)
            {
                var dbt = $"State: {_character.CurrentState().GetType().Name}\n";

                if (_character.PreviousState() != null)
                    dbt += $"Prev State: {_character.PreviousState().GetType().Name}";
                
                debugText.text = dbt;
            }
        }

        public void StartRender()
        {
            _startRender = true;
            _character = FindObjectOfType<CharacterBehaviour>();
        }
    }
}