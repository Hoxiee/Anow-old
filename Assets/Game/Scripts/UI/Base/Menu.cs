using UnityEngine;

namespace Game.Scripts.UI.Base
{
    public abstract class Menu : MonoBehaviour
    {
        private void Awake() => Init();

        protected abstract void Init();

        public virtual void Show() => gameObject.SetActive(true);

        public virtual void Hide() => gameObject.SetActive(false);
    }
}