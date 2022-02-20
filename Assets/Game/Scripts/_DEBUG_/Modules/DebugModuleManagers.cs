using System;
using System.IO;
using System.Text.RegularExpressions;
using DG.Tweening;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Game.Scripts._DEBUG_.Modules
{
    public class DebugModuleManagers : DebugModule
    {
        [SerializeField] private bool isOpen;
        
        [Header("General")]
        [SerializeField] private RectTransform sectionManagers;
        [SerializeField] private Button buttonOpenManagers;

        [Header("Menu Manager")]
        [SerializeField] private RectTransform menuContent;
        [SerializeField] private Button menuButtonPrefab;

        [Header("Scene Manager")]
        [SerializeField] private RectTransform sceneContent;
        [SerializeField] private Button sceneButtonPrefab;
        
        [Header("Animation")]
        [SerializeField] private float openDuration = 0.25f;

        public override void Enable()
        {
            Enabled = true;
            
            buttonOpenManagers.gameObject.SetActive(true);

            sectionManagers.gameObject.SetActive(isOpen);
        }

        public override void Disable()
        {
            Enabled = false;

            buttonOpenManagers.gameObject.SetActive(false);
            
            sectionManagers.gameObject.SetActive(false);
        }

        private void Awake()
        {
            Toggle(isOpen);
        }

        private void Start()
        {
            ModuleReload();
            
            InstantiateSceneButtons();
        }

        public override void ModuleReload()
        {
            if (DebugBehaviour.MenuManager != null)
            {
                DestroyMenuButtons();
                InstantiateMenuButtons();
            }
            else
            {
                DestroyMenuButtons();
            }
        }

        private void InstantiateMenuButtons()
        {
            foreach (var menu in DebugBehaviour.MenuManager.Menus)
            {
                var menuButton = Instantiate(menuButtonPrefab, menuContent.transform);
                menuButton.gameObject.SetActive(true);
                menuButton.GetComponentInChildren<Text>().text = Regex
                    .Replace(menu.GetType().Name, @"([A-Z])", @" $1")
                    .Replace("Behaviour", "");
                
                menuButton.onClick.AddListener(() =>
                {
                    if (DebugBehaviour.MenuManager.CurrentMenu != null && DebugBehaviour.MenuManager.CurrentMenu.GetType() == menu.GetType())
                    {
                        DebugBehaviour.MenuManager.CurrentMenu.Hide();
                    }
                    else
                    {
                        DebugBehaviour.MenuManager.Show(menu);
                    }
                });
            }
        }

        private void InstantiateSceneButtons()
        {
            for (var i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
            {
                var sceneButton = Instantiate(sceneButtonPrefab, sceneContent.transform);
                sceneButton.gameObject.SetActive(true);
                
                var sceneName = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));

                sceneButton.GetComponentInChildren<Text>().text = sceneName;
                
                sceneButton.onClick.AddListener(() =>
                {
                    if (SceneManager.GetActiveScene().name != sceneName)
                    {
                        SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                    }
                });
            }
        }

        private void DestroyMenuButtons()
        {
            foreach (var button in menuContent.GetComponentsInChildren<Button>())
            {
                Destroy(button.gameObject);
            }
        }
        
        public void Button_MenuManager_LastMenu()
        {
            DebugBehaviour.MenuManager.ShowLast();
        }
        
        public void Button_MenuManager_CloseMenu()
        {
            if (DebugBehaviour.MenuManager.CurrentMenu != null)
            {
                DebugBehaviour.MenuManager.CurrentMenu.Hide();
            }
        }

        public void Button_SceneManager_QuitGame()
        {
            Application.Quit();
        }
        
        public void Toggle()
        {
            isOpen = !isOpen;

            Toggle(isOpen);
        }

        public void Toggle(bool open)
        {
            buttonOpenManagers.interactable = false;

            isOpen = open;
            
            if (isOpen)
            {
                sectionManagers.gameObject.SetActive(isOpen);

                sectionManagers.DOAnchorPosX(0, openDuration);
                Invoke(nameof(AfterSectionOpened), openDuration);
            }
            else
            {
                sectionManagers.DOAnchorPosX(400, openDuration);
                Invoke(nameof(AfterSectionClosed), openDuration);
            }
        }

        private void AfterSectionOpened()
        {
            buttonOpenManagers.interactable = true;
        }

        private void AfterSectionClosed()
        {
            sectionManagers.gameObject.SetActive(isOpen);
            buttonOpenManagers.interactable = true;
        }
    }
}