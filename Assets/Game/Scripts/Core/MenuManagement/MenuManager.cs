using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Scripts.Core.MenuManagement
{
    public class MenuManager : MonoBehaviour
    {
        public static MenuManager Instance { get; private set; }
        
        [SerializeField] private Menu currentMenu;
        
        [Header("Menu")]
        [SerializeField] private Menu startingMenu;
        [SerializeField] private Canvas canvasUI;
        [SerializeField] private Menu[] menus;
        [SerializeField] private List<Menu> menuObjects = new();

        [Header("Dialog")]
        [SerializeField] private Dialog dialog;
        
        public Menu CurrentMenu => currentMenu;
        public IEnumerable<Menu> Menus => menus;
        
        private readonly Stack<Menu> _history = new();
        private Dialog _cachedDialog;

        private void Awake()
        {
            if (Instance == false)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            Show(startingMenu);
        }

        private void OnDestroy()
        {
            Instance = null;
        }

        private void Update()
        {
            if (currentMenu == null) return;
            
            if (currentMenu.gameObject.activeSelf == false)
            {
                currentMenu = null;
            }
        }

        public bool HasLast()
        {
            return _history.Count > 0;
        }

        public T GetMenu<T>() where T : Menu
        {
            foreach (var menu in menus)
            {
                if (menu is T tMenu)
                {
                    return tMenu;
                }
            }

            return null;
        }

        public void Show<T>(bool remember = true) where T: Menu
        {
            foreach (var menu in menus)
            {
                if (menu is not T) continue;
                
                if (currentMenu != null)
                {
                    if (remember)
                    {
                        _history.Push(currentMenu);
                    }

                    currentMenu.Hide();
                }

                ShowOrInstantiate(menu);
            }
        }

        public void Show(Menu menu, bool remember = true)
        {
            if (currentMenu != null)
            {
                if (remember)
                {
                    _history.Push(currentMenu);
                }

                currentMenu.Hide();
            }
            
            ShowOrInstantiate(menu);
        }

        public bool Show(string menuName, bool remember = true)
        {
            if (string.IsNullOrEmpty(menuName)) return false;

            var menu = menus.ToList().Find(m => string.Equals(m.GetType().Name, menuName, 
                StringComparison.CurrentCultureIgnoreCase));

            if (menu == null) return false;

            if (currentMenu != null)
            {
                if (remember)
                {
                    _history.Push(currentMenu);
                }
                
                currentMenu.Hide();
            }

            ShowOrInstantiate(menu);

            return true;
        }

        public void ShowLast()
        {
            if (_history.Count > 0)
            {
                Show(_history.Pop(), false);
            }
        }
        
        private void ShowOrInstantiate(Menu menu)
        {
            if (menuObjects.Exists(obj => obj.GetType() == menu.GetType()))
            {
                currentMenu = menuObjects.First(menuObj => menuObj.GetType() == menu.GetType());
                currentMenu.Show();
            }
            else
            {
                var menuObj = Instantiate(menu, canvasUI.transform);
                menuObjects.Add(menuObj);

                currentMenu = menuObj;
                currentMenu.Show();
            }
        }

        public void ShowDialog(Dialog.DialogData data)
        {
            if (_cachedDialog != null)
            {
                Destroy(_cachedDialog.gameObject);
            }
            
            _cachedDialog = Instantiate(dialog, canvasUI.transform);
            _cachedDialog.ApplyData(data);
        }

        public void CloseDialog()
        {
            Destroy(_cachedDialog.gameObject);
        }
    }
}