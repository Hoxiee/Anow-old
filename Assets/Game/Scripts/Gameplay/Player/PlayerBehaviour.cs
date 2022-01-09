using System;
using Game.Scripts.Core.DataPack;
using Game.Scripts.Core.DataPack.Components;
using Game.Scripts.Gameplay.Camera;
using Game.Scripts.Gameplay.Player.Character;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Scripts.Gameplay.Player
{
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerBehaviour : MonoBehaviour
    {
        [SerializeField] private DataPackStorageSO packStorage; // TODO: Change to opened characters
        [SerializeField] private CharacterBehaviour characterPrefab;
        [SerializeField] private new CameraFollowing camera;

        internal Action OnCharacterChanged;
        internal CharacterBehaviour CurrentCharacter { get; private set; }

        public void Init(CameraFollowing cameraFollowing)
        {
            camera = cameraFollowing;
        }

        internal void ChangeCharacter(CharacterComponent characterComponent)
        {
            if (CurrentCharacter is null)
            {
                CurrentCharacter = Instantiate(characterPrefab, transform);
            }
            else
            {
                Destroy(CurrentCharacter.gameObject);
                CurrentCharacter = Instantiate(characterPrefab, CurrentCharacter.transform.position, Quaternion.identity);
                CurrentCharacter.transform.SetParent(transform);
            }
            
            CurrentCharacter.Init(characterComponent, GetComponent<PlayerInput>());

            camera.ChangeTarget(CurrentCharacter.transform);
            
            OnCharacterChanged?.Invoke();
        }
    }
}
