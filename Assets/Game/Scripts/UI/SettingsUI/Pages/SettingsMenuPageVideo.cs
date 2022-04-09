using System.Collections.Generic;
using System.Linq;
using Game.Scripts.Core.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.SettingsUI.Pages
{
    public class SettingsMenuPageVideo : MonoBehaviour
    {
        #if UNITY_STANDALONE
        [SerializeField] private Dropdown dropdownDisplayModes;
        [SerializeField] private Dropdown dropdownResolutions;
        [SerializeField] private Toggle toggleVSync;
        [SerializeField] private Dropdown dropdownFPS;

        private List<Resolution> _resolutions;
        #endif
        
        private void Awake()
        {
            InitDisplayModes();
            InitResolutions();
            InitVSync();
            InitFPS();
        }

        private void InitResolutions()
        {
#if UNITY_STANDALONE
            _resolutions = Screen.resolutions.Reverse().ToList();

            dropdownResolutions.options.Clear();
            dropdownResolutions.AddOptions(_resolutions.Select(res => $"{res.width}x{res.height}").ToList());

            dropdownResolutions.SetValueWithoutNotify(_resolutions.FindIndex(res =>
                res.width == Screen.currentResolution.width &&
                res.height == Screen.currentResolution.height));

            dropdownResolutions.interactable = !Screen.fullScreen;
            dropdownResolutions.onValueChanged.AddListener(SetResolutionById);

            void SetResolutionById(int id)
            {
                Screen.SetResolution(_resolutions[id].width, _resolutions[id].height, Screen.fullScreen);
            }
#else
            Destroy(dropdownResolutions.transform.parent.gameObject);
#endif
        }

        private void InitDisplayModes()
        {
#if UNITY_STANDALONE
            dropdownDisplayModes.options.Clear();
            dropdownDisplayModes.AddOptions(new List<string> {"Windowed", "Fullscreen"});
            
            dropdownDisplayModes.SetValueWithoutNotify(Screen.fullScreen ? 1 : 0);
            
            dropdownDisplayModes.onValueChanged.AddListener(SetDisplayModeById);
            
            void SetDisplayModeById(int id)
            {
                var fullscreen = dropdownDisplayModes.value == 1;

                dropdownResolutions.interactable = !fullscreen;

                if (fullscreen)
                {
                    dropdownResolutions.value = 0;
                    
                    var maxResolution = Screen.resolutions.Last();
                    Screen.SetResolution(maxResolution.width, maxResolution.height, true);
                }
                else
                {
                    Screen.SetResolution(Screen.width, Screen.height, false);
                }
            }
#else
            Destroy(dropdownDisplayModes.transform.parent.gameObject);
#endif
        }

        private void InitVSync()
        {
            toggleVSync.isOn = GameConfig.Settings.VSync;
            toggleVSync.onValueChanged.AddListener(GameConfig.Settings.SetVSync);
        }

        private void InitFPS()
        {
            dropdownFPS.SetValueWithoutNotify(dropdownFPS.options.FindIndex(fps =>
                fps.text == Application.targetFrameRate.ToString()));
            dropdownFPS.onValueChanged.AddListener(SetFPS);
            
            void SetFPS(int id)
            {
                GameConfig.Settings.SetFPS(int.Parse(dropdownFPS.options[id].text));
            }
        }
    }
}