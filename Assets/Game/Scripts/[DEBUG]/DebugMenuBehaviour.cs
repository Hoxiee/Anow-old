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
        [SerializeField] private DebugMenuStates currentDebugState;
        [Header("General Menu and Console")]
        [SerializeField] private GameObject debugMenu;
        [SerializeField] private GameObject console;
        [SerializeField] private Text consoleText;
        [SerializeField] private GameObject sectionCharacterStatesLogger;
        [SerializeField] private Text characterStatesLoggerText;
        [Header("All menu")]
        [SerializeField] private CharacterSelectorMenu menuSelector;
        [SerializeField] private DataPackMenu menuDataPack;
        [Header("Another")]
        [SerializeField] private DiscordBehaviour discord;
        [Header("Menu states")]
        [SerializeField] private GameObject sectionStateCharacterActive;
        [Header("Menu components")]
        [SerializeField] private Button buttonResetStamina;
        [Space]
        [SerializeField] private InputField inputFieldDamageCount;

        private CharacterBehaviour _character;
        private bool _consoleWasOpen;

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

                    sectionStateCharacterActive.SetActive(isCharacter);

                    if (!isCharacter)
                        break;

                    buttonResetStamina.gameObject.SetActive(_character.Stats.Data.Dash.Type != CharacterDashType.None);

                    sectionCharacterStatesLogger.SetActive(console.activeSelf);
                    
                    if (sectionCharacterStatesLogger.activeSelf)
                    {
                        if (_character.CurrentState() != null)
                        {
                            var states = $"State: {_character.CurrentState().GetType().Name}\n";

                            if (_character.PreviousState() != null)
                                states += $"Prev State: {_character.PreviousState().GetType().Name}";

                            characterStatesLoggerText.text = states;
                        }
                    }
                    
                    break;
                }
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void ToggleConsole()
        {
            _consoleWasOpen = console.activeSelf;
            
            console.SetActive(!console.activeSelf);
        }

        private void ToggleConsole(bool enable)
        {
            _consoleWasOpen = console.activeSelf;
            
            console.SetActive(enable);
        }

        private void ToggleMenu()
        {
            debugMenu.SetActive(!debugMenu.activeSelf);
            
            if (debugMenu.activeSelf)
                ToggleConsole(true);
            else
                ToggleConsole(_consoleWasOpen);

            if (currentDebugState == DebugMenuStates.CharacterActive)
                _character ??= FindObjectOfType<CharacterBehaviour>();
            else return;

            if (_character == null) return;
            
            if (debugMenu.activeSelf) _character.Input.DeactivateInput();
            else _character.Input.ActivateInput();
        }

        private void ClearMenu()
        {
            _character = null;
            sectionStateCharacterActive.SetActive(false);
            sectionCharacterStatesLogger.SetActive(false);
        }

        private void ConsoleLog(string condition, string trace, LogType type)
        {
            var logTypeColor = "white";

            switch (type)
            {
                case LogType.Error:
                    logTypeColor = "ff1700";
                    break;
                case LogType.Warning:
                    logTypeColor = "ff8e00";
                    break;
                case LogType.Exception:
                    logTypeColor = "f05454";
                    break;
            }
            
            consoleText.text += $"\n[{type.ToString()}] <color={logTypeColor}>{condition}</color>"; 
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
            
            if (currentDebugState != newState) ClearMenu();
        }

        public void HealCharacter()
        {
            Debug.Log(_character.Hp);
            _character.Heal();
        }

        public void ResetStamina()
        {
            _character.ResetStamina();
        }
        
        public void DamageCharacter()
        {
            var damageCount = Convert.ToInt32(inputFieldDamageCount.text);
            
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