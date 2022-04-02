using Game.Scripts.Core.MenuManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Base.Components
{
    [RequireComponent(typeof(Button))]
    public class MenuButtonBack : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<Button>().onClick.AddListener(Back);
        }

        private void Back()
        {
            FindObjectOfType<MenuManager>()?.ShowLast();
        }
    }
}