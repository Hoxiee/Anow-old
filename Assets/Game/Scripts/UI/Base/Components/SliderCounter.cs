using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Base.Components
{
    [RequireComponent(typeof(Text))]
    public class SliderCounter : MonoBehaviour
    {
        [SerializeField] private SliderCounterType type;
        [SerializeField] private Slider slider;

        private Text _text;

        private void Awake()
        {
            _text = GetComponent<Text>();

            if (slider == null)
            {
                throw new UnityException("Slider not declared");
            }

            OnValueChanged(slider.value);
            
            slider.onValueChanged.AddListener(OnValueChanged);
        }

        private void OnValueChanged(float value)
        {
            _text.text = type == SliderCounterType.Decimal 
                ? $"{value}"
                : $"{value / slider.maxValue:P0}";
        }

        private enum SliderCounterType
        {
            Decimal,
            Percent
        }
    }
}