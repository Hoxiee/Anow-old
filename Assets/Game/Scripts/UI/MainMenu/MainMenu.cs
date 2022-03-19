using DG.Tweening;
using Game.Scripts.Core.MenuManagement;
using Game.Scripts.UI.CharacterSelectorUI;
using Game.Scripts.UI.LobbyUI;
using Game.Scripts.UI.ModManagerUI;
using Game.Scripts.UI.SettingsUI;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Menu = Game.Scripts.Core.MenuManagement.Menu;

namespace Game.Scripts.UI.MainMenu
{
    public class MainMenu : Core.MenuManagement.Menu
    {
        [SerializeField] private RectTransform startContent;
        
        private MenuManager _menuManager;

        private void Start()
        {
            _menuManager = FindObjectOfType<MenuManager>();

            OnDisable();
        }

        private void OnDisable()
        {
            startContent.anchoredPosition = new Vector2(-384, 0);
            startContent.gameObject.SetActive(false);
        }

        public void Button_Start()
        {
            if (startContent.gameObject.activeSelf == false)
            {
                startContent.gameObject.SetActive(true);
                startContent.DOAnchorPos(Vector2.zero, 0.25f);
            }
            else
            {
                var tweener = startContent.DOAnchorPos(new Vector2(-384, 0), 0.25f);
                tweener.onComplete += () => startContent.gameObject.SetActive(false);
            }
        }

        public void Button_Start_SinglePlayer()
        {
            _menuManager.Show<CharacterSelectorMenu>();
        }

        public void Button_Start_MultiPlayer()
        {
            _menuManager.Show<LobbyMenu>();
        }

        public void Button_Mods()
        {
            _menuManager.Show<ModManagerMenu>();
        }
        
        public void Button_Settings()
        {
            _menuManager.Show<SettingsMenu>();
        }

        public void Button_Exit()
        {
#if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        public void Button_Editor()
        {
            SceneManager.LoadSceneAsync("ModEditor", LoadSceneMode.Single);
        }
    }
}