using Photon.Pun;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Scripts.UI.LobbyUI
{
    public class LobbyManager : MonoBehaviourPunCallbacks
    {
        [SerializeField] private InputField roomInputField;

        private void Start()
        {
            PhotonNetwork.ConnectUsingSettings();
        }
    }
}