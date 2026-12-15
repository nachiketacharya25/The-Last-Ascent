using System.Collections.Generic;
using UnityEngine;

namespace FourthBoon
{
    /// <summary>A room's air. Nachiket breathes it; the engine overflows into it when full.</summary>
    public class RoomZone : Zone
    {
        public static readonly List<RoomZone> All = new List<RoomZone>();
        public string roomName = "Room";
        public ThermalNode air;

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        public static RoomZone At(Vector3 p)
        {
            foreach (var r in All) if (r.Contains(p)) return r;
            return All.Count > 0 ? All[0] : null;
        }
    }
}
