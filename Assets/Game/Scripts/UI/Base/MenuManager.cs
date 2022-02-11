using UnityEngine;

namespace Game.Scripts.UI.Base
{
    public class MenuManager : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private Menu _currentMenu;
        [Space]
        [SerializeField] private Canvas _canvasUI;
        [SerializeField] private Menu[] _menus;

        internal Menu CurrentMenu => _currentMenu;

        internal void Show<T>(T menu) where T: Menu
        {
            var menuObject = Instantiate(menu, _canvasUI.transform);
            
        }
    }
}