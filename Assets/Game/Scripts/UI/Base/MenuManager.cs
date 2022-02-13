using System.Collections.Generic;
using System.Linq;
using Game.Scripts.UI.MainMenu;
using UnityEngine;

namespace Game.Scripts.UI.Base
{
    public class MenuManager : MonoBehaviour
    {
        [SerializeField] private Menu _currentMenu;
        [Header("General")]
        [SerializeField] private Canvas _canvasUI;
        [SerializeField] private Menu[] _menus;
        [SerializeField] private List<Menu> _menuObjects = new List<Menu>();
        
        private readonly Stack<Menu> _history = new Stack<Menu>();

        public Menu CurrentMenu => _currentMenu;
        public IEnumerable<Menu> Menus => _menus;

        private void Start()
        {
            Show<MainMenuBehaviour>();
        }

        public void Show<T>(bool remember = true) where T: Menu
        {
            foreach (var menu in _menus)
            {
                if (menu is T)
                {
                    if (_currentMenu != null)
                    {
                        if (remember)
                        {
                            _history.Push(menu);
                        }

                        _currentMenu.Hide();
                    }

                    ShowOrInstantiate(menu);
                }
            }
        }

        public void Show(Menu menu)
        {
            if (_currentMenu != null)
            {
                _history.Push(menu);

                _currentMenu.Hide();
            }
            
            ShowOrInstantiate(menu);
        }

        public void ShowLast()
        {
            if (_history.Count > 0)
            {
                Show(_history.Pop());
            }
        }
        
        private void ShowOrInstantiate(Menu menu)
        {
            if (_menuObjects.Exists(obj => obj.GetType() == menu.GetType()))
            {
                _currentMenu = _menuObjects.First(menuObj => menuObj.GetType() == menu.GetType());
                _currentMenu.Show();
            }
            else
            {
                var menuObj = Instantiate(menu, _canvasUI.transform);
                _menuObjects.Add(menuObj);

                _currentMenu = menuObj;
                _currentMenu.Show();
            }
        }
    }
}