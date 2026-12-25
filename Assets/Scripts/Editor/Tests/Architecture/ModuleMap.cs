using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ProjectModel = SoulsLike.Model.Model;

namespace SoulsLike.Editor.Tests.Architecture
{
    // Type -> target module, from DependencyModules.txt: the longest path line (folder or file) covering the file
    // that declares the type wins. Unmapped types and lines that cover no source file are errors.
    internal sealed class ModuleMap
    {
        private static readonly Regex LINE = new(@"^(\S+)\s*=\s*(\S+)$");
        private static readonly Regex MODULE = new(@"^(Core|Composition|Flow|(Gameplay|Ui|Platform)/[A-Za-z]+)$");

        private readonly Dictionary<string, ProductionType> _types = new(StringComparer.Ordinal);
        private readonly Dictionary<string, string> _moduleByPath = new(StringComparer.Ordinal);
        private readonly List<string> _errors = new();

        public ModuleMap(string mapPath, IEnumerable<Assembly> assemblies, Dictionary<string, string> fileByType)
        {
            ReadMapFile(mapPath, fileByType.Values);
            foreach (Type type in assemblies.SelectMany(assembly => assembly.GetTypes()))
            {
                if (!type.IsNested && !IsGenerated(type))
                    AddType(type, fileByType);
            }
        }

        public IReadOnlyList<string> Errors => _errors;
        public IEnumerable<ProductionType> Types => _types.Values;

        public bool TryGet(string fullName, out ProductionType type)
        {
            return _types.TryGetValue(fullName, out type);
        }

        private void ReadMapFile(string mapPath, ICollection<string> files)
        {
            foreach (string raw in File.ReadAllLines(mapPath))
            {
                string line = raw.Split('#')[0].Trim();
                if (line.Length == 0)
                    continue;

                Match match = LINE.Match(line);
                string path = SourceTypeIndex.PROJECT_FOLDER + match.Groups[1].Value;
                if (!match.Success || !MODULE.IsMatch(match.Groups[2].Value))
                    _errors.Add($"malformed line or unknown module: '{line}'");
                else if (!files.Any(file => Covers(path, file)))
                    _errors.Add($"no source file under '{line}'");
                else if (!_moduleByPath.TryAdd(path, match.Groups[2].Value))
                    _errors.Add($"duplicate path: '{line}'");
            }
        }

        private void AddType(Type type, Dictionary<string, string> fileByType)
        {
            if (!fileByType.TryGetValue(type.FullName, out string file))
            {
                _errors.Add($"unmapped type: {type.FullName} (no source file declares it)");
                return;
            }

            string module = ProductionType.EXTERNAL_MODULE;
            if (file.StartsWith(SourceTypeIndex.PROJECT_FOLDER, StringComparison.Ordinal))
            {
                string path = _moduleByPath.Keys.Where(key => Covers(key, file)).OrderBy(key => key.Length).LastOrDefault();
                if (path == null)
                {
                    _errors.Add($"unmapped type: {type.FullName} ({file})");
                    return;
                }

                module = _moduleByPath[path];
            }

            _types.Add(type.FullName, new ProductionType(type.FullName, file, module, typeof(ProjectModel).IsAssignableFrom(type)));
        }

        private static bool Covers(string path, string file)
        {
            return file == path || file.StartsWith(path + "/", StringComparison.Ordinal);
        }

        private static bool IsGenerated(Type type)
        {
            return type.IsDefined(typeof(CompilerGeneratedAttribute), false)
                   || type.Name.StartsWith("<", StringComparison.Ordinal)
                   || type.Name.StartsWith("$", StringComparison.Ordinal)
                   || type.Name.StartsWith("__", StringComparison.Ordinal)
                   || type.Name.StartsWith("UnitySourceGenerated", StringComparison.Ordinal);
        }
    }
}
