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
        [SerializeField] private CharacterBehaviour characterPrefab;
#pragma warning disable 108,114
        [SerializeField] private CameraFollowing camera;
#pragma warning restore 108,114

        internal Action CharacterChanged;
        internal CharacterBehaviour CurrentCharacter { get; private set; }

        internal void Init(CameraFollowing cameraFollowing)
        {
            camera = cameraFollowing;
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
            
            CurrentCharacter.Init(characterComponent, GetComponent<PlayerInput>());

            if (camera != null)
            {
                camera.ChangeTarget(CurrentCharacter.transform);
            }
            
            CharacterChanged?.Invoke();
        }
    }
}
