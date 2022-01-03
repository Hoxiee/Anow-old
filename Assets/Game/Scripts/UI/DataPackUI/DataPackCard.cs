using Game.Scripts.Core.DataPack;
using Game.Scripts.UI.Base;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Scripts.UI.DataPackUI
{
    public class DataPackCard : AbstractToggleCard
    {
        [SerializeField] private DataPackInfo packInfo;
        [Space]
        [SerializeField] private Image iconImage;
        [SerializeField] private Text headerText;
        [SerializeField] private Text descriptionText;

        private DataPackMenu _menu;

        protected override void OnStart()
        {
            base.OnStart();
            
            _menu = FindObjectOfType<DataPackMenu>();
        }

        public override void OnUpdateSelected()
        {
            base.OnUpdateSelected();
            
            _menu.UpdateDataPackInfoUI(packInfo);
        }

        internal void Init(DataPackInfo dataPackInfo)
        {
            packInfo = dataPackInfo;
            if (packInfo.Icon != null) iconImage.sprite = packInfo.Icon;
            headerText.text = packInfo.Name;
            descriptionText.text = packInfo.Description;
        }
    }
}