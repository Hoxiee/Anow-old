using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.Localization;
using Game.Scripts.Core.Mods;
using Game.Scripts.Core.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.ModManager.Pages
{
    public class ModManagerCollection : MonoBehaviour
    {
        [SerializeField] private RectTransform hasMods;
        [SerializeField] private RectTransform noMods;
        
        [Header("Mod list")]
        [SerializeField] private RectTransform modTabGroupContent;
        [SerializeField] private ModTab modTabTemplate;
        
        [Header("Mod details")]
        [SerializeField] private RectTransform sectionDetails;
        
        [Header("Details header")]
        [SerializeField] private Text headerModNameText;
        [SerializeField] private Text headerModAuthorText;
        [Header("Details description")]
        [SerializeField] private Text descriptionText;
        [SerializeField] private Text componentsText;
        [Header("Details thumbnail")]
        [SerializeField] private RectTransform sectionThumbnails;
        [SerializeField] private Image thumbnailTemplate;
        [SerializeField] private RectTransform thumbnailView;
        [SerializeField] private Image thumbnailImage;
        [Header("Details control bar")]
        [SerializeField] private RectTransform sectionControlLayout;
        [SerializeField] private Button descriptionButton;
        [SerializeField] private Button componentsButton;
        [SerializeField] private Text enableButtonText;

        private ModInfo _currentModInfo;

        private void Awake()
        {
            GameConfig.Settings.LanguageUpdated += Localize;
        }

        private void Start()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(sectionControlLayout);
            
            DestroyModTabs();
            InstantiateModTabs();
            
            descriptionText.gameObject.SetActive(true);
            
            if (ModLoader.Instance != null && ModLoader.Instance.ModStorage.Mods.Count > 0)
            {
                hasMods.gameObject.SetActive(true);
                noMods.gameObject.SetActive(false);
            }
            else
            {
                hasMods.gameObject.SetActive(false);
                noMods.gameObject.SetActive(true);
            }
            
            LayoutRebuilder.ForceRebuildLayoutImmediate(sectionControlLayout);
        }

        private void OnDestroy()
        {
            GameConfig.Settings.LanguageUpdated -= Localize;
        }
        
        private void Update()
        {
            if (thumbnailView.gameObject.activeSelf) return;
        
            if (_currentModInfo != null && Input.GetKeyDown(KeyCode.C))
            {
                if (descriptionButton.transform.parent.gameObject.activeSelf)
                {
                    descriptionButton.onClick?.Invoke();
                }
                else if (componentsText.transform.parent.gameObject.activeSelf)
                {
                    componentsButton.onClick?.Invoke();
                }
            }
        }

        public void UpdateDetails(ModInfo mod)
        {
            _currentModInfo = mod;

            if (_currentModInfo == null) return;
            
            sectionDetails.gameObject.SetActive(true);
            sectionControlLayout.gameObject.SetActive(true);
            enableButtonText.gameObject.SetActive(true);

            if (mod.Images.Count > 0)
            {
                sectionThumbnails.gameObject.SetActive(true);
                
                foreach (var image in mod.Images)
                {
                    var thumbnailObject = Instantiate(thumbnailTemplate, sectionThumbnails.GetComponent<ScrollRect>().content);
                    thumbnailObject.gameObject.SetActive(true);
                    thumbnailObject.sprite = image;
                    thumbnailObject.GetComponent<Button>().onClick.AddListener(() => OpenThumbnailView(thumbnailObject.sprite));
                }
            }

            headerModNameText.text = $"{_currentModInfo.Name} " +
                                     $"<color=#888>v{_currentModInfo.Version}</color> " + 
                                     $"<size=30><color=#B8B8B8>ID: {_currentModInfo.Id}</color></size>";
            
            headerModAuthorText.text = string.IsNullOrEmpty(_currentModInfo.Author) == false
                ? $"{GameLocalization.GetLocalizedString("menu.mod_manager.by")} " +
                  $"<color=#CDB022>{_currentModInfo.Author}</color>"
                : $"{GameLocalization.GetLocalizedString("menu.mod_manager.by")} " +
                  $"<color=#8E8984>{GameLocalization.GetLocalizedString("base.unknown")}</color>";

            var description = string.Empty;
            
            if (string.IsNullOrEmpty(_currentModInfo.Description) == false)
                description += $"{_currentModInfo.Description}";

            var components = string.Empty;

            #region Components display
            components += ComponentDisplay("Characters", _currentModInfo.Characters);
            components += ComponentDisplay("Companions", _currentModInfo.Companions);
            components += ComponentDisplay("Enemies", _currentModInfo.Enemies);
            components += ComponentDisplay("Items", _currentModInfo.Items);
            components += ComponentDisplay("Weapon parts", _currentModInfo.WeaponParts);
            #endregion

            if (_currentModInfo.NotLoadedComponents.Count > 0)
            {
                components += $"\n{GameLocalization.GetLocalizedString("menu.mod_manager.not_loaded")} " +
                              $"({mod.NotLoadedComponents.Count}):\n";
                _currentModInfo.NotLoadedComponents.ForEach(x =>
                    components += $"  > <color=red>{x.Path}</color> <size=22>({x.Description})</size>\n");
            }

            descriptionText.text = description;
            componentsText.text = components;
            
            LayoutRebuilder.ForceRebuildLayoutImmediate(sectionControlLayout);
        }

        public void ClearDetails(bool clearModInfo = true)
        {
            if (clearModInfo) _currentModInfo = null;
            componentsText.text = string.Empty;
            descriptionText.text = string.Empty;
            headerModNameText.text = string.Empty;
            headerModAuthorText.text = string.Empty;
            sectionControlLayout.gameObject.SetActive(false);
            
            sectionThumbnails.gameObject.SetActive(false);
            
            foreach (var image in sectionThumbnails.GetComponent<ScrollRect>().content.GetComponentsInChildren<Image>())
            {
                Destroy(image.gameObject);
            }
        }

        private void Localize()
        {
            ClearDetails(false);
            UpdateDetails(_currentModInfo);
        }

        private void OpenThumbnailView(Sprite sprite)
        {
            thumbnailView.gameObject.SetActive(true);
            thumbnailImage.sprite = sprite;
        }

        private void InstantiateModTabs()
        {
            if (ModLoader.Instance.ModStorage.Mods.Count == 0) return;

            foreach (var mod in ModLoader.Instance.ModStorage.Mods.OrderBy(mod => mod.Name).ToList())
            {
                var modTab = Instantiate(modTabTemplate, modTabGroupContent.transform);
                modTab.Init(this, mod);
                modTab.gameObject.SetActive(true);
            }
        }

        private void DestroyModTabs()
        {
            foreach (var modTab in modTabGroupContent.GetComponentsInChildren<ModTab>())
            {
                Destroy(modTab.gameObject);
            }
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