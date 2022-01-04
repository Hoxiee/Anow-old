using System.Collections;
using UnityEngine;

namespace Game.Scripts.UI.Base
{
    public abstract class AbstractMenu : MonoBehaviour
    {
        private Animator _animator;
        private static readonly int IsOpen = Animator.StringToHash("IsOpen");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            
            OnAwake();
        }

        private void Start()
        {
            gameObject.SetActive(false);
            
            OnStart();
        }

        public void OpenMenu()
        {
            if (gameObject.activeSelf) return;
            
            gameObject.SetActive(true);
            StartCoroutine(OpenMenuWithAnimation());
        }

        public void CloseMenu()
        {
            if (!gameObject.activeSelf) return;
            
            StartCoroutine(CloseMenuWithAnimation());
        }

        private IEnumerator OpenMenuWithAnimation()
        {
            OnBeforeMenuOpened();
            
            _animator.SetBool(IsOpen, true);
            
            yield return new WaitForSeconds(_animator.GetCurrentAnimatorStateInfo(0).normalizedTime);

            OnAfterMenuOpened();
        }

        private IEnumerator CloseMenuWithAnimation()
        {
            OnBeforeMenuClosed();
            
            _animator.SetBool(IsOpen, false);
            
            yield return new WaitForSeconds(_animator.GetCurrentAnimatorStateInfo(0).length);

            OnAfterMenuClosed();
            
            gameObject.SetActive(false);
        }
        
        protected virtual void OnAwake() {}
        protected virtual void OnStart() {}
        protected virtual void OnBeforeMenuOpened() {}
        protected virtual void OnAfterMenuOpened() {}
        protected virtual void OnBeforeMenuClosed() {}
        protected virtual void OnAfterMenuClosed() {}
    }
}