using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using UnityEngine;

namespace Game.Scripts.UI.Base.Components
{
    public class ControlBarWithTabs : MonoBehaviour
    {
        [SerializeField] private bool resetOnDisabled;
        [Space]
        [SerializeField] private List<Section> sections;

        public Section CurrentSection { get; private set; }

        private void Awake()
        {
            foreach (var section in sections)
            {
                section.Tab.Enabled += SwitchSection;
            }
        }

        private void OnDestroy()
        {
            foreach (var section in sections)
            {
                section.Tab.Enabled -= SwitchSection;
            }
        }

        private void OnDisable()
        {
            if (resetOnDisabled)
            {
                SwitchToFirst();
            }
        }

        public void SwitchToFirst()
        {
            CurrentSection.Tab.Disable();
            sections.First().Tab.Enable();
            sections.First().Tab.DOKill(true);
        }

        public void SwitchSection(string sectionName)
        {
            foreach (var section in sections)
            {
                if (section.Name == sectionName)
                {
                    section.Enable();
                    CurrentSection = section;
                    continue;
                }
                
                section.Disable();
            }
        }

        [Serializable]
        public struct Section
        {
            public string Name;
            public ControlBarTab Tab;
            public RectTransform Content;

            public void Enable()
            {
                Content.gameObject.SetActive(true);
            }
            
            public void Disable()
            {
                Content.gameObject.SetActive(false);
            }
        }
    }
}