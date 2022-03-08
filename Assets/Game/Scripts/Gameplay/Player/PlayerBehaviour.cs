using System;
using Game.Scripts.Core.Mods.Components;
using Game.Scripts.Gameplay.Camera;
using Game.Scripts.Gameplay.Player.Character;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Gameplay.Player
{
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerBehaviour : MonoBehaviour
    {
        [Header("General")]
        [SerializeField] private long id;
#pragma warning disable 108,114
        [SerializeField] private string name;
#pragma warning restore 108,114
        
        [Header("Components")]
        [SerializeField] private CharacterBehaviour characterPrefab;
        
        internal Action CharacterChanged;
        internal CharacterBehaviour CurrentCharacter { get; private set; }

        public long Id => id;
        public string Name => name;

        private CameraFollowing _cameraFollowing;

        internal void SetPlayerData(long newId, string newName)
        {
            id = newId;
            name = newName;
        }

        internal void SetRandomPlayerData()
        {
            var rndId = new System.Random().Next(100000, 999999);
            SetPlayerData(rndId, "Player");
        }

        internal void SetCameraFollowing(CameraFollowing cameraFollowing)
        {
            _cameraFollowing = cameraFollowing;
        }

        internal string GetFullName()
        {
            return $"{name}-{id}";
        }

        internal void ChangeCharacter(CharacterComponent characterComponent)
        {
            if (CurrentCharacter == null)
            {
                CurrentCharacter = Instantiate(characterPrefab, transform);
            }
            else
            {
                Destroy(CurrentCharacter.gameObject);
                CurrentCharacter = Instantiate(characterPrefab, CurrentCharacter.transform.position, Quaternion.identity);
                CurrentCharacter.transform.SetParent(transform);
            }
            
            CurrentCharacter.Init(characterComponent);
            CurrentCharacter.SetInput(GetComponent<PlayerInput>());

            if (_cameraFollowing != null)
            {
                _cameraFollowing.ChangeTarget(CurrentCharacter.transform);
            }
            
            CharacterChanged?.Invoke();
        }
    }
}
