using UnityEditor;
using UnityEngine;

namespace Game.Scripts.Editor
{
    public class EditorTweaks : EditorWindow
    {
        [MenuItem("Anow/Clear player prefs")]
        public static void ClearPlayerPrefs()
        {
            PlayerPrefs.DeleteAll();
        }
    }
}