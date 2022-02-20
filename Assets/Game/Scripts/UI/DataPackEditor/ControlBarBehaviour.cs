using UnityEngine;

namespace Game.Scripts.UI.DataPackEditor
{
    public class ControlBarBehaviour : MonoBehaviour
    {
        [SerializeField] private RectTransform sectionGeneral;
        [SerializeField] private RectTransform sectionComponents;

        public void SwitchSection(Section section)
        {
            sectionGeneral.gameObject.SetActive(section == Section.General);
            sectionComponents.gameObject.SetActive(section == Section.Components);
        }

        public void Button_Save()
        {
            
        }

        public void Button_Exit()
        {
            // Switch to datapack manager
        }

        public enum Section
        {
            General,
            Components
        }
    }
}