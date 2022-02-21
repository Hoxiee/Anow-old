using UnityEngine;
using UnityEngine.EventSystems;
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
            
            _toggle.onValueChanged.AddListener(UpdateValue);
        }

        private void Start()
        {
            if (_toggle.isOn)
            {
                UpdateValue(_toggle.isOn);
            }
        }

        public void UpdateValue(bool isOn)
        {
            if (isOn)
            {
                OnEnabled();
            }
            else
            {
                OnDisabled();
            }
        }
        
        protected abstract void OnEnabled();
        protected abstract void OnDisabled();
    }
}