using System.Collections.Generic;
using UnityEngine;

namespace Game.Scripts.UI.Base.Components
{
    [AddComponentMenu("Anow/UI/Tab Group", 38)]
    public class TabGroup : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private bool resetOnDisable;
        [SerializeField] private bool selectFirstTab;
        [SerializeField] private bool allowOFF;
        
        [Header("Info")]
        [SerializeField] private TabButton selectedTab;
        [SerializeField] private List<TabButton> tabButtons = new List<TabButton>();

        private void Start()
        {
            if (tabButtons.Count <= 0) return;

            for (var i = 0; i < tabButtons.Count; i++)
            {
                if (selectFirstTab && selectedTab == null)
                {
                    OnTabSelected(tabButtons[i]);
                }
                else if (tabButtons[i] != selectedTab)
                {
                    tabButtons[i].Deselect();
                }
            }
        }

        private void OnDisable()
        {
            if (!resetOnDisable || selectedTab == tabButtons[0]) return;
            
            selectedTab.Deselect();
            OnTabSelected(tabButtons[0]);
        }

        private void OnDestroy()
        {
            foreach (var tab in tabButtons)
            {
                Destroy(tab);
            }
        }

        public void Subscribe(TabButton button)
        {
            if (tabButtons.Contains(button) == false)
            {
                tabButtons.Add(button);
            }
            else
            {
                return;
            }

            if (selectFirstTab && selectedTab == null)
            {
                OnTabSelected(button);
                return;
            }
            
            button.Deselect();
        }

        public void OnTabEnter(TabButton button)
        {
            if (selectedTab == button) return;
        }

        public void OnTabSelected(TabButton button)
        {
            if (selectedTab == button)
            {
                if (allowOFF)
                {
                    selectedTab.Deselect();
                    selectedTab = null;
                    return;
                }
                return;
            }

            if (selectedTab != null)
            {
                selectedTab.Deselect();
            }
            
            selectedTab = button;
            selectedTab.Select();
        }

        public void OnTabExit(TabButton button)
        {
            
        }
    }
}