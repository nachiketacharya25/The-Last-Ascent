using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// A collider that only turns solid once the player is not standing inside it
    /// (a flood that appears, ice that forms around your feet). Prevents getting stuck in geometry.
    /// </summary>
    public class SolidWhenClear : MonoBehaviour
    {
        Collider _col;

        void Awake() => _col = GetComponent<Collider>();

        void OnEnable()
        {
            if (_col == null) _col = GetComponent<Collider>();
            if (_col) _col.enabled = false;
        }

        void Update()
        {
            if (_col == null || _col.enabled) return;
            // A disabled collider's bounds are empty, so use the renderer's.
            var r = GetComponent<Renderer>();
            Bounds b = r != null ? r.bounds : new Bounds(transform.position, transform.lossyScale);
            if (!FirstPersonController.Overlaps(b)) _col.enabled = true;
        }
    }
}
