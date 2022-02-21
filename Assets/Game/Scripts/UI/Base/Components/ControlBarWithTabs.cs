using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.UI.Base.Components
{
    public class ControlBarWithTabs : MonoBehaviour
    {
        [SerializeField] private List<Section> sections;

        public void SwitchSection(string sectionName)
        {
            foreach (var section in sections)
            {
                if (section.Name == sectionName)
                {
                    section.Enable();
                    continue;
                }
                
                section.Disable();
            }
        }

        [System.Serializable]
        private struct Section
        {
            public string Name;
            public RectTransform Target;

            public void Enable()
            {
                Target.gameObject.SetActive(true);
            }
            
            public void Disable()
            {
                Target.gameObject.SetActive(false);
            }
        }
    }
}