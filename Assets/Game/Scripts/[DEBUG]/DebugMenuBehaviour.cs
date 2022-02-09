using System;
using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.DataPack;
using Game.Scripts.Gameplay;
using Game.Scripts.Gameplay.Player.Character;
using Game.Scripts.UI.CharacterSelectorUI;
using Game.Scripts.UI.DataPackUI;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts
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

        private CharacterBehaviour _character;
        private readonly List<string> _logLines = new List<string>();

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
                    ClearMenu();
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

            _logLines.Add($"<color=#b8b8b8>[{DateTime.Now:h:mm:ss}]</color><color={color}>[{type.ToString()}] {condition}</color>");

            if (_logLines.Count > 30)
            {
                _logLines.RemoveAt(0);
            }

            consoleText.text = string.Empty;
            _logLines.ForEach(x => consoleText.text += $"\n{x}");
        }
        
        public void ChangeStateToNone()
        {
            ChangeState(DebugMenuStates.None);
        }

        public void ChangeStateToCharacterSelection()
        {
            ChangeState(DebugMenuStates.CharacterSelection);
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
            if (_character.Hp >= _character.Stats.Data.Hp && _character.Def >= _character.Stats.Data.Def) return;

            var isResurrected = false;
            
            if (_character.Hp <= 0)
            {
                _character.Resurrect();
                isResurrected = true;
            }

            if (isResurrected == false)
            {
                _character.ResetDef();
                _character.Heal();
            }

            if (logging)
            {
                var value = isResurrected ? "resurrected" : "healed";
                Debug.Log($"The character was <color=orange>{value}</color>");
            }
        }

        public void ResetStamina()
        {
            if (_character.Stamina >= _character.Stats.Data.Dash.Stamina) return;

            if (logging)
            {
                Debug.Log($"The character's <color=orange>stamina</color> has been restored " +
                          $"(<color=orange>{_character.Stamina}</color> => " +
                          $"<color=orange>{_character.Stats.Data.Dash.Stamina}</color>)");
            }

            _character.ResetStamina();
        }

        public void DamageCharacter()
        {
            if (_character.Hp <= 0) return;
            
            var damageCount = Convert.ToInt32(inputFieldDamageCount.text);
            
            if (logging)
            {
                Debug.Log($"The character has been <color=orange>damaged</color> " +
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