using Game.Scripts.Core.DataPack;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Scripts.UI.DataPackUI
{
    [RequireComponent(typeof(Animator), typeof(Toggle))]
    public class DataPackCardBehaviour : MonoBehaviour, ISelectHandler
    {
        [SerializeField] private DataPackInfo packInfo;
        [Space]
        [SerializeField] private Image iconImage;
        [SerializeField] private Text headerText;
        [SerializeField] private Text descriptionText;

        private static readonly int IsOn = Animator.StringToHash("IsOn");
        
        private DataPackMenuBehaviour _menuBehaviour;
        private ToggleGroup _contentToggleGroup;
        private Toggle _toggle;
        private Animator _animator;

        private void Start()
        {
            _menuBehaviour = FindObjectOfType<DataPackMenuBehaviour>();
            _contentToggleGroup = GetComponentInParent<ToggleGroup>();
            _toggle = GetComponent<Toggle>();
            _animator = GetComponent<Animator>();

            _toggle.group = _contentToggleGroup;
        }

        public void OnSelect(BaseEventData eventData)
        {
            _toggle.isOn = true;
        }

        public void OnUpdateSelected()
        {
            _animator.SetBool(IsOn, _toggle.isOn);
            
            if (!_toggle.isOn) return;
            _menuBehaviour.UpdateDataPackInfoUI(packInfo);
        }

        internal void Init(DataPackInfo dataPackInfo)
        {
            packInfo = dataPackInfo;
            if (packInfo.Icon != null) iconImage.sprite = packInfo.Icon;
            headerText.text = packInfo.Name;
            descriptionText.text = packInfo.Description;
        }
    }
}