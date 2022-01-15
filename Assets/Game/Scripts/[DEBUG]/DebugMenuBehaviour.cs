using System;
using Game.Scripts.Core.DiscordIntegration;
using Game.Scripts.Gameplay;
using Game.Scripts.Gameplay.Player.Character;
using Game.Scripts.UI.CharacterSelectorUI;
using Game.Scripts.UI.DataPackUI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts._DEBUG_
{
    public class DebugMenuBehaviour : MonoBehaviour
    {
        [Header("Info")]
        [SerializeField] private DebugMenuStates currentDebugState;

        [Header("General")]
        [SerializeField] private bool logging;
        
        [Header("Menu and Console")]
        [SerializeField] private GameObject debugMenu;
        [SerializeField] private GameObject console;
        [SerializeField] private Text consoleText;
        
        [Header("All menu manager")]
        [SerializeField] private CharacterSelectorMenu menuSelector;
        [SerializeField] private DataPackMenu menuDataPack;

        [Header("Character state")]
        [SerializeField] private GameObject characterActiveState;
        [SerializeField] private Text characterStatesLabel;
        [Space]
        [SerializeField] private Button buttonResetStamina;
        [SerializeField] private InputField inputFieldDamageCount;
        
        [Header("Another components")]
        [SerializeField] private DiscordBehaviour discord;

        private CharacterBehaviour _character;

        private void Start()
        {
            debugMenu.SetActive(false);
            console.SetActive(false);
            ClearMenu();

            Application.logMessageReceived += ConsoleLog;
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= ConsoleLog;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                ToggleMenu();
            }

            if (!debugMenu.activeSelf && Input.GetKeyDown(KeyCode.LeftAlt))
            {
                ToggleConsole();
            }

            switch (currentDebugState)
            {
                case DebugMenuStates.None:
                {
                    
                    break;
                }
                case DebugMenuStates.CharacterSelection:
                {
                    
                    break;
                }
                case DebugMenuStates.CharacterActive:
                {
                    _character ??= FindObjectOfType<CharacterBehaviour>();
                    
                    var isCharacter = _character != null;

                    characterActiveState.SetActive(isCharacter);

                    if (!isCharacter)
                        break;

                    // Reset stamina button
                    buttonResetStamina.gameObject.SetActive(_character.Stats.Data.Dash.Type != CharacterDashType.None);

                    #region Character states label
                    characterStatesLabel.transform.parent.gameObject.SetActive(console.activeSelf);
                    if (characterStatesLabel.transform.parent.gameObject.activeSelf)
                    {
                        if (_character.CurrentState() != null)
                        {
                            var states = $"Current State: {_character.CurrentState().GetType().Name}\n";

                            if (_character.PreviousState() != null)
                                states += $"Previous State: {_character.PreviousState().GetType().Name}";

                            characterStatesLabel.text = states;
                        }
                    }
                    #endregion
                    
                    break;
                }
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void ToggleConsole()
        {
            console.SetActive(!console.activeSelf);
        }

        private void ToggleConsole(bool enable)
        {
            console.SetActive(enable);
        }

        private void ToggleMenu()
        {
            debugMenu.SetActive(!debugMenu.activeSelf);
            ToggleConsole(debugMenu.activeSelf);
            
            if (_character == null) return;
            
            if (debugMenu.activeSelf) _character.Input.DeactivateInput();
            else _character.Input.ActivateInput();
        }

        private void ClearMenu()
        {
            _character = null;
            characterActiveState.SetActive(false);
            characterStatesLabel.transform.parent.gameObject.SetActive(false);
        }

        private void ConsoleLog(string condition, string trace, LogType type)
        {
            if (console.activeSelf == false) ToggleConsole();
            
            var color = type switch
            {
                LogType.Error => "#ff1700",
                LogType.Warning => "#ff8e00",
                LogType.Exception => "#f05454",
                LogType.Assert => "white",
                LogType.Log => "white",
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
            };

            consoleText.text += $"\n[{type.ToString()}] <color={color}>{condition}</color>";
        }

        public void ChangeStateToNone()
        {
            ChangeState(DebugMenuStates.CharacterActive);
        }

        public void ChangeStateToCharacterSelection()
        {
            ChangeState(DebugMenuStates.CharacterActive);
        }

        public void ChangeStateToCharacterActive()
        {
            ChangeState(DebugMenuStates.CharacterActive);
        }

        public void ChangeState(DebugMenuStates newState)
        {
            currentDebugState = newState;
            
            ClearMenu();
        }

        public void HealCharacter()
        {
            if (_character.Hp >= _character.Stats.Data.Hp) return;
            
            if (logging)
            {
                Debug.Log($"The character was healed " +
                          $"(<color=orange>{_character.Hp}</color> => " +
                          $"<color=orange>{_character.Stats.Data.Hp}</color>)");
            }

            _character.Heal();
        }

        public void ResetStamina()
        {
            if (_character.DashCount >= _character.Stats.Data.Dash.Count) return;

            if (logging)
            {
                Debug.Log($"The character's stamina has been restored " +
                          $"(<color=orange>{_character.DashCount}</color> => " +
                          $"<color=orange>{_character.Stats.Data.Dash.Count}</color>)");
            }

            _character.ResetStamina();
        }

        public void DamageCharacter()
        {
            if (_character.Hp <= 0) return;
            
            var damageCount = Convert.ToInt32(inputFieldDamageCount.text);
            
            if (logging)
            {
                Debug.Log($"The character has been damaged " +
                          $"(<color=orange>{damageCount}</color>)");
            }
            
            _character.ApplyDamage(damageCount);
        }

        public enum DebugMenuStates
        {
            None,
            CharacterSelection,
            CharacterActive,
        }
    }
}