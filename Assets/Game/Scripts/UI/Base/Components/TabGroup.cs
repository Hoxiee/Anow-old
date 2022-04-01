using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Game.Scripts.UI.Base.Components
{
    [AddComponentMenu("Anow/UI/Tab/Tab Group", 38)]
    public class TabGroup : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private bool resetOnDisable;
        [SerializeField] private TabSelection tabSelection;
        [SerializeField] private bool wrapping;
        [SerializeField] private bool allowOFF;
        
        [Header("Info")]
        [SerializeField] private TabButton selectedTab;
        [SerializeField] private List<TabButton> tabButtons = new List<TabButton>();

        public TabButton SelectedTab => selectedTab;

        private void Start()
        {
            if (tabButtons.Count <= 0) return;

            switch (tabSelection)
            {
                case TabSelection.First:
                {
                    foreach (var tab in tabButtons)
                    {
                        SelectFirstInteractableTab(tab);
                    }

                    break;
                }
                case TabSelection.Last:
                {
                    for (var tabIndex = tabButtons.Count - 1; tabIndex >= 0; tabIndex--)
                    {
                        SelectFirstInteractableTab(tabButtons[tabIndex]);
                    }

                    break;
                }
                case TabSelection.None:
                {
                    foreach (var tab in tabButtons)
                    {
                        tab.Deselect();
                    }

                    break;
                }
            }
        }

        private void OnDisable()
        {
            var firstTab = tabButtons.Find(tab => tab.Interactable);
            
            if (resetOnDisable == false || selectedTab == firstTab) return;

            if (firstTab)
            {
                OnTabSelected(firstTab);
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

            if (tabSelection != TabSelection.None && selectedTab == null)
            {
                OnTabSelected(button);
                return;
            }
            
            button.Deselect();
            button.DOComplete();
        }

        public void SelectNextTab()
        {
            var currentTabIndex = tabButtons.FindIndex(tab => tab == selectedTab);

            var nextTabIndex = currentTabIndex < tabButtons.Count - 1 
                ? currentTabIndex + 1 : wrapping ? 0 : currentTabIndex;

            if (currentTabIndex != nextTabIndex)
            {
                for (var i = 0; i < tabButtons.Count - 1; i++)
                {
                    if (tabButtons[nextTabIndex].Interactable) break;

                    nextTabIndex = nextTabIndex < tabButtons.Count - 1 
                        ? nextTabIndex + 1 : wrapping ? 0 : currentTabIndex;

                    if (nextTabIndex == currentTabIndex) return;
                }

                selectedTab.Deselect();
                selectedTab = tabButtons[nextTabIndex];
                selectedTab.Select();
            }
        }

        public void SelectPreviousTab()
        {
            var currentTabIndex = tabButtons.FindIndex(tab => tab == selectedTab);

            var nextTabIndex = currentTabIndex > 0
                ? currentTabIndex - 1 : wrapping ? tabButtons.Count - 1 : currentTabIndex;

            if (currentTabIndex != nextTabIndex)
            {
                for (var i = 0; i < tabButtons.Count - 1; i++)
                {
                    if (tabButtons[nextTabIndex].Interactable) break;

                    nextTabIndex = nextTabIndex > 0
                        ? nextTabIndex - 1 : wrapping ? tabButtons.Count - 1 : currentTabIndex;

                    if (nextTabIndex == currentTabIndex) return;
                }

                selectedTab.Deselect();
                selectedTab = tabButtons[nextTabIndex];
                selectedTab.Select();
            }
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
        
        private void SelectFirstInteractableTab(TabButton tab)
        {
            if (selectedTab == null && tab.Interactable)
            {
                OnTabSelected(tab);
            }
            else
            {
                tab.Deselect();
            }
        }

        public enum TabSelection
        {
            None,
            First,
            Last,
        }
    }
}