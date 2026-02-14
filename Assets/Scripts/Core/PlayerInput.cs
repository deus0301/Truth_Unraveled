using UnityEngine;
using UnityEngine.InputSystem;

namespace Truth.Core
{
    public class PlayerInput : MonoBehaviour
    {
        private PlayerInputActions inputActions;

        private InputAction _move;
        private InputAction _interact;
        public FrameInput frame;

        void Awake()
        {
            inputActions = new PlayerInputActions();

            _move = inputActions.Player.Move;
            _interact = inputActions.Player.Interact;
            
        }
        
        void Update()
        {
            frame = GatherInput();
        }

        void OnEnable()
        {
            inputActions.Enable();
        }

        void OnDisable()
        {
            inputActions.Disable();
        }

        private FrameInput GatherInput()
        {
            return new FrameInput
            {
                Move = _move.ReadValue<Vector2>(),
                Interact = _interact.WasPressedThisFrame(),
            };
        }
    }
    public struct FrameInput
    {
        public Vector2 Move;
        public bool Interact;
    }
}
