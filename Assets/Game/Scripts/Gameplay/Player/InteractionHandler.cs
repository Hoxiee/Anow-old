using System.Collections.Generic;
using Game.Scripts.Gameplay.Entity;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Gameplay.Player
{
    [RequireComponent(typeof(CircleCollider2D))]
    public class InteractionHandler : MonoBehaviour
    {
        [SerializeField] private GameObject tooltipPrefab;
        [Space]
        [SerializeField] private List<GameObject> nearestObjects;
        [SerializeField] private GameObject nearestObject;

        internal GameObject NearestObject => nearestObject;

        private float _nearestObjectColliderHeight;
        private GameObject _tooltip;
        private RectTransform _rect;
        private Text _text;
        private UnityEngine.Camera _camera;
        private Canvas _canvas;
        private RectTransform _canvasRectTransform;

        private void Start()
        {
            _canvas = GameObject.FindGameObjectWithTag("MainCanvas").GetComponent<Canvas>();
            _canvasRectTransform = _canvas.GetComponent<RectTransform>();
            _camera = UnityEngine.Camera.main;
            
            _tooltip = Instantiate(tooltipPrefab, Vector3.zero, Quaternion.identity, _canvas.transform);
            _tooltip.transform.SetAsFirstSibling();

            _rect = _tooltip.GetComponent<RectTransform>();
            _text = _tooltip.GetComponentInChildren<Text>();
        }

        private void OnDestroy()
        {
            Destroy(_tooltip);
        }

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (!col.TryGetComponent(typeof(IInteractable), out _)) return;
            
            if (nearestObjects.Contains(col.gameObject)) return;
                
            nearestObjects.Add(col.gameObject);
        }

        private void OnTriggerExit2D(Collider2D col)
        {
            if (!col.TryGetComponent(typeof(IInteractable), out _)) return;
            
            nearestObjects.Remove(col.gameObject);
        }

        private void Update()
        {
            var lastNearestObject = nearestObject;
            
            GetNearestObject();

            if (nearestObject is null)
            {
                _tooltip.gameObject.SetActive(false);
                
                _text.text = string.Empty;
            }
            else
            {
                _tooltip.gameObject.SetActive(true);

                TooltipVisualization(nearestObject != lastNearestObject);
            }
        }

        internal void InteractWithNearestObject()
        {
            nearestObject.GetComponent<IInteractable>().Interact();
        }

        private void GetNearestObject()
        {
            GameObject nearest = null;
            var minDistance = float.MaxValue;
            foreach (var obj in nearestObjects)
            {
                var distance = Vector3.Distance(obj.transform.position, transform.position);

                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearest = obj;
                }
            }

            nearestObject = nearest;
        }

        private void TooltipVisualization(bool objectChanged)
        {
            if (objectChanged)
            {
                _text.text = nearestObject.GetComponent<IInteractable>().VisibleName();
                _nearestObjectColliderHeight = nearestObject.GetComponent<Collider2D>().bounds.size.y;
            }

            var screenPoint = _camera.WorldToScreenPoint(new Vector2(
                nearestObject.transform.position.x,
                nearestObject.transform.position.y + _nearestObjectColliderHeight / 1.8f));

            _rect.anchoredPosition = new Vector2(
                screenPoint.x * (_canvasRectTransform.sizeDelta.x / Screen.width),
                screenPoint.y * (_canvasRectTransform.sizeDelta.y / Screen.height));
        }
}