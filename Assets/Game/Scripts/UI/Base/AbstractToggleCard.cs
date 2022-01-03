using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Scripts.UI.Base
{
    [RequireComponent(typeof(Animator), typeof(Toggle))]
    public abstract class AbstractToggleCard : MonoBehaviour, ISelectHandler
    {
        private static readonly int IsOn = Animator.StringToHash("IsOn");

        private ToggleGroup _contentToggleGroup;
        private Toggle _toggle;
        private Animator _animator;

        private void Start()
        {
            OnStart();
        }

        public void OnSelect(BaseEventData eventData)
        {
            _toggle.isOn = true;
        }

        protected virtual void OnStart()
        {
            _contentToggleGroup = GetComponentInParent<ToggleGroup>();
            _toggle = GetComponent<Toggle>();
            _animator = GetComponent<Animator>();

            _toggle.group = _contentToggleGroup;
        }

        public virtual void OnUpdateSelected()
        {
            _animator.SetBool(IsOn, _toggle.isOn);
            
            if (!_toggle.isOn) return;
        }
    }
}