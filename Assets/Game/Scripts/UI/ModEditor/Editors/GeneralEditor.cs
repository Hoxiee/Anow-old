using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Scripts.UI.ModEditor.Editors
{
    public class GeneralEditor : MonoBehaviour
    {
        [Header("Editors")]
        [SerializeField] private CharacterEditor characterEditor;

        public void Button_Save()
        {
            
        }

        public void Button_Exit()
        {
            SceneManager.LoadSceneAsync("MainScene",  LoadSceneMode.Single);
        }

        private void SaveModInFolder()
        {
            
        }
    }
}