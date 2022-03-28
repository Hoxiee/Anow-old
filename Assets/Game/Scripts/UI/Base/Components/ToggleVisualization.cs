using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Base.Components
{
    [AddComponentMenu("Anow/UI/Toggle/Toggle Visualization", 38)]
    [RequireComponent(typeof(Toggle))]
    public class ToggleVisualization : MonoBehaviour
    {
        [SerializeField] private bool isOn;
        
        [Header("Display Objects")]
        [SerializeField] private GameObject onDisplay;
        [SerializeField] private GameObject offDisplay;

        public bool IsOn
        {
            get => isOn;
            set
            {
                if (isOn == value) return;
                
                isOn = value;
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
            onDisplay.SetActive(isOn);
            offDisplay.SetActive(!isOn);
        }
    }
}