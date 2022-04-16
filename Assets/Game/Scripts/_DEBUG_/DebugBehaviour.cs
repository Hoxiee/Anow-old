using Game.Scripts._DEBUG_.Modules;
using Game.Scripts.Core.MenuManagement;
using Game.Scripts.Core.Mods;
using Game.Scripts.Gameplay.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Game.Scripts._DEBUG_
{
    public class DebugBehaviour : MonoBehaviour
    {
        private DebugBehaviour _instance;
        
        [SerializeField] private DebugMenuState state;
        [SerializeField] private bool logging;

        [Header("General")]
        [SerializeField] private RectTransform debugMenu;

        [Header("Modules")]
        [SerializeField] private DebugModuleCharacter moduleCharacter;
        [SerializeField] private DebugModuleManagers moduleManagers;
        
        [Header("Android buttons")]
        [SerializeField] private RectTransform androidButtons;

        public MenuManager MenuManager { get; private set; }
        public bool Logging { get; }

        private readonly InputAction _toggleDebugMenuInput = new();

        public DebugBehaviour()
        {
            Logging = logging;
        }

        private void Awake()
        {
            if (_instance == false)
            {
                _instance = this;
                transform.SetParent(null);
                DontDestroyOnLoad(_instance);
            }
            else
            {
                Destroy(gameObject);
            }

            moduleCharacter.Init(this);
            moduleManagers.Init(this, true);
            
            _toggleDebugMenuInput.AddBinding("<Keyboard>/tab", "SlowTap(duration=0.4)");
            _toggleDebugMenuInput.AddBinding("<XInputController>/select", "SlowTap(duration=1)");
            _toggleDebugMenuInput.Enable();
            
            _toggleDebugMenuInput.performed += _ => ToggleMenu();

            SceneManager.sceneLoaded += OnSceneChanged;
        }

        private void Start()
        {
            debugMenu.gameObject.SetActive(false);
            
#if UNITY_STANDALONE
            androidButtons.gameObject.SetActive(false);
#else
            androidButtons.gameObject.SetActive(true);
#endif
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneChanged;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.X))
            {
                var playerSpawner = FindObjectOfType<PlayerSpawner>();
                playerSpawner.SpawnPlayer().ChangeCharacter(ModLoader.ModStorage.AllCharacters[0]);
            } // ! 

            ChangeToSuitableState();

            switch (state)
            {
                case DebugMenuState.CharacterActive:
                {
                    moduleCharacter.Enable();
                    moduleCharacter.ModuleUpdate();
                    break;
                }
                case DebugMenuState.None:
                {
                    moduleCharacter.Disable();
                    break;
                }
            }
        }

        public void ToggleMenu()
        {
            debugMenu.gameObject.SetActive(!debugMenu.gameObject.activeSelf);
            
            moduleCharacter.ModuleReload();

            if (moduleCharacter.CharacterExists() == false) return;

            if (debugMenu.gameObject.activeSelf)
                moduleCharacter.DeactivateInput();
            else
                moduleCharacter.ActivateInput();
        }

        private void ChangeToSuitableState()
        {
            if (MenuManager != null && MenuManager.CurrentMenu == null && moduleCharacter.CharacterExists())
            {
                ChangeState(DebugMenuState.CharacterActive);
            }
            else
            {
                ChangeState(DebugMenuState.None);
            }
        }

        private void ChangeState(DebugMenuState newState)
        {
            state = newState;
        }

        private void OnSceneChanged(Scene scene, LoadSceneMode loadSceneMode)
        {
            MenuManager = FindObjectOfType<MenuManager>();
            
            moduleCharacter.ModuleReload();
            moduleManagers.ModuleReload();
        }

        public enum DebugMenuState
        {
            None,
            CharacterActive
        }
    }
}