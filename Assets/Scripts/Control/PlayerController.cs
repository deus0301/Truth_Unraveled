using UnityEngine;
using Truth.Core;
using Truth.Movement;

namespace Truth.Control
{
    public class PlayerController : MonoBehaviour
    {
        public FrameInput frameInput { get; private set; }
        private PlayerInput playerInput;
        private Mover mover;

        void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
            mover = GetComponent<Mover>();
        }

        void FixedUpdate()
        {
            GatherInput();
            mover.Move(frameInput.Move);
        }

        void GatherInput()
        {
            frameInput = playerInput.frame;
        }
        public void LockControl()
        {
            frameInput = default;
            enabled = false;
        }

        public void UnlockControl()
        {
            enabled = true;
        }
    }
}
