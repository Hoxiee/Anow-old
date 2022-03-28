using System.Collections.Generic;
using Game.Scripts.Core.MenuManagement;
using ModIO;
using ModIO.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Game.Scripts.UI.ModManager.Discover
{
    [DisallowMultipleComponent]
    public class ModView : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private ModProfile profile;
        [SerializeField] private ModStatistics statistics;
        [Space]
        [SerializeField] private bool replaceMissingDescription = true;
        
        [Header("Mod View Events")]
        public UnityEvent<ModProfile> ProfileChanged;
        public UnityEvent<ModStatistics> StatisticsChanged;

        #region GETTERS
        public ModProfile Profile
        {
            get => profile;
            set
            {
                if (profile == value) return;
                
                profile = value;

                if (replaceMissingDescription && profile != null)
                {
                    if (string.IsNullOrEmpty(profile.descriptionAsText) && string.IsNullOrEmpty(profile.descriptionAsHTML))
                    {
                        profile.descriptionAsText = profile.summary;
                        profile.descriptionAsHTML = profile.summary;
                    }
                }

                ProfileChanged?.Invoke(profile);
            }
        }
        
        public ModStatistics Statistics
        {
            get => statistics;
            set
            {
                if (statistics == value) return;
                
                statistics = value;

                StatisticsChanged?.Invoke(statistics);
            }
        }
        #endregion

        private void Start()
        {
            var modViewElements = gameObject.GetComponentsInChildren<IModViewElement>(true);

            foreach (var modViewElement in modViewElements)
            {
                modViewElement.SetModView(this);
            }
        }

        public void AttemptSubscribe()
        {
            if (profile != null)
            {
                ModBrowser.instance.SubscribeToMod(profile.id);
            }
        }

        public void AttemptUnsubscribe()
        {
            if (profile != null)
            {
                MenuManager.Instance.ShowDialog(new Dialog.DialogData
                {
                    Header = "Unsubscribe Confirmation",
                    Message = $"Do you wish to unsubscribe from {profile.name} and uninstall it from your system?",
                    Buttons = new List<Dialog.DialogData.DialogButton>
                    {
                        new Dialog.DialogData.DialogButton
                        {
                            Text = "CANCEL",
                            Color = new Color(0.99607f, 0.77647f, 0.73725f, 1),
                            Callback = () =>
                            {
                                Debug.Log("<color=red>Cancel</color>");
                                MenuManager.Instance.CloseDialog();
                            }
                        },
                        new Dialog.DialogData.DialogButton
                        {
                            Text = "SUBMIT",
                            Color = new Color(0.85882f, 0.99607f, 0.73725f, 1),
                            Callback = () =>
                            {
                                Debug.Log("<color=lime>Submit</color>");
                                MenuManager.Instance.CloseDialog();
                            }
                        }
                    }
                });
            }
        }

        public void AttemptEnableMod()
        {
            if (profile != null)
            {
                ModBrowser.instance.EnableMod(profile.id);
            }
        }
        
        public void AttemptDisableMod()
        {
            if (profile != null)
            {
                ModBrowser.instance.DisableMod(profile.id);
            }
        }
        
        public void AttemptRate(ModRatingValue rate)
        {
            if(profile != null)
            {
                ModBrowser.instance.AttemptRateMod(profile.id, rate);
            }
        }
    }
}