using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.DataPack;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Scripts.UI.DataPackManagementUI
{
    public class DataPackManagementMenu : Menu
    {
        [Header("DataPack list")]
        [SerializeField] private GameObject contentGroup;
        [SerializeField] private DataPackCard cardPrefab;

        [Header("DataPack info")]
        [SerializeField] private Text headerText;
        [SerializeField] private Text infoText;
        
        private DataPackStorageSO _dataPackStorage;
        private EventSystem _eventSystem;
        
        protected override void Init()
        {
            _dataPackStorage = FindObjectOfType<DataPackLoader>().DataPackStorage;
            _eventSystem = FindObjectOfType<EventSystem>();
        }

        public override void Show()
        {
            base.Show();
            
            InstantiateDataPackCards();
            
            var cardObject = contentGroup.GetComponentInChildren<DataPackCard>().gameObject;
            if (cardObject != null)
                _eventSystem.SetSelectedGameObject(cardObject);
        }
        
        public override void Hide()
        {
            base.Hide();
            
            DestroyDataPackCards();
        }

        private void InstantiateDataPackCards()
        {
            if (_dataPackStorage.DataPacks.Count == 0) return;

            foreach (var dataPack in _dataPackStorage.DataPacks.OrderBy(pack => pack.Name).ToList())
            {
                Instantiate(cardPrefab, contentGroup.transform).Init(dataPack);
            }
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