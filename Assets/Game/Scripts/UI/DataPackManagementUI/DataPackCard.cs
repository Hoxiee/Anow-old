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
        [Space]
        [SerializeField] private Image iconImage;
        [SerializeField] private Text headerText;
        [SerializeField] private Text descriptionText;
        [Header("Animation")]
        [SerializeField] private float duration = 0.25f;
        [SerializeField] private Vector2 normalSize = Vector2.one;
        [SerializeField] private Vector2 selectedSize = Vector2.one;
        [SerializeField] private Color normalColor;
        [SerializeField] private Color selectedColor;
        [Space]
        [SerializeField] private Image backgroundImage;

        private DataPackManagementMenu _menu;

        protected override void OnUpdateSelected()
        {
            _menu ??= FindObjectOfType<DataPackManagementMenu>();
            
            _menu.UpdateDataPackInfoUI(packInfo);
        }

        protected override void OnSelected()
        {
            transform.DOScale(selectedSize, duration);
            backgroundImage.DOColor(selectedColor, duration);
        }

        protected override void OnDeselected()
        {
            transform.DOScale(normalSize, duration);
            backgroundImage.DOColor(normalColor, duration);
        }

        internal void Init(DataPackInfo dataPackInfo)
        {
            backgroundImage.color = normalColor;

            packInfo = dataPackInfo;
            if (packInfo.Icon != null) iconImage.sprite = packInfo.Icon;
            headerText.text = packInfo.Name;
            descriptionText.text = packInfo.Description;
        }
    }
}