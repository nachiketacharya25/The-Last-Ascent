using System;
using UnityEditor;
using UnityEngine;

namespace FourthBoon.EditorTools
{
    public static class FourthBoonTools
    {
        [MenuItem("The Fourth Boon/Erase Ledger (New Ascent)", priority = 20)]
        public static void EraseLedger()
        {
            if (!EditorUtility.DisplayDialog("Erase the ledger?",
                "Every scar and boon is forgotten. This is the only way to undo a scar.", "Erase", "Keep")) return;
            Ledger.Erase();
            Debug.Log("[The Fourth Boon] Ledger erased: " + Ledger.SavePath);
        }

        /// <summary>
        /// Checks the thermodynamics the whole game rests on. Menu item, or batch:
        /// -executeMethod FourthBoon.EditorTools.FourthBoonTools.SelfCheck
        /// </summary>
        [MenuItem("The Fourth Boon/Run Thermal Self-Check", priority = 40)]
        public static void SelfCheck()
        {
            if (EditorApplication.isPlaying)
            {
                Debug.LogWarning("[The Fourth Boon] Stop Play mode before running the thermal self-check.");
                return;
            }
            var savedNodes = new System.Collections.Generic.List<ThermalNode>(ThermalNode.All);
            var savedLinks = new System.Collections.Generic.List<ThermalLink>(ThermalLink.All);
            var temp = new GameObject("_selfcheck") { hideFlags = HideFlags.HideAndDontSave };
            int checks = 0;
            try
            {
                // 1 kg of water at 1 C: cooling 1 K costs 4186 J, then freezing costs 334 kJ.
                var w = temp.AddComponent<ThermalNode>();
                w.heatCapacity = 4186f; w.temperature = 274.15f; w.waterMassKg = 1f;
                double e0 = w.Energy;
                w.AddHeat(-4186);
                Expect(Mathf.Abs(w.temperature - 273.15f) < 1e-3f && w.iceFraction < 1e-6f, "cools to 0 C before freezing", ref checks);
                w.AddHeat(-167000);
                Expect(Mathf.Abs(w.iceFraction - 0.5f) < 1e-4f && Mathf.Abs(w.temperature - 273.15f) < 1e-3f, "half frozen on the plateau", ref checks);
                w.AddHeat(-167000 - 4186);
                Expect(w.IsFrozen && Mathf.Abs(w.temperature - 272.15f) < 1e-3f, "fully frozen, then cools below 0 C", ref checks);
                w.AddHeat(4186 + 334000 + 4186);
                Expect(w.iceFraction < 1e-6f && Mathf.Abs(w.temperature - 274.15f) < 1e-3f, "melting is the exact reverse", ref checks);
                Expect(Math.Abs(w.Energy - e0) < 1.0, "energy bookkeeping matches after a full cycle", ref checks);

                // Two bodies exchanging heat: total energy conserved, temperatures converge, no overshoot.
                var hot = new GameObject("_hot") { hideFlags = HideFlags.HideAndDontSave }.AddComponent<ThermalNode>();
                var cold = new GameObject("_cold") { hideFlags = HideFlags.HideAndDontSave }.AddComponent<ThermalNode>();
                hot.heatCapacity = 1e6f; hot.temperature = 400f;
                cold.heatCapacity = 3e6f; cold.temperature = 280f;
                var link = hot.gameObject.AddComponent<ThermalLink>();
                link.a = hot; link.b = cold; link.conductance = 5e5f; // stiff: forces substeps
                ThermalNode.All.Clear(); ThermalLink.All.Clear();
                ThermalNode.All.Add(hot); ThermalNode.All.Add(cold); ThermalLink.All.Add(link);
                double before = ThermalNetwork.TotalEnergy();
                for (int i = 0; i < 500; i++) ThermalNetwork.Step(0.02f);
                double after = ThermalNetwork.TotalEnergy();
                Expect(Math.Abs(after - before) / before < 1e-6, "conduction conserves energy", ref checks);
                float equilibrium = (1e6f * 400f + 3e6f * 280f) / 4e6f; // 310 K
                Expect(Mathf.Abs(hot.temperature - equilibrium) < 0.5f && Mathf.Abs(cold.temperature - equilibrium) < 0.5f, "converges to 310 K", ref checks);
                Expect(hot.temperature >= cold.temperature - 1e-3f, "no oscillation past equilibrium", ref checks);
                ThermalNode.All.Clear(); ThermalLink.All.Clear();
                UnityEngine.Object.DestroyImmediate(hot.gameObject);
                UnityEngine.Object.DestroyImmediate(cold.gameObject);

                // Carnot: pulling heat out of 0 C water and rejecting it at 330 K costs ~20.8% extra work.
                double ratio = 330.0 / 273.15 - 1.0;
                Expect(Math.Abs(ratio - 0.2081) < 1e-3, "Carnot cost at 0 C is ~20.8%", ref checks);

                Debug.Log($"[The Fourth Boon] Thermal self-check passed ({checks} checks).");
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(temp);
                ThermalNode.All.Clear(); ThermalNode.All.AddRange(savedNodes);
                ThermalLink.All.Clear(); ThermalLink.All.AddRange(savedLinks);
            }
        }

        static void Expect(bool ok, string what, ref int checks)
        {
            if (!ok) throw new Exception("Thermal self-check FAILED: " + what);
            checks++;
        }
    }
}
