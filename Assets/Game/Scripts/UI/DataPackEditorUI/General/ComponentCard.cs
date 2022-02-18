using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.DataPackEditorUI.General
{
    public class ComponentCard : AbstractToggleCard
    {
        [Header("Components")]
        [SerializeField] private Image colorImage;
        [SerializeField] private Text idText;
        [SerializeField] private Outline outlineIdText;
        [SerializeField] private Text typeText;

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
                case CharacterComponent componentT:
                    idText.text = componentT.Id;
                    typeText.text = "character";
                    colorImage.color = Color.cyan;
                    break;
                case CompanionComponent componentT:
                    idText.text = componentT.Id;
                    typeText.text = "companion";
                    colorImage.color = Color.green;
                    break;
                case EnemyComponent componentT:
                    idText.text = componentT.Id;
                    typeText.text = "enemy";
                    colorImage.color = Color.red;
                    break;
                case ItemComponent componentT:
                    idText.text = componentT.Id;
                    typeText.text = "item";
                    colorImage.color = Color.magenta;
                    break;
                case WeaponPartComponent componentT:
                    idText.text = componentT.Id;
                    typeText.text = "weapon part";
                    colorImage.color = new Color(1, 0.5f, 0, 1);
                    break;
                default:
                    Debug.LogError($"Component card has incorrect type ({component.GetType().Name})");
                    break;
            }

            outlineIdText.effectColor = colorImage.color;
        }
    }
}