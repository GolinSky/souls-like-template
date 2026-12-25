using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SoulsLike.Editor.Tests.Architecture
{
    // Full type name -> declaring file, relative to Assets ('/' separators), for the sources that compile into the
    // checked assemblies: everything outside Editor folders and foreign .asmdef folders. Project code is
    // Assets/Scripts; the rest of Assembly-CSharp is third-party.
    internal static class SourceTypeIndex
    {
        public const string PROJECT_FOLDER = "Scripts/";

        private static readonly string[] PROJECT_ASMDEFS =
        {
            "SoulsLike.Core.asmdef",
            "SoulsLike.Platform.asmdef",
            "SoulsLike.Gameplay.asmdef",
            "SoulsLike.Ui.asmdef",
            "SoulsLike.Flow.asmdef",
            "SoulsLike.Composition.asmdef",
            "SoulsLike.Character.Runtime.asmdef"
        };

        public static Dictionary<string, string> Build(string assetsPath)
        {
            Dictionary<string, string> fileByType = new(StringComparer.Ordinal);
            ScanFolder(assetsPath, assetsPath, fileByType);
            return fileByType;
        }

        private static void ScanFolder(string assetsPath, string folder, Dictionary<string, string> fileByType)
        {
            string name = Path.GetFileName(folder);
            bool isForeignAssembly = Directory.EnumerateFiles(folder, "*.asm?ef")
                .Any(file => !PROJECT_ASMDEFS.Contains(Path.GetFileName(file)));
            if (name == "Editor" || isForeignAssembly)
                return;

            foreach (string file in Directory.EnumerateFiles(folder, "*.cs"))
            {
                string relative = file.Substring(assetsPath.Length + 1).Replace('\\', '/');
                foreach (string type in SourceTypeScanner.ScanTopLevelTypes(File.ReadAllText(file)))
                    fileByType.TryAdd(type, relative); // a partial type keeps its first file
            }

            foreach (string child in Directory.EnumerateDirectories(folder))
                ScanFolder(assetsPath, child, fileByType);
        }
    }
}
