using UnityEngine;
using UnityEngine.Events;

namespace Game.Scripts.Core
{
    public class GameInitialization : MonoBehaviour
    {
        [SerializeField] private UnityEvent OnStartUpGame;
        [SerializeField] private UnityEvent OnGameQuit;

        private void Awake()
        {
            OnStartUpGame?.Invoke();
        }
        
        private void OnApplicationQuit()
        {
            OnGameQuit?.Invoke();
        }
    }
}