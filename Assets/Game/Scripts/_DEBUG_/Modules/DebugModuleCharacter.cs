using System;
using Game.Scripts.Core.Mods;
using Game.Scripts.Core.Mods.Components;
using Game.Scripts.Gameplay.Camera;
using Game.Scripts.Gameplay.Player;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts._DEBUG_.Modules
{
    public class DebugModuleCharacter : DebugModule
    {
        [Header("Cheat panel components")]
        [SerializeField] private Button buttonHeal;
        [SerializeField] private Text textButtonHeal;
        [Space]
        [SerializeField] private Button buttonResetStamina;
        [Space]
        [SerializeField] private Button buttonDamage;
        [SerializeField] private InputField inputDamage;
        
        [Header("State label")]
        [SerializeField] private Text stateLabelText;
        
        private CameraFollowing _cameraFollowing;
        private PlayerSpawner _playerSpawner;
        private PlayerBehaviour _player;

        public override void Enable()
        {
            if (Enabled) return;
        
            Enabled = true;
            
            gameObject.SetActive(Enabled);
        }

        public override void Disable()
        {
            if (Enabled == false) return;
            
            Enabled = false;
            
            gameObject.SetActive(Enabled);
        }

        private void Awake()
        {
            gameObject.SetActive(Enabled);
            
            ModuleReload();
        }

        private void OnDestroy()
        {
            if (_playerSpawner != null)
            {
                _playerSpawner.PlayerSpawned -= OnPlayerSpawned;
            }
        }

        public override void ModuleReload()
        {
            _player = null;
            _playerSpawner = FindObjectOfType<PlayerSpawner>();
            _cameraFollowing = FindObjectOfType<CameraFollowing>();

            if (_playerSpawner != null && _cameraFollowing != null)
            {
                _playerSpawner.PlayerSpawned += OnPlayerSpawned;
            }
            else
            {
                _player = FindObjectOfType<PlayerBehaviour>();

                if (_player == null)
                {
                    Disable();
                }
            }
        }

        public override void ModuleUpdate()
        {
            if (Enabled == false) return;
            
            UpdateCheatPanel();
            UpdateStateLabel();
        }

        private void UpdateCheatPanel()
        {
            buttonResetStamina.gameObject
                .SetActive(_player.CurrentCharacter.Stats.Data.Dash.Type != CharacterComponent.CharacterDashType.None);

            textButtonHeal.text = _player.CurrentCharacter.Hp > 0 ? "heal" : "resurrect";

            buttonHeal.interactable =
                _player.CurrentCharacter.Hp != _player.CurrentCharacter.Stats.Data.Hp ||
                _player.CurrentCharacter.Def != _player.CurrentCharacter.Stats.Data.Def;

            buttonDamage.interactable =
                _player.CurrentCharacter.Hp > 0;

            if (buttonResetStamina.gameObject.activeSelf)
            {
                buttonResetStamina.interactable =
                    _player.CurrentCharacter.Stamina != _player.CurrentCharacter.Stats.Data.Dash.Stamina &&
                    _player.CurrentCharacter.Hp > 0;
            }
        }

        private void UpdateStateLabel()
        {
            stateLabelText.transform.parent.gameObject.SetActive(ConsoleBehaviour.gameObject.activeSelf);
            if (stateLabelText.transform.parent.gameObject.activeSelf)
            {
                if (_player.CurrentCharacter.CurrentState() != null)
                {
                    var states = $"Current State:  {_player.CurrentCharacter.CurrentState().GetType().Name}\n";

                    if (_player.CurrentCharacter.PreviousState() != null)
                        states += $"Previous State: {_player.CurrentCharacter.PreviousState().GetType().Name}";

                    stateLabelText.text = states;
                }
            }
        }

        public bool CharacterExists()
        {
            return _player != null && _player.CurrentCharacter != null;
        }

        public void DeactivateInput()
        {
            _player.CurrentCharacter.Input.DeactivateInput();
        }

        public void ActivateInput()
        {
            _player.CurrentCharacter.Input.ActivateInput();
        }

        public void Button_Heal()
        {
            if (_player.CurrentCharacter.Hp >= _player.CurrentCharacter.Stats.Data.Hp &&
                _player.CurrentCharacter.Def >= _player.CurrentCharacter.Stats.Data.Def) return;

            var isResurrected = false;

            if (_player.CurrentCharacter.Hp <= 0)
            {
                _player.CurrentCharacter.Resurrect();
                isResurrected = true;
            }

            if (isResurrected == false)
            {
                _player.CurrentCharacter.ResetDef();
                _player.CurrentCharacter.Heal();
            }

            if (ConsoleBehaviour != null && ConsoleBehaviour.Logging)
            {
                var value = isResurrected ? "resurrected" : "healed";
                Debug.Log($"The character was <color=orange>{value}</color>");
            }
        }

        public void Button_ResetStamina()
        {
            if (_player.CurrentCharacter.Stamina >= _player.CurrentCharacter.Stats.Data.Dash.Stamina) return;

            if (ConsoleBehaviour != null && ConsoleBehaviour.Logging)
            {
                Debug.Log($"The character's <color=orange>stamina</color> has been restored " +
                          $"(<color=orange>{_player.CurrentCharacter.Stamina}</color> => " +
                          $"<color=orange>{_player.CurrentCharacter.Stats.Data.Dash.Stamina}</color>)");
            }

            _player.CurrentCharacter.ResetStamina();
        }

        public void Button_Damage()
        {
            if (_player.CurrentCharacter.Hp <= 0) return;
            
            var damageCount = Convert.ToInt32(inputDamage.text);
            
            if (ConsoleBehaviour != null && ConsoleBehaviour.Logging)
            {
                Debug.Log($"The character has been <color=orange>damaged</color> " +
                          $"(<color=orange>{damageCount}</color>)");
            }
            
            _player.CurrentCharacter.ApplyDamage(damageCount);
        }

        public void OnZoomChanged(float value)
        {
            _cameraFollowing.ChangeZoom(value);
        }

        private void OnPlayerSpawned(PlayerBehaviour player)
        {
            _player = player;
        }
    }
}