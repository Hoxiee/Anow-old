using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DG.Tweening;
using Game.Scripts.Core.DataPack;
using Game.Scripts.Gameplay.Camera;
using Game.Scripts.Gameplay.Player;
using Game.Scripts.UI.Base;
using Game.Scripts.UI.CharacterSelectorUI;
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
        
        [Header("Debug Menu and Console")]
        [SerializeField] private RectTransform debugMenu;
        [SerializeField] private RectTransform console;
        [SerializeField] private Text consoleText;

        [Header("Debug Menu components")]
        [SerializeField] private RectTransform sectionManagers;
        [SerializeField] private Button buttonManagersToggle;
        [Space]
        [SerializeField] private RectTransform managerMenuContent;
        [SerializeField] private Button buttonMenu;
        [Space]
        [SerializeField] private RectTransform managerSceneContent;

        [Header("Character active state")]
        [SerializeField] private RectTransform characterCheatPanel;
        [SerializeField] private Text characterStatesLabel;
        [Space]
        [SerializeField] private Button buttonCharacterHeal;
        [SerializeField] private Button buttonCharacterDamage;
        [SerializeField] private Button buttonCharacterResetStamina;
        [SerializeField] private InputField inputFieldCharacterDamage;
        [SerializeField] private Slider sliderCameraZoom;

        [Header("Components")]
        [SerializeField] private CameraFollowing _cameraFollowing;
        
        private readonly List<string> _logLines = new List<string>();
        private bool _sectionManagersIsOpen = true;

        private PlayerBehaviour _player;
        private PlayerSpawner _playerSpawner;
        private MenuManager _menuManager;
        private Text _buttonCharacterHealText;

        private void Start()
        {
            DontDestroyOnLoad(this);
            
            debugMenu.gameObject.SetActive(false);
            console.gameObject.SetActive(false);
            ClearMenu();

            _playerSpawner = FindObjectOfType<PlayerSpawner>();
            _menuManager = FindObjectOfType<MenuManager>();
            
            _buttonCharacterHealText = buttonCharacterHeal.GetComponentInChildren<Text>();

            foreach (var menu in _menuManager.Menus)
            {
                var menuButton = Instantiate(buttonMenu, managerMenuContent.transform);
                menuButton.gameObject.SetActive(true);
                menuButton.GetComponentInChildren<Text>().text = Regex
                        .Replace(menu.GetType().Name, @"([A-Z])", @" $1")
                        .Replace("Behaviour", "");
                
                menuButton.onClick.AddListener(() =>
                {
                    if (_menuManager.CurrentMenu != null && _menuManager.CurrentMenu.GetType() == menu.GetType())
                    {
                        _menuManager.CurrentMenu.Hide();
                    }
                    else
                    {
                        _menuManager.Show(menu);
                    }
                });
            }
            
            _playerSpawner.PlayerSpawned += OnPlayerSpawned;

            Application.logMessageReceived += ConsoleLog;
        }

        private void OnDisable()
        {
            _playerSpawner.PlayerSpawned -= OnPlayerSpawned;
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

            if ((_menuManager.CurrentMenu != null || _player == null || _player.CurrentCharacter == null) == false)
                ChangeState(DebugMenuStates.CharacterActive);
            else if (_menuManager.CurrentMenu != null && _menuManager.CurrentMenu.GetType() == typeof(CharacterSelectorMenu))
                return;
            else 
                ChangeState(DebugMenuStates.None);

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
                    characterCheatPanel.gameObject.SetActive(true);
                    
                    buttonCharacterResetStamina.gameObject
                        .SetActive(_player.CurrentCharacter.Stats.Data.Dash.Type != CharacterDashType.None);

                    _buttonCharacterHealText.text = _player.CurrentCharacter.Hp > 0 ? "heal" : "resurrect";
                    
                    buttonCharacterHeal.interactable =
                        _player.CurrentCharacter.Hp != _player.CurrentCharacter.Stats.Data.Hp ||
                        _player.CurrentCharacter.Def != _player.CurrentCharacter.Stats.Data.Def;
                    
                    buttonCharacterDamage.interactable =
                        _player.CurrentCharacter.Hp > 0;

                    if (buttonCharacterResetStamina.gameObject.activeSelf)
                    {
                        buttonCharacterResetStamina.interactable =
                            _player.CurrentCharacter.Stamina != _player.CurrentCharacter.Stats.Data.Dash.Stamina &&
                            _player.CurrentCharacter.Hp > 0;
                    }

                    #region Character states label
                    characterStatesLabel.transform.parent.gameObject.SetActive(console.gameObject.activeSelf);
                    if (characterStatesLabel.transform.parent.gameObject.activeSelf)
                    {
                        if (_player.CurrentCharacter.CurrentState() != null)
                        {
                            var states = $"Current State: {_player.CurrentCharacter.CurrentState().GetType().Name}\n";

                            if (_player.CurrentCharacter.PreviousState() != null)
                                states += $"Previous State: {_player.CurrentCharacter.PreviousState().GetType().Name}";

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
            
            if (_player == null || _player.CurrentCharacter == null) return;
            
            if (debugMenu.gameObject.activeSelf) _player.CurrentCharacter.Input.DeactivateInput();
            else _player.CurrentCharacter.Input.ActivateInput();
        }

        private void ClearMenu()
        {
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

            _logLines.Add(
                $"<color=#b8b8b8>[{DateTime.Now:h:mm:ss}]</color><color={color}>[{type.ToString()}] {condition}</color>");

            if (_logLines.Count > 30)
            {
                _logLines.RemoveAt(0);
            }

            var logString = string.Empty;
            _logLines.ForEach(x => logString += $"\n{x}");
            consoleText.text = logString;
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

        public void ChangeState(DebugMenuStates newState)
        {
            if (currentDebugState == newState) return;
            
            currentDebugState = newState;
            
            ClearMenu();
        }

        public void ButtonMenuManagerLastMenu()
        {
            _menuManager.ShowLast();
        }
        
        public void ButtonMenuManagerCloseMenu()
        {
            if (_menuManager.CurrentMenu != null)
            {
                _menuManager.CurrentMenu.Hide();
            }
        }

        public void ButtonHealCharacter()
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

            if (logging)
            {
                var value = isResurrected ? "resurrected" : "healed";
                Debug.Log($"The character was <color=orange>{value}</color>");
            }
        }

        public void ButtonResetStamina()
        {
            if (_player.CurrentCharacter.Stamina >= _player.CurrentCharacter.Stats.Data.Dash.Stamina) return;

            if (logging)
            {
                Debug.Log($"The character's <color=orange>stamina</color> has been restored " +
                          $"(<color=orange>{_player.CurrentCharacter.Stamina}</color> => " +
                          $"<color=orange>{_player.CurrentCharacter.Stats.Data.Dash.Stamina}</color>)");
            }

            _player.CurrentCharacter.ResetStamina();
        }

        public void ButtonDamageCharacter()
        {
            if (_player.CurrentCharacter.Hp <= 0) return;
            
            var damageCount = Convert.ToInt32(inputFieldCharacterDamage.text);
            
            if (logging)
            {
                Debug.Log($"The character has been <color=orange>damaged</color> " +
                          $"(<color=orange>{damageCount}</color>)");
            }
            
            _player.CurrentCharacter.ApplyDamage(damageCount);
        }

        public void OnZoomChanged()
        {
            _cameraFollowing.ChangeZoom(sliderCameraZoom.value);
        }

        private void OnPlayerSpawned(PlayerBehaviour player)
        {
            _player = player;
        }

        public enum DebugMenuStates
        {
            None,
            CharacterSelection,
            CharacterActive,
        }
    }
}