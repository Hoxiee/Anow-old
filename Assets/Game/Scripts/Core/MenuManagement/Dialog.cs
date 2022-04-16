using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.Core.MenuManagement
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public class Dialog : MonoBehaviour
    {
        [Header("UI Components")]
        [SerializeField] private Text headerText;
        [SerializeField] private Text messageText;
        [Space]
        [SerializeField] private Button buttonTemplate;
        [SerializeField] private RectTransform buttonLayout;

        public void ApplyData(DialogData data)
        {
            var rectTransform = GetComponent<RectTransform>();
            
            if (data.WindowSize != Vector2.zero)
            {
                rectTransform.sizeDelta = data.WindowSize;
            }
            
            headerText.text = data.Header;
            messageText.text = data.Message;

            foreach (var button in data.Buttons)
            {
                var buttonObj = Instantiate(buttonTemplate, buttonLayout);

                buttonObj.gameObject.SetActive(true);
                buttonObj.GetComponentInChildren<Text>().text = button.Text;
                buttonObj.targetGraphic.color = button.Color;
                buttonObj.onClick.AddListener(() => button.Callback());
            }
        }
        
        public struct DialogData
        {
            public Vector2 WindowSize;
            
            public string Header;
            public string Message;

            public List<DialogButton> Buttons;

            public struct DialogButton
            {
                public string Text;
                public Color Color;
                public Action Callback;
            }
        }
    }
}