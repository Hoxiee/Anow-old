using Game.Scripts.Core.DataPack;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Gameplay.Camera;
using UnityEngine;
using Random = System.Random;

namespace Game.Scripts.Gameplay.Player.Character
{
    public class CharacterSpawnerBehaviour : MonoBehaviour
    {
        [SerializeField] private DataPackStorageSO packStorage;
        [SerializeField] private CharacterBehaviour characterPrefab;
        [SerializeField] private new CameraFollowing camera;
        
        public void Spawn(CharacterComponent character)
        {
            var obj = Instantiate(characterPrefab);
            obj.Init(character);
            
            camera.ChangeTarget(obj.transform);
        }

        public void SpawnRandom()
        {
            var rnd = new Random();
            Spawn(packStorage.AllCharacters[rnd.Next() % packStorage.AllCharacters.Count]);
        }
    }
}