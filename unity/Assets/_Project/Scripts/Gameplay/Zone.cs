using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// Box region checked against the player's position each frame (no physics trigger setup to get wrong).
    /// The BoxCollider is only used for its bounds and is forced to be a trigger.
    /// </summary>
    [RequireComponent(typeof(BoxCollider))]
    public abstract class Zone : MonoBehaviour
    {
        BoxCollider _box;
        protected bool Inside { get; private set; }

        protected virtual void Awake()
        {
            _box = GetComponent<BoxCollider>();
            _box.isTrigger = true;
        }

        public bool Contains(Vector3 p)
        {
            if (_box == null) _box = GetComponent<BoxCollider>();
            return _box != null && _box.bounds.Contains(p);
        }

        protected virtual void Update()
        {
            var player = FirstPersonController.Instance;
            if (player == null) return;
            bool inside = Contains(player.transform.position + Vector3.up);
            if (inside && !Inside) OnEnter();
            Inside = inside;
        }

        protected virtual void OnEnter() { }
    }
}
