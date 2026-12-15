using System.Collections.Generic;
using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// One lump of matter with a temperature: a room's air, a pipe's coolant, a strip of water, a rock face.
    /// All units SI: joules, kelvin, kilograms. Energy is exact; only the demon engine's power is fiction.
    /// Internal energy (relative to 0 K) = heatCapacity * T - iceFraction * waterMass * L.
    /// ponytail: one constant heat capacity per node (water's sensible heat lumped in), add separate
    /// ice/liquid capacities if sub-zero gameplay ever needs that precision.
    /// </summary>
    public class ThermalNode : MonoBehaviour
    {
        public const float FreezingPoint = 273.15f;   // K
        public const float LatentFusion = 334000f;    // J/kg, water

        public static readonly List<ThermalNode> All = new List<ThermalNode>();

        public string displayName = "Node";
        [Tooltip("Sensible heat capacity in J/K (mass x specific heat).")]
        public float heatCapacity = 1e6f;
        [Tooltip("Kelvin. 283 K = 10 C, a cold bunker.")]
        public float temperature = 283.15f;

        [Header("Phase change (water)")]
        [Tooltip("Mass of water that can freeze/melt, kg. 0 = no phase change.")]
        public float waterMassKg = 0f;
        [Range(0f, 1f)] public float iceFraction = 0f;

        [Header("Demon engine")]
        [Tooltip("Can the engine push heat into this node? (False once a pipe has burst.)")]
        public bool acceptsHeat = true;
        [Tooltip("Engine cannot push heat in above this temperature (stone: slow but safe). 0 = no cap.")]
        public float maxAcceptTemperature = 0f;
        [Tooltip("Engine cannot draw heat below this temperature.")]
        public float minDrawTemperature = 200f;

        [Header("Stack effect (vertical shafts)")]
        [Tooltip("Air the shaft is compared against (the room at its base). Null = not a shaft.")]
        public ThermalNode stackReference;
        [Tooltip("Height of the shaft in metres.")]
        public float stackHeight = 0f;

        /// <summary>
        /// Draught pressure at the base of a warm shaft: dP = rho_room * g * h * (1 - T_room / T_shaft).
        /// Positive when the shaft is warmer than the room (air rises). Pascals.
        /// </summary>
        public float StackPressure
        {
            get
            {
                if (stackReference == null || stackHeight <= 0f || temperature <= 0f) return 0f;
                float tRef = stackReference.temperature;
                float rho = 101325f / (287.05f * tRef);
                return rho * 9.81f * stackHeight * (1f - tRef / temperature);
            }
        }

        public bool HasWater => waterMassKg > 0f;
        // 95%: a crust that bears weight. (98% proved too fine a line; the room's warmth nibbles it back.)
        public bool IsFrozen => HasWater && iceFraction >= 0.95f;
        public float Celsius => temperature - FreezingPoint;

        public double Energy => (double)heatCapacity * temperature - (double)iceFraction * waterMassKg * LatentFusion;

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        /// <summary>Add (positive) or remove (negative) heat in joules, passing through the ice/water plateau.</summary>
        public void AddHeat(double joules)
        {
            if (heatCapacity <= 0f || joules == 0) return;
            double c = heatCapacity;
            double t = temperature;
            double q = joules;

            if (HasWater)
            {
                double latentTotal = (double)waterMassKg * LatentFusion;
                if (q < 0)
                {
                    // Cool liquid down to the freezing point first.
                    if (t > FreezingPoint)
                    {
                        double toFp = c * (t - FreezingPoint);
                        if (-q <= toFp) { temperature = (float)(t + q / c); return; }
                        q += toFp; t = FreezingPoint;
                    }
                    // Freeze while at the plateau.
                    if (t >= FreezingPoint - 1e-4 && iceFraction < 1f)
                    {
                        double canFreeze = (1.0 - iceFraction) * latentTotal;
                        if (-q <= canFreeze) { iceFraction = (float)(iceFraction + (-q) / latentTotal); temperature = FreezingPoint; return; }
                        q += canFreeze; iceFraction = 1f;
                    }
                }
                else
                {
                    // Warm ice up to the freezing point first.
                    if (t < FreezingPoint)
                    {
                        double toFp = c * (FreezingPoint - t);
                        if (q <= toFp) { temperature = (float)(t + q / c); return; }
                        q -= toFp; t = FreezingPoint;
                    }
                    // Melt while at the plateau.
                    if (t <= FreezingPoint + 1e-4 && iceFraction > 0f)
                    {
                        double canMelt = iceFraction * latentTotal;
                        if (q <= canMelt) { iceFraction = (float)(iceFraction - q / latentTotal); temperature = FreezingPoint; return; }
                        q -= canMelt; iceFraction = 0f;
                    }
                }
            }

            temperature = (float)(t + q / c);
        }

        /// <summary>Joules that could be pushed in before reaching maxAcceptTemperature (infinite if uncapped).</summary>
        public double Headroom()
        {
            if (!acceptsHeat) return 0;
            if (maxAcceptTemperature <= 0f) return double.PositiveInfinity;
            double h = (double)heatCapacity * (maxAcceptTemperature - temperature);
            if (HasWater && temperature <= FreezingPoint) h += (double)iceFraction * waterMassKg * LatentFusion;
            return System.Math.Max(0, h);
        }
    }
}
