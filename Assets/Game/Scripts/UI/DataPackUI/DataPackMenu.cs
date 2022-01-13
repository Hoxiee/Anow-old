using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.DataPack;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Scripts.UI.DataPackUI
{
    public class DataPackMenu : AbstractMenu
    {
        #region SERIALIZED FIELDS
        [Header("DataPack list")]
        [SerializeField] private GameObject contentGroup;
        [SerializeField] private GameObject cardPrefab;

        [Header("DataPack info")]
        [SerializeField] private Text headerText;
        [SerializeField] private Text infoText;
        #endregion

        #region PRIVATE FIELD
        private DataPackStorageSO _dataPackStorage;
        private EventSystem _eventSystem;
        #endregion

        protected override void OnAwake()
        {
            _dataPackStorage = FindObjectOfType<DataPackLoader>().DataPackStorage;
            _eventSystem = FindObjectOfType<EventSystem>();
        }
        
        protected override void OnBeforeMenuOpened()
        {
            InstantiateDataPackCards();
        }

        protected override void OnAfterMenuOpened()
        {
            _eventSystem.SetSelectedGameObject(
                contentGroup.GetComponentInChildren<DataPackCard>().gameObject);
        }
        
        protected override void OnAfterMenuClosed()
        {
            DestroyDataPackCards();
        }

        private void InstantiateDataPackCards()
        {
            if (_dataPackStorage.DataPacks.Count == 0) return;

            foreach (var dataPackCard in _dataPackStorage.DataPacks.OrderBy(pack => pack.Name).ToList())
                Instantiate(cardPrefab, contentGroup.transform)
                    .GetComponent<DataPackCard>()
                    .Init(dataPackCard);
        }

        private void DestroyDataPackCards()
        {
            foreach (var dataPackCard in contentGroup.GetComponentsInChildren<DataPackCard>())
                Destroy(dataPackCard.gameObject);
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

            if (packInfo.NotLoadedComponents.Capacity > 0)
            {
                info += $"\nNot loaded ({packInfo.NotLoadedComponents.Capacity}):\n";
                packInfo.NotLoadedComponents.ForEach(x => info += 
                    $"  > <color=red>{x.Path}</color> <size=22>({x.Description})</size>\n");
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