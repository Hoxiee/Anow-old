using Game.Scripts.Core.DataPack;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Gameplay.Camera;
using UnityEngine;
using Random = System.Random;

namespace Game.Scripts.Gameplay.Player.Character
{
    public class CharacterSpawner : MonoBehaviour
    {
        [SerializeField] private DataPackStorageSO packStorage;
        [SerializeField] private CharacterBehaviour characterPrefab;
        [SerializeField] private new CameraFollowing camera;
        
        public void Spawn(CharacterComponent characterComponent)
        {
            var character = Instantiate(characterPrefab);
            character.Init(characterComponent);
            
            camera.ChangeTarget(character.transform);
        }

        public void SpawnRandom()
        {
            var random = new Random();
            Spawn(packStorage.AllCharacters[random.Next() % packStorage.AllCharacters.Count]);
        }
    }
}