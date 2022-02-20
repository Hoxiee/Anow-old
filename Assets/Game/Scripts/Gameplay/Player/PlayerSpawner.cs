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
#pragma warning disable 108,114
        [SerializeField] private CameraFollowing camera;
#pragma warning restore 108,114

        public Action<PlayerBehaviour> PlayerSpawned;

        public void SpawnPlayer()
        {
            var player = Instantiate(playerPrefab);
            player.Init(camera);
            
            var canvas = GameObject.FindGameObjectWithTag("UICanvas").GetComponent<Canvas>();
            
            var hud = Instantiate(hudPrefab, Vector3.zero, Quaternion.identity, canvas.transform);
            hud.transform.SetAsFirstSibling();
            hud.Init(player);
            
            PlayerSpawned?.Invoke(player);
        }
    }
}