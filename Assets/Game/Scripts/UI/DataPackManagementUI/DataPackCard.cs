using DG.Tweening;
using Game.Scripts.Core.DataPack;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.DataPackManagementUI
{
    public class DataPackCard : AbstractToggleCard
    {
        [SerializeField] private DataPackInfo packInfo;
        [Header("General")]
        [SerializeField] private Image iconImage;
        [SerializeField] private Text headerText;
        [SerializeField] private Text descriptionText;
        
        [Header("Animation")]
        [SerializeField] private float duration = 0.25f;
        [SerializeField] private Image backgroundImage;
        
        private readonly Vector2 _normalSize = Vector2.one;
        private readonly Vector2 _selectedSize = Vector2.one * 1.01f;
        private readonly Color _normalColor = new Color32(100, 100, 100, 162);
        private readonly Color _selectedColor = new Color32(128, 128, 128, 190);

        private DataPackManagementMenu _menu;

        protected override void OnUpdateSelected()
        {
            _menu ??= FindObjectOfType<DataPackManagementMenu>();
            
            _menu.UpdateDataPackInfoUI(packInfo);
        }

        protected override void OnSelected()
        {
            transform.DOScale(_selectedSize, duration);
            backgroundImage.DOColor(_selectedColor, duration);
        }

        protected override void OnDeselected()
        {
            transform.DOScale(_normalSize, duration);
            backgroundImage.DOColor(_normalColor, duration);
        }

        internal void Init(DataPackInfo dataPackInfo)
        {
            backgroundImage.color = _normalColor;

            packInfo = dataPackInfo;
            if (packInfo.Icon != null) iconImage.sprite = packInfo.Icon;
            headerText.text = packInfo.Name;
            descriptionText.text = packInfo.Description;
        }
    }
}