using System.Collections.Generic;
using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// Saves every node's temperature and ice, the engine's stored heat and where Nachiket stands,
    /// every few seconds and on quit. Restores it on load. Quitting is not a way to undo a hot room.
    /// Nodes are matched by GameObject name + display name, which the builder keeps unique.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public class WorldState : MonoBehaviour
    {
        public float saveEverySeconds = 5f;
        float _timer;

        static string Id(ThermalNode n) => n.gameObject.name + "/" + n.displayName;

        static string Id(RustNode r) => "rust/" + r.gameObject.name + "/" + r.displayName;

        void Start()
        {
            Ledger.EnterScene(gameObject.scene.name);
            var saved = new Dictionary<string, Ledger.NodeState>();
            foreach (var s in Ledger.Nodes) saved[s.id] = s;
            foreach (var n in ThermalNode.All)
            {
                if (!saved.TryGetValue(Id(n), out var s)) continue;
                n.temperature = s.temperature;
                n.iceFraction = s.iceFraction;
                n.acceptsHeat = s.acceptsHeat;
            }
            foreach (var r in RustNode.All)
                if (saved.TryGetValue(Id(r), out var s)) r.restored = s.iceFraction; // stored in the same slot

            var player = FirstPersonController.Instance;
            if (player != null)
            {
                var engine = player.GetComponent<DemonEngine>();
                if (engine != null) engine.RestoreStored(Ledger.EngineStored);
                if (Ledger.HasPosition) player.Teleport(Ledger.Position, Ledger.Yaw);
            }
        }

        void Update()
        {
            _timer += Time.deltaTime;
            if (_timer < saveEverySeconds) return;
            _timer = 0f;
            var player = FirstPersonController.Instance;
            // Only remember a standing position, never mid-fall.
            if (player != null && player.GetComponent<CharacterController>().isGrounded) Save();
        }

        void OnApplicationQuit() => Save();

        void Save()
        {
            var list = new List<Ledger.NodeState>(ThermalNode.All.Count);
            foreach (var n in ThermalNode.All)
                list.Add(new Ledger.NodeState { id = Id(n), temperature = n.temperature, iceFraction = n.iceFraction, acceptsHeat = n.acceptsHeat });
            foreach (var r in RustNode.All)
                list.Add(new Ledger.NodeState { id = Id(r), iceFraction = r.restored });

            var player = FirstPersonController.Instance;
            if (player == null) return;
            var engine = player.GetComponent<DemonEngine>();
            Ledger.SaveWorld(list, engine != null ? engine.Stored : 0, player.transform.position, player.transform.eulerAngles.y);
        }
    }
}
