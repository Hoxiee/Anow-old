using DG.Tweening;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.DataPackEditor
{
    public class ControlBarTabToggle : AbstractToggle
    {
        [Header("Toolbar")]
        [SerializeField] private ControlBarBehaviour controlBar;
        [SerializeField] private ControlBarBehaviour.Section section;
        
        [Header("Animation")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Text nameText;
        
        protected override void OnSelected()
        {
            backgroundImage.DOColor(new Color32(0xFE, 0xE0, 0xBC, 255), .25f);
            nameText.DOColor(new Color32(0x20, 0x20, 0x22, 255), .25f);
            
            controlBar.SwitchSection(section);
        }

        protected override void OnDeselected()
        {
            backgroundImage.DOColor(new Color32(0x20, 0x20, 0x22, 192), .25f);
            nameText.DOColor(new Color32(0xFE, 0xE0, 0xBC, 255), .25f);
        }
    }
}