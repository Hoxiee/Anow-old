using System;
using System.Collections.Generic;
using DG.Tweening;
using Game.Scripts.Core.DataPack;
using Game.Scripts.Gameplay.Player.Character;
using Game.Scripts.UI.Base;
using Game.Scripts.UI.CharacterSelectorUI;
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
        
        [Header("Debug Menu and Console")]
        [SerializeField] private RectTransform debugMenu;
        [SerializeField] private RectTransform console;
        [SerializeField] private Text consoleText;

        [Header("Debug Menu components")]
        [SerializeField] private RectTransform sectionManagers;
        [SerializeField] private Button buttonManagersToggle;
        [Space]
        [SerializeField] private RectTransform managerMenuObject;
        [SerializeField] private RectTransform managerSceneObject;

        [Header("Character active state")]
        [SerializeField] private RectTransform characterCheatPanel;
        [SerializeField] private Text characterStatesLabel;
        [Space]
        [SerializeField] private Button buttonCharacterHeal;
        [SerializeField] private Button buttonCharacterDamage;
        [SerializeField] private Button buttonCharacterResetStamina;
        [SerializeField] private InputField inputFieldCharacterDamage;
        
        private CharacterBehaviour _character;
        private readonly List<string> _logLines = new List<string>();
        private bool _sectionManagersIsOpen;

        private MenuManager _menuManager;
        private Text _buttonCharacterHealText;

        private void Start()
        {
            debugMenu.gameObject.SetActive(false);
            console.gameObject.SetActive(false);
            ClearMenu();

            _buttonCharacterHealText = buttonCharacterHeal.GetComponentInChildren<Text>();
            _menuManager = FindObjectOfType<MenuManager>();
            
            sectionManagers.gameObject.SetActive(false);
            sectionManagers.anchoredPosition = new Vector2(400, sectionManagers.anchoredPosition.y);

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

            if (!debugMenu.gameObject.activeSelf && Input.GetKeyDown(KeyCode.LeftAlt))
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

                    characterCheatPanel.gameObject.SetActive(isCharacter);

                    if (!isCharacter)
                        break;
                    
                    buttonCharacterResetStamina.gameObject
                        .SetActive(_character.Stats.Data.Dash.Type != CharacterDashType.None);

                    _buttonCharacterHealText.text = _character.Hp > 0 ? "heal" : "resurrect";
                    
                    buttonCharacterHeal.interactable =
                        _character.Hp != _character.Stats.Data.Hp ||
                        _character.Def != _character.Stats.Data.Def;
                    
                    buttonCharacterDamage.interactable =
                        _character.Hp > 0;

                    if (buttonCharacterResetStamina.gameObject.activeSelf)
                    {
                        buttonCharacterResetStamina.interactable =
                            _character.Stamina != _character.Stats.Data.Dash.Stamina &&
                            _character.Hp > 0;
                    }

                    #region Character states label
                    characterStatesLabel.transform.parent.gameObject.SetActive(console.gameObject.activeSelf);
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
            console.gameObject.SetActive(!console.gameObject.activeSelf);
        }

        private void ToggleConsole(bool enable)
        {
            console.gameObject.SetActive(enable);
        }

        private void ToggleMenu()
        {
            debugMenu.gameObject.SetActive(!debugMenu.gameObject.activeSelf);
            ToggleConsole(debugMenu.gameObject.activeSelf);
            
            if (_character == null) return;
            
            if (debugMenu.gameObject.activeSelf) _character.Input.DeactivateInput();
            else _character.Input.ActivateInput();
        }

        private void ClearMenu()
        {
            _character = null;
            characterCheatPanel.gameObject.SetActive(false);
            characterStatesLabel.transform.parent.gameObject.SetActive(false);
        }

        private void ConsoleLog(string condition, string trace, LogType type)
        {
            if (console.gameObject.activeSelf == false) ToggleConsole();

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

        public void ToggleSectionManagers()
        {
            _sectionManagersIsOpen = !_sectionManagersIsOpen;

            const float tweenDuration = .25f;
            
            buttonManagersToggle.interactable = false;

            if (_sectionManagersIsOpen)
            {
                sectionManagers.gameObject.SetActive(_sectionManagersIsOpen);

                sectionManagers.DOAnchorPosX(0, tweenDuration);
                Invoke(nameof(AfterSectionManagersOpened), tweenDuration);
            }
            else
            {
                sectionManagers.DOAnchorPosX(400, tweenDuration);
                Invoke(nameof(AfterSectionManagersClosed), tweenDuration);
            }
        }

        private void AfterSectionManagersOpened()
        {
            buttonManagersToggle.interactable = true;
        }

        private void AfterSectionManagersClosed()
        {
            sectionManagers.gameObject.SetActive(_sectionManagersIsOpen);
            buttonManagersToggle.interactable = true;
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

        public void MenuManagerCloseMenu()
        {
            _menuManager.CurrentMenu.Hide();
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
            
            var damageCount = Convert.ToInt32(inputFieldCharacterDamage.text);
            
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