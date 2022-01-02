using UnityEngine;
using UnityEngine.Events;

namespace Game.Scripts.UI.StartGameUI
{
    public class StartGameBehaviour : MonoBehaviour
    {
        [SerializeField] private bool blockInput;
        [SerializeField] private bool destroy;
        [Space]
        public UnityEvent OnGameStart;

        private static readonly int Started = Animator.StringToHash("Started");

        private void Update()
        {
            if (destroy) Destroy();
            
            if (blockInput || !Input.anyKey) return;
            
            StartGame();
        }

        public void StartGame()
        {
            GetComponent<Animator>().SetTrigger(Started);
            OnGameStart?.Invoke();
        }

        private void Destroy()
        {
            Destroy(gameObject);
        }
    }
}