using DG.Tweening;
using Game.Scripts.Core.Mods;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.ModManagerUI
{
    public class ModCardObsolete : AbstractToggle
    {
        [SerializeField] private ModInfo modInfo;
        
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

        private ModManagerMenuObsolete _menuObsolete;

        protected override void OnEnabled()
        {
            _menuObsolete ??= FindObjectOfType<ModManagerMenuObsolete>();
            _menuObsolete.UpdateDataPackInfoUI(modInfo);
            
            transform.DOScale(_selectedSize, duration);
            backgroundImage.DOColor(_selectedColor, duration);
        }

        protected override void OnDisabled()
        {
            transform.DOScale(_normalSize, duration);
            backgroundImage.DOColor(_normalColor, duration);
        }

        internal void Init(ModInfo info)
        {
            backgroundImage.color = _normalColor;

            modInfo = info;
            if (modInfo.Icon != null) iconImage.sprite = modInfo.Icon;
            headerText.text = modInfo.Name;
            descriptionText.text = modInfo.Description;
        }
    }
}