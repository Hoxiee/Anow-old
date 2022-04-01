using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.Localization;
using Game.Scripts.Core.MenuManagement;
using Game.Scripts.Core.Mods;
using Game.Scripts.Core.Settings;
using Game.Scripts.UI.ModManager.Pages;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.ModManager
{
    public class ModManagerMenu : Menu
    {
        [Header("General")]
        [SerializeField] private ModManagerCollection modManagerCollection;
        [SerializeField] private ModManagerDiscover modManagerDiscover;
        // [SerializeField] private RectTransform sectionLoadedMods;
        // [SerializeField] private RectTransform sectionNoLoadedMods;
        // [SerializeField] private RectTransform sectionHeaderTabGroup;
        //
        // [Header("Mod list")]
        // [SerializeField] private RectTransform modTabGroupContent;
        // [SerializeField] private ModTab modTabPrefab;
        //
        // [Header("Mod details")]
        // [SerializeField] private RectTransform sectionDetails;
        //
        // [Header("Details header")]
        // [SerializeField] private Text headerModNameText;
        // [SerializeField] private Text headerModAuthorText;
        // [Header("Details description")]
        // [SerializeField] private Text descriptionText;
        // [SerializeField] private Text componentsText;
        // [SerializeField] private RectTransform sectionDescription;
        // [Header("Details thumbnail")]
        // [SerializeField] private RectTransform sectionThumbnails;
        // [SerializeField] private Image thumbnailPrefab;
        // [SerializeField] private RectTransform thumbnailView;
        // [SerializeField] private Image thumbnailImage;
        // [Header("Details control bar")]
        // [SerializeField] private RectTransform controlLayout;
        // [SerializeField] private Button descriptionButton;
        // [SerializeField] private Button componentsButton;
        // [SerializeField] private Text controlEnableButton;

        // private ModInfo _currentModInfo;
        //
        // private void Awake()
        // {
        //     GameConfig.Settings.LanguageUpdated += Localize;
        // }
        //
        // private void Start()
        // {
        //     LayoutRebuilder.ForceRebuildLayoutImmediate(controlLayout);
        //     
        //     DestroyModTabs();
        //     InstantiateModTabs();
        //     
        //     descriptionText.gameObject.SetActive(true);
        // }
        //
        // private void OnDestroy()
        // {
        //     GameConfig.Settings.LanguageUpdated -= Localize;
        // }
        //
        // private void Update()
        // {
        //     if (thumbnailView.gameObject.activeSelf) return;
        //
        //     if (_currentModInfo != null && Input.GetKeyDown(KeyCode.C))
        //     {
        //         if (descriptionButton.transform.parent.gameObject.activeSelf)
        //         {
        //             descriptionButton.onClick?.Invoke();
        //         }
        //         else if (componentsText.transform.parent.gameObject.activeSelf)
        //         {
        //             componentsButton.onClick?.Invoke();
        //         }
        //     }
        // }

        public override void Show()
        {
            base.Show();

            // if (ModLoader.Instance != null && ModLoader.Instance.ModStorage.Mods.Count > 0)
            // {
            //     sectionLoadedMods.gameObject.SetActive(true);
            //     sectionNoLoadedMods.gameObject.SetActive(false);
            //     sectionHeaderTabGroup.gameObject.SetActive(true);
            // }
            // else
            // {
            //     sectionLoadedMods.gameObject.SetActive(false);
            //     sectionNoLoadedMods.gameObject.SetActive(true);
            //     sectionHeaderTabGroup.gameObject.SetActive(false);
            // }
            //
            // LayoutRebuilder.ForceRebuildLayoutImmediate(controlLayout);
        }

        // private void InstantiateModTabs()
        // {
        //     if (ModLoader.Instance.ModStorage.Mods.Count == 0) return;
        //
        //     foreach (var mod in ModLoader.Instance.ModStorage.Mods.OrderBy(mod => mod.Name).ToList())
        //     {
        //         var modTab = Instantiate(modTabPrefab, modTabGroupContent.transform);
        //         modTab.Init(this, mod);
        //         modTab.gameObject.SetActive(true);
        //     }
        // }
        //
        // private void DestroyModTabs()
        // {
        //     foreach (var modTab in modTabGroupContent.GetComponentsInChildren<ModTab>())
        //     {
        //         Destroy(modTab.gameObject);
        //     }
        // }
        //
        // public void OpenThumbnailView(Sprite sprite)
        // {
        //     thumbnailView.gameObject.SetActive(true);
        //     thumbnailImage.sprite = sprite;
        // }

        public void Button_Back()
        {
            FindObjectOfType<MenuManager>()?.ShowLast();
        }
        
        public void Button_Control_Enable()
        {
            
        }

        // public void UpdateDetails(ModInfo mod)
        // {
        //     _currentModInfo = mod;
        //
        //     if (_currentModInfo == null) return;
        //     
        //     sectionDetails.gameObject.SetActive(true);
        //     controlLayout.gameObject.SetActive(true);
        //     controlEnableButton.gameObject.SetActive(true);
        //
        //     if (mod.Images.Count > 0)
        //     {
        //         sectionThumbnails.gameObject.SetActive(true);
        //         sectionDescription.anchoredPosition = new Vector2(0, 80);
        //         sectionDescription.sizeDelta = new Vector2(0, -160);
        //         
        //         foreach (var image in mod.Images)
        //         {
        //             var imageObject = Instantiate(thumbnailPrefab, sectionThumbnails.GetComponent<ScrollRect>().content);
        //             imageObject.gameObject.SetActive(true);
        //             imageObject.sprite = image;
        //             imageObject.GetComponent<Button>().onClick.AddListener(() => OpenThumbnailView(imageObject.sprite));
        //         }
        //     }
        //
        //     headerModNameText.text = $"{_currentModInfo.Name} " +
        //                              $"<color=#888>v{_currentModInfo.Version}</color> " + 
        //                              $"<size=30><color=#B8B8B8>ID: {_currentModInfo.Id}</color></size>";
        //     
        //     headerModAuthorText.text = string.IsNullOrEmpty(_currentModInfo.Author) == false
        //         ? $"{GameLocalization.GetLocalizedString("menu.mod_manager.by")} " +
        //           $"<color=#CDB022>{_currentModInfo.Author}</color>"
        //         : $"{GameLocalization.GetLocalizedString("menu.mod_manager.by")} " +
        //           $"<color=#8E8984>{GameLocalization.GetLocalizedString("base.unknown")}</color>";
        //
        //     var description = string.Empty;
        //     
        //     if (string.IsNullOrEmpty(_currentModInfo.Description) == false)
        //         description += $"{_currentModInfo.Description}";
        //
        //     var components = string.Empty;
        //
        //     #region Components display
        //     components += ComponentDisplay("Characters", _currentModInfo.Characters);
        //     components += ComponentDisplay("Companions", _currentModInfo.Companions);
        //     components += ComponentDisplay("Enemies", _currentModInfo.Enemies);
        //     components += ComponentDisplay("Items", _currentModInfo.Items);
        //     components += ComponentDisplay("Weapon parts", _currentModInfo.WeaponParts);
        //     #endregion
        //
        //     if (_currentModInfo.NotLoadedComponents.Count > 0)
        //     {
        //         components += $"\n{GameLocalization.GetLocalizedString("menu.mod_manager.not_loaded")} " +
        //                       $"({mod.NotLoadedComponents.Count}):\n";
        //         _currentModInfo.NotLoadedComponents.ForEach(x =>
        //             components += $"  > <color=red>{x.Path}</color> <size=22>({x.Description})</size>\n");
        //     }
        //
        //     descriptionText.text = description;
        //     componentsText.text = components;
        //     
        //     LayoutRebuilder.ForceRebuildLayoutImmediate(controlLayout);
        // }
        //
        // public void ClearDetails(bool clearModInfo = true)
        // {
        //     if (clearModInfo) _currentModInfo = null;
        //     componentsText.text = string.Empty;
        //     descriptionText.text = string.Empty;
        //     headerModNameText.text = string.Empty;
        //     headerModAuthorText.text = string.Empty;
        //     controlLayout.gameObject.SetActive(false);
        //     
        //     sectionThumbnails.gameObject.SetActive(false);
        //     sectionDescription.anchoredPosition = Vector2.zero;
        //     sectionDescription.sizeDelta = Vector2.zero;
        //     
        //     foreach (var image in sectionThumbnails.GetComponent<ScrollRect>().content.GetComponentsInChildren<Image>())
        //     {
        //         Destroy(image.gameObject);
        //     }
        // }
        //
        // private void Localize()
        // {
        //     ClearDetails(false);
        //     UpdateDetails(_currentModInfo);
        // }
        //
        // private string ComponentDisplay<T>(string title, List<T> components) where T: BasicComponent
        // {
        //     var text = string.Empty;
        //
        //     if (components.Count <= 0) return text;
        //     
        //     text += $"{title} ({components.Count}):\n";
        //     components.ForEach(x => text += $"  > <color=lime>{x.Id}</color>\n");
        //
        //     return text;
        // }
    }
}