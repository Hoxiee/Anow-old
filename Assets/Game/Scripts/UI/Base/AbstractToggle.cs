using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Base
{
    [RequireComponent(typeof(Toggle))]
    public abstract class AbstractToggle : MonoBehaviour
    {
        [SerializeField] private ToggleGroup toggleGroup;
        
        private Toggle _toggle;

        private void Awake()
        {
            _toggle = GetComponent<Toggle>();

            if (toggleGroup != null)
            {
                _toggle.group = toggleGroup;
            }
            else if (_toggle.group == null)
            {
                toggleGroup = GetComponentInParent<ToggleGroup>();
                _toggle.group = toggleGroup;
            }
        }

        private void Start()
        {
            if (_toggle.isOn)
            {
                UpdateSelection(_toggle.isOn);
            }
        }

        public void UpdateSelection(bool isOn)
        {
            if (isOn)
            {
                OnSelected();
            }
            else
            {
                OnDeselected();
            }
        }
        
        protected abstract void OnSelected();
        protected abstract void OnDeselected();
    }
}