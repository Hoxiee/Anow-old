using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.DataPack;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Scripts.UI.DataPackUI
{
    [RequireComponent(typeof(Animator))]
    public class DataPackMenuBehaviour : MonoBehaviour
    {
        [SerializeField] private DataPackStorageSO packStorageSO;
        
        
        [Header("DataPack list")]
        [SerializeField] private GameObject contentGroup;
        [SerializeField] private GameObject cardPrefab;

        [Header("DataPack info")]
        [SerializeField] private Text headerText;
        [SerializeField] private Text infoText;

        private Animator _animator;
        private EventSystem _eventSystem;
        private static readonly int IsOpen = Animator.StringToHash("IsOpen");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _eventSystem = FindObjectOfType<EventSystem>();
        }

        public void OpenMenu()
        {
            if (gameObject.activeSelf) return;
            
            gameObject.SetActive(true);
            StartCoroutine(OpenMenuWithAnimation());
        }

        public void CloseMenu()
        {
            if (!gameObject.activeSelf) return;
            
            StartCoroutine(CloseMenuWithAnimation());
        }

        private IEnumerator OpenMenuWithAnimation()
        {
            InstantiateDataPackCardsUI();
            _animator.SetBool(IsOpen, true);
            
            yield return new WaitForSeconds(_animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
            
            _eventSystem.SetSelectedGameObject(
                contentGroup.GetComponentInChildren<DataPackCardBehaviour>().gameObject);
        }

        private IEnumerator CloseMenuWithAnimation()
        {
            _animator.SetBool(IsOpen, false);
            
            yield return new WaitForSeconds(_animator.GetCurrentAnimatorStateInfo(0).length);

            DestroyDataPackCardsUI();
            gameObject.SetActive(false);
        }

        private void InstantiateDataPackCardsUI()
        {
            if (packStorageSO.DataPacks.Count == 0) return;

            foreach (var pack in packStorageSO.DataPacks.OrderBy(pack => pack.Name).ToList())
                Instantiate(cardPrefab, contentGroup.transform)
                    .GetComponent<DataPackCardBehaviour>()
                    .Init(pack);
        }

        private void DestroyDataPackCardsUI()
        {
            foreach (var card in contentGroup.GetComponentsInChildren<DataPackCardBehaviour>())
                Destroy(card.gameObject);
        }

        internal void UpdateDataPackInfoUI(DataPackInfo packInfo)
        {
            #region Header
            var header = string.Empty;
            
            header += packInfo.Name;
            #endregion
            
            #region Info
            var info = string.Empty;
            
            var author = string.IsNullOrEmpty(packInfo.Author)
                ? "<color=olive>Unknown</color>"
                : $"<color=orange>{packInfo.Author}</color>";
            var authorLink = string.IsNullOrEmpty(packInfo.AuthorLink)
                ? ""
                : $"({packInfo.AuthorLink})";

            info += $"by {author} {authorLink}\n\n";
            
            if (!string.IsNullOrEmpty(packInfo.Description))
                info += $"{packInfo.Description}\n\n";

            #region Components display
            info += ComponentDisplay("Characters", packInfo.Characters);
            info += ComponentDisplay("Enemies", packInfo.Enemies);
            info += ComponentDisplay("Items", packInfo.Items);
            info += ComponentDisplay("Companions", packInfo.Companions);
            info += ComponentDisplay("Weapon parts", packInfo.WeaponParts);
            #endregion

            if (packInfo.NotLoadedComponentPaths.Capacity > 0)
            {
                info += $"\nNot loaded ({packInfo.NotLoadedComponentPaths.Capacity}):\n";
                packInfo.NotLoadedComponentPaths.ForEach(x => info += $"  > <color=red>{x}</color>\n");
            }
            
            headerText.text = header;
            infoText.text = info;
            #endregion
        }

        private string ComponentDisplay<T>(string title, List<T> components) where T: BasicComponent
        {
            var text = string.Empty;

            if (components.Capacity <= 0) return text;
            
            text += $"{title} ({components.Capacity}):\n";
            components.ForEach(x => text += $"  > <color=lime>{x.Id}</color>\n");

            return text;
        }
    }
}