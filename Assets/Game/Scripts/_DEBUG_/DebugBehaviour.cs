using Game.Scripts._DEBUG_.Modules;
using Game.Scripts.Core.MenuManagement;
using Game.Scripts.Core.Mods;
using Game.Scripts.Gameplay.Player;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.Scripts._DEBUG_
{
    public class DebugBehaviour : MonoBehaviour
    {
        [SerializeField] private DebugMenuState state;

        [Header("General")]
        [SerializeField] private RectTransform debugMenu;
        [SerializeField] private ConsoleBehaviour debugConsole;

        [Header("Modules")]
        [SerializeField] private DebugModuleCharacter moduleCharacter;
        [SerializeField] private DebugModuleManagers moduleManagers;
        
        [Header("Android buttons")]
        [SerializeField] private RectTransform androidButtons;
        [SerializeField] private Button buttonToggleConsole;

        public MenuManager MenuManager { get; private set; }

        private void Awake()
        {
            if (FindObjectsOfType<DebugBehaviour>()?.Length == 1)
            {
                DontDestroyOnLoad(this);
            }
            else
            {
                Destroy(gameObject);
            }

            moduleCharacter.Init(this, debugConsole);
            moduleManagers.Init(this, debugConsole, true);

            SceneManager.sceneLoaded += OnSceneChanged;
        }

        private void Start()
        {
            debugMenu.gameObject.SetActive(false);
            
#if UNITY_STANDALONE
            androidButtons.gameObject.SetActive(false);
#else
            androidButtons.gameObject.SetActive(true);
            
            if (debugConsole == null)
            {
                buttonToggleConsole.gameObject.SetActive(false);
            }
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
                playerSpawner.SpawnPlayer().ChangeCharacter(ModLoader.Instance.ModStorage.AllCharacters[0]);
            } // ! 
            
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                ToggleMenu();
            }
            
            if (Input.GetKeyDown(KeyCode.RightAlt))
            {
                if (moduleManagers.Enabled)
                {
                    moduleManagers.Disable();
                }
                else
                {
                    moduleManagers.Enable();
                }
            }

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

        private void ToggleMenu()
        {
            debugMenu.gameObject.SetActive(!debugMenu.gameObject.activeSelf);
            
            moduleCharacter.ModuleReload();

            if (moduleCharacter.CharacterExists() == false) return;

            if (debugMenu.gameObject.activeSelf)
                moduleCharacter.DeactivateInput();
            else
                moduleCharacter.ActivateInput();
        }

        public void Button_Android_ToggleDebugMenu()
        {
            ToggleMenu();
        }
        
        public void Button_Android_ToggleConsole()
        {
            if (debugConsole == null) return;
            
            debugConsole.ToggleConsole();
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
            if (debugConsole != null && debugConsole.Logging)
            {
                Debug.Log($"<color=#FFF666>Scene changed</color> => <color=lime>\"{scene.name}\"</color>");
            }
            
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