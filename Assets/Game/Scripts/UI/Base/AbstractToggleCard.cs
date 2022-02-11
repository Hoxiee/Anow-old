using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Base
{
    [RequireComponent(typeof(Toggle))]
    public abstract class AbstractToggleCard : MonoBehaviour
    {
        private ToggleGroup _contentToggleGroup;
        private Toggle _toggle;
        
        private void Awake()
        {
            _contentToggleGroup = GetComponentInParent<ToggleGroup>();
            _toggle = GetComponent<Toggle>();

            _toggle.group = _contentToggleGroup;
        }

        public void UpdateSelected()
        {
            if (_toggle.isOn)
            {
                OnSelected();
                OnUpdateSelected();
            }
            else
            {
                OnDeselected();
            }
        }

        protected abstract void OnUpdateSelected();
        protected abstract void OnSelected();
        protected abstract void OnDeselected();
    }
}