using UnityEditor;

namespace SoulsLike.Editor
{
    /// <summary>Creates project asset folders for Editor tools.</summary>
    internal static class AssetFolders
    {
        internal static void Ensure(string path)
        {
            string[] segments = path.Split('/');
            string current = segments[0];
            for (int index = 1; index < segments.Length; index++)
            {
                string next = current + "/" + segments[index];
                if (!AssetDatabase.IsValidFolder(next))
                {
                    AssetDatabase.CreateFolder(current, segments[index]);
                }

                current = next;
            }
        }
    }
}
