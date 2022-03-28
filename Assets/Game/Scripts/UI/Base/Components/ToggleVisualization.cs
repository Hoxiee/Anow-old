using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Base.Components
{
    [AddComponentMenu("Anow/UI/Toggle/Toggle Visualization", 38)]
    [RequireComponent(typeof(Toggle))]
    public class ToggleVisualization : MonoBehaviour
    {
        [Header("Display Objects")]
        [SerializeField] private GameObject onDisplay;
        [SerializeField] private GameObject offDisplay;

        private bool _isOn;
        
        public bool IsOn
        {
            get => _isOn;
            set
            {
                if (_isOn == value) return;
                
                _isOn = value;
                UpdateDisplay();
            }
        }

        private void Start()
        {
            GetComponent<Toggle>().onValueChanged.AddListener(value => IsOn = value);
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            onDisplay.SetActive(_isOn);
            offDisplay.SetActive(!_isOn);
        }
    }
}