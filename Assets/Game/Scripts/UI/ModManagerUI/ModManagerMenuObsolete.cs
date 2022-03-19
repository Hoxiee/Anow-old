using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.MenuManagement;
using Game.Scripts.Core.Mods;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Scripts.UI.ModManagerUI
{
    public class ModManagerMenuObsolete : Menu
    {
        [Header("Mod list")]
        [SerializeField] private GameObject contentGroup;
        [SerializeField] private ModCardObsolete cardObsoletePrefab;

        [Header("Mod info")]
        [SerializeField] private Text headerText;
        [SerializeField] private Text infoText;
        
        private EventSystem _eventSystem;
        
        private void Awake()
        {
            _eventSystem = FindObjectOfType<EventSystem>();
        }

        public override void Show()
        {
            base.Show();
            
            InstantiateModCards();
            
            var cardObject = contentGroup.GetComponentInChildren<ModCardObsolete>().gameObject;
            _eventSystem.SetSelectedGameObject(cardObject);
        }
        
        public override void Hide()
        {
            base.Hide();
            
            DestroyModCards();
        }

        private void InstantiateModCards()
        {
            if (ModLoader.Instance.ModStorage.Mods.Count == 0) return;

            foreach (var mod in ModLoader.Instance.ModStorage.Mods.OrderBy(mod => mod.Name).ToList())
            {
                Instantiate(cardObsoletePrefab, contentGroup.transform).Init(mod);
            }
        }

        private void DestroyModCards()
        {
            foreach (var modCard in contentGroup.GetComponentsInChildren<ModCardObsolete>())
                Destroy(modCard.gameObject);
        }

        internal void UpdateDataPackInfoUI(ModInfo modInfo)
        {
            #region Info
            var info = string.Empty;
            
            var author = string.IsNullOrEmpty(modInfo.Author)
                ? "<color=olive>Unknown</color>"
                : $"<color=orange>{modInfo.Author}</color>";
            var authorLink = string.IsNullOrEmpty(modInfo.AuthorLink)
                ? ""
                : $"({modInfo.AuthorLink})";

            info += $"by {author} {authorLink}\n\n";
            
            if (!string.IsNullOrEmpty(modInfo.Description))
                info += $"{modInfo.Description}\n\n";

            #region Components display
            info += ComponentDisplay("Characters", modInfo.Characters);
            info += ComponentDisplay("Companions", modInfo.Companions);
            info += ComponentDisplay("Enemies", modInfo.Enemies);
            info += ComponentDisplay("Items", modInfo.Items);
            info += ComponentDisplay("Weapon parts", modInfo.WeaponParts);
            #endregion

            if (modInfo.NotLoadedComponents.Count > 0)
            {
                info += $"\nNot loaded ({modInfo.NotLoadedComponents.Count}):\n";
                modInfo.NotLoadedComponents.ForEach(x => info += 
                    $"  > <color=red>{x.Path}</color> <size=22>({x.Description})</size>\n");
            }
            
            headerText.text = modInfo.Name;
            infoText.text = info;
            #endregion
        }

        private string ComponentDisplay<T>(string title, List<T> components) where T: BasicComponent
        {
            var text = string.Empty;

            if (components.Count <= 0) return text;
            
            text += $"{title} ({components.Count}):\n";
            components.ForEach(x => text += $"  > <color=lime>{x.Id}</color>\n");

            return text;
        }
    }
}