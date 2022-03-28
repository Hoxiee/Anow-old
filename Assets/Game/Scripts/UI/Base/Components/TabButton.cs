using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Game.Scripts.UI.Base.Components
{
    [AddComponentMenu("Anow/UI/Tab/Tab Button", 38)]
    public class TabButton : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
    {
        [Header("General")]
        [SerializeField] private bool interactable = true;
        [SerializeField] private TabGroup tabGroup;
        [Space]
        [SerializeField] private Events events;

        public bool Interactable => interactable;

        private void Start()
        {
            if (tabGroup == null)
            {
                tabGroup = GetComponentInParent<TabGroup>();
            }
            
            tabGroup.Subscribe(this);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (interactable == false || tabGroup.SelectedTab == this) return;
            
            events.OnHighlight?.Invoke();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (interactable == false) return;
            
            tabGroup.OnTabSelected(this);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (interactable == false || tabGroup.SelectedTab == this) return;
            
            events.OnHighlightCanceled?.Invoke();
        }

        public void Select()
        {
            events.OnTabSelected?.Invoke();
        }

        public void Deselect()
        {
            events.OnTabDeselected?.Invoke();
        }

        [System.Serializable]
        private struct Events
        {
            [Header("Selection events")]
            public UnityEvent OnTabSelected;
            public UnityEvent OnTabDeselected;
            
            [Header("Highlight events")]
            public UnityEvent OnHighlight;
            public UnityEvent OnHighlightCanceled;
        }
    }
}