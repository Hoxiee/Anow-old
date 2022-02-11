using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.DataPackEditorUI.General
{
    public class ComponentCard : AbstractToggleCard
    {
        [SerializeField] private Image colorImage;
        [SerializeField] private Text typeText;

        protected override void OnUpdateSelected()
        {
            
        }

        protected override void OnSelected()
        {
            
        }

        protected override void OnDeselected()
        {
            
        }

        internal void Init<T>(T component)
        {
            switch (component)
            {
                case CharacterComponent characterComponent:
                {
                    typeText.text = "character";
                    colorImage.color = Color.cyan;
                    break;
                }
                default:
                {
                    Debug.LogError($"Component card has incorrect type ({component.GetType().Name})");
                    break;
                }
            }
        }
    }
}