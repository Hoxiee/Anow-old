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

        public PlayerBehaviour LocalPlayer { get; private set; }

        public PlayerBehaviour SpawnPlayer()
        {
            PlayerBehaviour player;
            
            if (LocalPlayer == null)
            {
                player = Instantiate(playerPrefab);

                player.SetCameraFollowing(cameraFollowing);

                var canvas = GameObject.FindGameObjectWithTag("UICanvas").GetComponent<Canvas>();

                var hud = Instantiate(hudPrefab, Vector3.zero, Quaternion.identity, canvas.transform);
                hud.transform.SetAsFirstSibling();
                hud.Init(player);
                
                player.SetRandomPlayerData(); // TEMP

                LocalPlayer = player;
            }
            else
            {
                player = Instantiate(playerPrefab);
                
                player.SetRandomPlayerData(); // TEMP
            }

            PlayerSpawned?.Invoke(player);

            return player;
        }
    }
}