using System;
using Game.Scripts.Gameplay.Camera;
using Game.Scripts.UI.HUD;
using UnityEngine;

namespace Game.Scripts.Gameplay.Player
{
    public class PlayerSpawner : MonoBehaviour
    {
        [SerializeField] private PlayerBehaviour playerPrefab;
        [SerializeField] private HUDUpdater hudPrefab;
        [SerializeField] private CameraFollowing cameraFollowing;

        public Action<PlayerBehaviour> PlayerSpawned;

        public PlayerBehaviour SpawnPlayer()
        {
            var player = Instantiate(playerPrefab);
            player.Init(cameraFollowing);

            var canvas = GameObject.FindGameObjectWithTag("UICanvas").GetComponent<Canvas>();

            var hud = Instantiate(hudPrefab, Vector3.zero, Quaternion.identity, canvas.transform);
            hud.transform.SetAsFirstSibling();
            hud.Init(player);

            PlayerSpawned?.Invoke(player);

            return player;
        }
    }
}