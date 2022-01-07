using Game.Scripts.Gameplay.Camera;
using UnityEngine;

namespace Game.Scripts.Gameplay.Player
{
    public class PlayerSpawner : MonoBehaviour
    {
        [SerializeField] private PlayerBehaviour playerPrefab;
        [SerializeField] private new CameraFollowing camera;

        public void SpawnPlayer()
        {
            var player = Instantiate(playerPrefab);
            player.Init(camera);
        }
    }
}