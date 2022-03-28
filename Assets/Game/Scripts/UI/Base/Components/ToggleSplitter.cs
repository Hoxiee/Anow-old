using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.Base.Components
{
    [AddComponentMenu("Anow/UI/Toggle/Toggle Splitter", 38)]
    [RequireComponent(typeof(Toggle))]
    public class ToggleSplitter : MonoBehaviour
    {
        [SerializeField] private Toggle.ToggleEvent toggleOn = new Toggle.ToggleEvent();
        [SerializeField] private Toggle.ToggleEvent toggleOff = new Toggle.ToggleEvent();

        private void Start()
        {
            GetComponent<Toggle>().onValueChanged.AddListener(OnValueChanged);
        }

        private void OnValueChanged(bool isOn)
        {
            if (isOn)
            {
                toggleOn?.Invoke(true);
            }
            else
            {
                toggleOff?.Invoke(false);
            }
        }
    }
}