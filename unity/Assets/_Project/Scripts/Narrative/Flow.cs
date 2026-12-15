using UnityEngine.SceneManagement;

namespace FourthBoon
{
    /// <summary>The order of the ascent. Scene names must match the files in Assets/_Project/Scenes.</summary>
    public static class Flow
    {
        public const string Title = "Title";
        public static readonly string[] Order = { Title, "Stanza1_Hima", "Stanza2_Lauha", "Stanza3_Vayu", "Surface" };

        public static void Load(string scene) => SceneManager.LoadScene(scene);

        public static void Next()
        {
            string current = SceneManager.GetActiveScene().name;
            int i = System.Array.IndexOf(Order, current);
            Load(i >= 0 && i + 1 < Order.Length ? Order[i + 1] : Title);
        }
    }
}
