using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.CharactersUI
{
    // TODO: Add scroll snap functional to character selector
    [RequireComponent(typeof(ScrollRect))]
    public class CharacterSelectorScrollSnapBehaviour : MonoBehaviour
    {
        [SerializeField] private RectTransform content;
        [Header("Panel size")]
        [SerializeField] private Vector2 panelSize;
        [SerializeField] private Vector2 selectedPanelSize;
        [Space]
        [SerializeField] private Vector2 spacing;

        private ScrollRect _scrollRect;
        private List<RectTransform> _panelList;

        private void Start()
        {
            _scrollRect = GetComponent<ScrollRect>();
        }

        private void UpdateListPanel()
        {
            _panelList = content.GetComponentsInChildren<RectTransform>().ToList();
        }

        private void DetermineNearestPanel()
        {
            
        }
        
        private void GoToPanel(int panelNumber)
        {
            
        }
    }
}