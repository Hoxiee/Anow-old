using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Game.Scripts.UI.Base.Components
{
    [AddComponentMenu("Anow/UI/Tab Button", 38)]
    public class TabButton : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
    {
        [Header("General")]
        [SerializeField] private TabGroup tabGroup;

        [Header("Events")]
        [SerializeField] private UnityEvent OnTabSelected;
        [SerializeField] private UnityEvent OnTabDeselected;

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
            tabGroup.OnTabEnter(this);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            tabGroup.OnTabSelected(this);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            tabGroup.OnTabExit(this);
        }

        public void Select()
        {
            OnTabSelected?.Invoke();
        }

        public void Deselect()
        {
            OnTabDeselected?.Invoke();
        }
    }
}