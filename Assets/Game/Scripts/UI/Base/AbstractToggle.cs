using System;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Base
{
    [Obsolete("Very obsolete")]
    [RequireComponent(typeof(Toggle))]
    public abstract class AbstractToggle : MonoBehaviour
    {
        [SerializeField] private ToggleGroup toggleGroup;

        protected Toggle Toggle { get; private set; }

        private void Awake()
        {
            Toggle = GetComponent<Toggle>();

            if (toggleGroup != null)
            {
                Toggle.group = toggleGroup;
            }
            else if (Toggle.group == null)
            {
                toggleGroup = GetComponentInParent<ToggleGroup>();
                Toggle.group = toggleGroup;
            }

            if (Toggle.isOn)
            {
                UpdateValue(Toggle.isOn);
            }

            Toggle.onValueChanged.AddListener(UpdateValue);

            OnAwake();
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
        
        protected virtual void OnAwake() {}
    }
}