using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Game.Scripts.Core.Localization.Editor
{
    public class LocalizationGUI : EditorWindow
    {
        private List<LocaleSO> _locales;
        
        [MenuItem("Anow/Localization menu")]
        public static void ShowWindow()
        {
            var window = GetWindow<LocalizationGUI>();
            window.titleContent = new GUIContent("Localization");
            window.Repaint();
        }

        private void OnEnable()
        {
            _locales = LoadLocales();
        }

        private void OnGUI()
        {
            foreach (var locale in _locales)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Box(locale.LanguageName, GUILayout.Width(220), GUILayout.ExpandHeight(false));
                GUILayout.EndHorizontal();
            }
        }

        private static List<LocaleSO> LoadLocales()
        {
            var assets = new List<LocaleSO>();
            
            foreach (var assetGuid in AssetDatabase.FindAssets("t:LocaleSO"))
            {
                var asset = AssetDatabase.LoadAssetAtPath<LocaleSO>(AssetDatabase.GUIDToAssetPath(assetGuid));
                
                assets.Add(asset);
            }

            return assets;
        }
    }
}