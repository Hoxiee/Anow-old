using Game.Scripts.Core.Localization;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts._DEBUG_
{
    public class DebugLocalizationCounter : MonoBehaviour
    {
        public Text text;
    
        private void Update()
        {
            var str = string.Empty;
            GameLocalization.Languages.ForEach(lang => str += $"\n{lang.Name}: {lang.Keys.Count}");
            text.text = str;
        }
    }
}
