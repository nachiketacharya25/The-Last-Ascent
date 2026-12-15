using UnityEngine;
using UnityEngine.InputSystem;

namespace FourthBoon
{
    /// <summary>Nachiket. First person, unseen, unhurried. WASD + mouse; Space to climb up a step.</summary>
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        public static FirstPersonController Instance { get; private set; }

        public Transform cameraPivot;
        public float walkSpeed = 3.2f;
        public float lookSensitivity = 0.08f;
        public float keyLookDegreesPerSecond = 90f;
        public float jumpHeight = 1.1f;
        public float gravity = -14f;
        [Tooltip("Set by Breath: hot air slows you.")]
        public float speedMultiplier = 1f;

        CharacterController _cc;
        float _pitch, _vy;

        void Awake()
        {
            Instance = this;
            _cc = GetComponent<CharacterController>();
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        void Update()
        {
            var kb = Keyboard.current;
            var mouse = Mouse.current;
            if (kb == null || mouse == null) return;

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                if (mouse.leftButton.wasPressedThisFrame && !HUD.LedgerOpen) Lock(true);
            }
            else if (kb.escapeKey.wasPressedThisFrame) Lock(false);

            // Arrow keys look too, for trackpads (and anyone who would rather not swipe).
            Vector2 keys = Vector2.zero;
            if (kb.leftArrowKey.isPressed) keys.x -= 1;
            if (kb.rightArrowKey.isPressed) keys.x += 1;
            if (kb.upArrowKey.isPressed) keys.y += 1;
            if (kb.downArrowKey.isPressed) keys.y -= 1;
            if (keys != Vector2.zero)
            {
                Vector2 k = keys * (keyLookDegreesPerSecond * Time.deltaTime);
                transform.Rotate(0f, k.x, 0f);
                _pitch = Mathf.Clamp(_pitch - k.y, -85f, 85f);
                if (cameraPivot) cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            }

            if (Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 d = mouse.delta.ReadValue() * lookSensitivity;
                transform.Rotate(0f, d.x, 0f);
                _pitch = Mathf.Clamp(_pitch - d.y, -85f, 85f);
                if (cameraPivot) cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            }

            Vector2 move = Vector2.zero;
            if (kb.wKey.isPressed) move.y += 1;
            if (kb.sKey.isPressed) move.y -= 1;
            if (kb.dKey.isPressed) move.x += 1;
            if (kb.aKey.isPressed) move.x -= 1;
            move = Vector2.ClampMagnitude(move, 1f);

            Vector3 v = (transform.right * move.x + transform.forward * move.y) * (walkSpeed * speedMultiplier);

            if (_cc.isGrounded)
            {
                _vy = -1f;
                if (kb.spaceKey.wasPressedThisFrame) _vy = Mathf.Sqrt(-2f * gravity * jumpHeight);
            }
            _vy += gravity * Time.deltaTime;
            v.y = _vy;
            _cc.Move(v * Time.deltaTime);
        }

        /// <summary>Does the player's capsule overlap these bounds? (Never switch a solid on around the player.)</summary>
        public static bool Overlaps(Bounds b) => Instance != null && Instance._cc != null && Instance._cc.bounds.Intersects(b);

        /// <summary>Move the player without the CharacterController fighting it (used when restoring a save).</summary>
        public void Teleport(Vector3 position, float yaw)
        {
            _cc.enabled = false;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            _cc.enabled = true;
            _vy = 0f;
        }

        public static void Lock(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
