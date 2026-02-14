using Truth.Saving;
using UnityEngine;
using Truth.Control;

namespace Truth.Movement
{
    public class Mover : MonoBehaviour, ISaveable
    {
        [SerializeField] private float speed = 5f;
        [SerializeField] private SpriteRenderer sprite;

        private Animator animator;

        private Rigidbody2D rb;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            animator = GetComponentInChildren<Animator>();
        }

        public void Move(Vector2 moveDir)
        {
            rb.linearVelocity = moveDir * speed;
            animator.SetFloat("Speed", moveDir.magnitude);

            if(moveDir.x < 0)
            {
                sprite.flipX = true;
            }
            else
            {
                sprite.flipX = false;
            }
        }

        public object CaptureState()
        {
            return new SerializableVector2(transform.position); 
        }

        public void RestoreState(object state)
        {
            if (state == null)
            {
                Debug.LogWarning($"[SaveableEntity] State is null for {name}");
                return;
            }

            PlayerController playerController = GetComponent<PlayerController>();
            if (playerController != null)
                playerController.enabled = false;

            SerializableVector2 position = (SerializableVector2)state;
            transform.position = position.ToVector2();

            if (playerController != null)
                playerController.enabled = true;
        }
    }
}
