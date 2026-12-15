using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// Water you can only stand on once it is ice. It stays solid until it has half melted (hysteresis),
    /// and it never turns solid around the player's feet.
    /// </summary>
    public class IceBridge : MonoBehaviour
    {
        public ThermalNode water;
        public Collider walkable;
        [Range(0f, 1f)] public float meltsBelow = 0.5f;
        [TextArea] public string frozenLine = "";
        bool _announced, _solid;
        Renderer _renderer;

        void Awake() => _renderer = GetComponent<Renderer>();

        void Update()
        {
            if (water == null || walkable == null) return;

            if (!_solid && water.IsFrozen) _solid = true;
            else if (_solid && water.iceFraction < meltsBelow) _solid = false;

            bool enable = _solid;
            if (enable && !walkable.enabled && _renderer != null && FirstPersonController.Overlaps(_renderer.bounds))
                enable = false; // wait until the player steps out
            if (walkable.enabled != enable) walkable.enabled = enable;

            if (_solid && !_announced)
            {
                _announced = true;
                if (!string.IsNullOrEmpty(frozenLine)) Chitragupt.Say(frozenLine);
                AudioDirector.Play(Sfx.Creak, transform.position);
            }
        }
    }
}
