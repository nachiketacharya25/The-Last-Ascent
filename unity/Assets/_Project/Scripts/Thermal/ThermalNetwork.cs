using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// Steps heat flow across every ThermalLink. Explicit Euler with automatic substeps so it never
    /// oscillates; each transfer is applied symmetrically, so total energy is conserved exactly.
    /// </summary>
    public class ThermalNetwork : MonoBehaviour
    {
        [Tooltip("Speeds up or slows down the world's heat flow. 1 = real time.")]
        public float timeScale = 1f;
        const int MaxSubsteps = 64;

        void FixedUpdate() => Step(Time.fixedDeltaTime * timeScale);

        public static void Step(float dt)
        {
            var links = ThermalLink.All;
            if (dt <= 0f || links.Count == 0) return;

            // Stability: for each link G*dt*(1/Ca + 1/Cb) must stay below ~0.5.
            double worst = 0;
            for (int i = 0; i < links.Count; i++)
            {
                var l = links[i];
                if (!Valid(l)) continue;
                double k = l.conductance * dt * (1.0 / l.a.heatCapacity + 1.0 / l.b.heatCapacity);
                if (k > worst) worst = k;
            }
            int n = Mathf.Clamp(Mathf.CeilToInt((float)(worst / 0.5)), 1, MaxSubsteps);
            double h = dt / (double)n;

            for (int s = 0; s < n; s++)
            {
                for (int i = 0; i < links.Count; i++)
                {
                    var l = links[i];
                    if (!Valid(l)) continue;
                    double q = l.conductance * (l.a.temperature - l.b.temperature) * h;
                    l.a.AddHeat(-q);
                    l.b.AddHeat(q);
                }
            }
        }

        static bool Valid(ThermalLink l) =>
            l != null && l.a != null && l.b != null && l.a.heatCapacity > 0f && l.b.heatCapacity > 0f;

        public static double TotalEnergy()
        {
            double e = 0;
            foreach (var n in ThermalNode.All) e += n.Energy;
            return e;
        }
    }
}
