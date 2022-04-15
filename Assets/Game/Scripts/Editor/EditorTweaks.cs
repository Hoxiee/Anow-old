using UnityEditor;
using UnityEngine;

namespace Game.Scripts.Editor
{
    public class EditorTweaks : EditorWindow
    {
        [MenuItem("Anow/Clear All PlayerPrefs")]
        public static void ClearPlayerPrefs()
        {
            PlayerPrefs.DeleteAll();
        }
    }
}