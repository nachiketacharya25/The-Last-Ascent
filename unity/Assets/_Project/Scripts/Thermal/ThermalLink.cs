using System.Collections.Generic;
using UnityEngine;

namespace FourthBoon
{
    /// <summary>Conduction/convection path between two nodes. Heat flow = conductance * (Ta - Tb), watts.</summary>
    public class ThermalLink : MonoBehaviour
    {
        public static readonly List<ThermalLink> All = new List<ThermalLink>();

        public ThermalNode a;
        public ThermalNode b;
        [Tooltip("W/K. Doorway of air ~5,000; rock face ~200,000; sealed wall ~500.")]
        public float conductance = 1000f;

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);
    }
}
