using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Scripts.UI.MainMenu
{
    public class MainMenuBehaviour : Menu
    {
        [Header("Events")]
        public UnityEvent OnGameStart;

        protected override void Init()
        {
            
        }
        
        public void ButtonStart()
        {
            OnGameStart?.Invoke(); // Temp
            Hide();
        }

        public void ButtonSettings()
        {
            Debug.Log("Settings");
        }

        public void ButtonExit()
        {
            Debug.Log("Quit");
            Application.Quit();
        }
    }
}