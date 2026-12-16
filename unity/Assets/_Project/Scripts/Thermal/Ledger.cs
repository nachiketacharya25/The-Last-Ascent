using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace FourthBoon
{
    /// <summary>
    /// CHITRAGUPT's ledger: every scar and every boon, saved to one slot. There is no reload;
    /// what is written stays written. Erase only via "The Last Ascent > Erase Ledger (New Ascent)".
    /// </summary>
    public static class Ledger
    {
        [Serializable]
        class Data
        {
            public List<string> scars = new List<string>();
            public List<string> scarNotes = new List<string>();
            public int boons;
            public List<string> pages = new List<string>();
            // The world as it was left: no quitting your way out of a hot room.
            public List<NodeState> nodes = new List<NodeState>();
            public double engineStored;
            public bool hasPosition;
            public Vector3 position;
            public float yaw;
            // Progress that latches (doors opened, ash cleared), the scene to continue in, and the ending chosen.
            public List<string> flags = new List<string>();
            public string scene = "";
            public string ending = "";
        }

        public static bool HasFlag(string id) => D.flags.Contains(id);
        public static void SetFlag(string id) { if (HasFlag(id)) return; D.flags.Add(id); Save(); }
        public static string Scene => D.scene;
        public static string Ending => D.ending;
        public static bool HasJourney => !string.IsNullOrEmpty(D.scene);

        /// <summary>Entering a new stanza: the last stanza's world state no longer applies.</summary>
        public static void EnterScene(string scene)
        {
            if (D.scene == scene) return;
            D.scene = scene;
            D.nodes.Clear();
            D.engineStored = 0;
            D.hasPosition = false;
            Save(notify: false);
        }

        public static void SetEnding(string ending) { D.ending = ending; Save(); }

        [Serializable]
        public class NodeState
        {
            public string id;
            public float temperature, iceFraction;
            public bool acceptsHeat;
        }

        public static IReadOnlyList<NodeState> Nodes => D.nodes;
        public static double EngineStored => D.engineStored;
        public static bool HasPosition => D.hasPosition;
        public static Vector3 Position => D.position;
        public static float Yaw => D.yaw;

        public static void SaveWorld(List<NodeState> nodes, double engineStored, Vector3 position, float yaw)
        {
            D.nodes = nodes;
            D.engineStored = engineStored;
            D.hasPosition = true;
            D.position = position;
            D.yaw = yaw;
            Save(notify: false);
        }

        static Data _data;
        public static event Action Changed;

        public static string SavePath => Path.Combine(Application.persistentDataPath, "ledger.json");

        static Data D
        {
            get
            {
                if (_data != null) return _data;
                try { _data = File.Exists(SavePath) ? JsonUtility.FromJson<Data>(File.ReadAllText(SavePath)) : null; }
                catch (Exception e) { Debug.LogWarning($"Ledger unreadable, starting fresh: {e.Message}"); }
                return _data ??= new Data();
            }
        }

        public static bool HasScar(string id) => D.scars.Contains(id);
        public static int Boons => D.boons;
        public static IReadOnlyList<string> ScarNotes => D.scarNotes;
        public static IReadOnlyList<string> Pages => D.pages;

        public static void RecordScar(string id, string note)
        {
            if (HasScar(id)) return;
            D.scars.Add(id);
            D.scarNotes.Add(note);
            Save();
        }

        public static void GrantBoon(int number, string page)
        {
            if (D.boons >= number) return;
            D.boons = number;
            if (!string.IsNullOrEmpty(page)) D.pages.Add(page);
            Save();
        }

        static void Save(bool notify = true)
        {
            try
            {
                // Write-then-rename so a crash mid-save never corrupts the only slot.
                string tmp = SavePath + ".tmp";
                File.WriteAllText(tmp, JsonUtility.ToJson(D, true));
                if (File.Exists(SavePath)) File.Delete(SavePath);
                File.Move(tmp, SavePath);
            }
            catch (Exception e) { Debug.LogError($"Ledger could not be written: {e.Message}"); }
            if (notify) Changed?.Invoke();
        }

        public static void Erase()
        {
            _data = new Data();
            if (File.Exists(SavePath)) File.Delete(SavePath);
            Changed?.Invoke();
        }
    }
}
