using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

namespace SoulsLike.Editor.Tests.Architecture
{
    // Module direction test (refactor wave W0-a). Known violations live in DependencyExceptions.txt; the test fails on
    // a new violation and on a stale line, so the list only shrinks. Every run writes Logs/DependencyCheck:
    // summary.txt, DependencyExceptions.proposed.txt (the list as it is today) and types.csv (ownership map).
    public sealed class DependencyDirectionTests
    {
        private const string DATA_FOLDER = "Scripts/Editor/Tests/Architecture";
        private const string REPORT_FOLDER = "Logs/DependencyCheck";

        private ModuleMap _map;
        private List<DependencyViolation> _violations;
        private string[] _exceptions;

        [OneTimeSetUp]
        public void Analyze()
        {
            string dataFolder = Path.Combine(Application.dataPath, DATA_FOLDER);
            Dictionary<string, HashSet<string>> edges = CompiledAssemblyReader.ReadEdges();
            _map = new ModuleMap(Path.Combine(dataFolder, "DependencyModules.txt"),
                CompiledAssemblyReader.PRODUCTION_ASSEMBLIES, SourceTypeIndex.Build(Application.dataPath));
            _violations = DependencyRules.Check(edges, _map);
            _exceptions = File.ReadAllLines(Path.Combine(dataFolder, "DependencyExceptions.txt"))
                .Select(line => line.Split('#')[0].Trim())
                .Where(line => line.Length > 0)
                .ToArray();
            WriteReport(edges);
        }

        [Test]
        public void EveryProductionType_HasAModule()
        {
            Assert.That(_map.Errors, Is.Empty);
        }

        [Test]
        public void ProductionTypes_RespectModuleDirection()
        {
            string[] added = _violations.Where(violation => !_exceptions.Contains(violation.Key))
                .Select(violation => "new: " + violation.ToExceptionLine()).ToArray();
            string[] stale = _exceptions.Except(_violations.Select(violation => violation.Key))
                .Select(line => "stale: " + line).ToArray();

            Assert.That(_exceptions, Is.Unique);
            Assert.That(added.Concat(stale), Is.Empty,
                "New: fix the reference, the exception list only shrinks. Stale: delete the line, or rewrite it after " +
                $"a rename from {REPORT_FOLDER}/DependencyExceptions.proposed.txt.");
        }

        [Test]
        public void EdgeReader_FollowsGenericMethodArguments()
        {
            using Mono.Cecil.AssemblyDefinition assembly = CompiledAssemblyReader.Open(typeof(DependencyDirectionTests).Assembly);
            Mono.Cecil.TypeDefinition probe = assembly.MainModule.GetType(typeof(DependencyDirectionTests).FullName)
                .NestedTypes.Single(nested => nested.Name == nameof(GenericArgumentProbe));
            HashSet<string> targets = new();

            new TypeReferenceCollector(targets).AddTypeDefinition(probe);

            Assert.That(targets, Does.Contain(typeof(System.Text.RegularExpressions.Capture).FullName));
        }

        [Test]
        public void SourceScanner_FindsEveryTopLevelTypeInAFile()
        {
            const string SOURCE = @"
namespace A.B
{
    public class One { private string _s = ""}""; private char _c = '{'; class Nested { } string F(int x) => $""{x}}}""; }
    internal interface ITwo<T, U> where T : class { }
    public delegate void Three<T>(T value);
    enum Four { X }
}";
            Assert.That(SourceTypeScanner.ScanTopLevelTypes(SOURCE),
                Is.EqualTo(new[] { "A.B.One", "A.B.ITwo`2", "A.B.Three`1", "A.B.Four" }));
        }

        private void WriteReport(Dictionary<string, HashSet<string>> edges)
        {
            Directory.CreateDirectory(REPORT_FOLDER);
            File.WriteAllLines(Path.Combine(REPORT_FOLDER, "DependencyExceptions.proposed.txt"),
                _violations.Select(violation => violation.ToExceptionLine()));

            ProductionType[] project = _map.Types.Where(type => !type.IsExternal).ToArray();
            List<string> summary = new() { $"types: {project.Length}", $"violations: {_violations.Count}" };
            summary.AddRange(DependencyRules.ALL_RULES.Select(rule => $"{rule}: {_violations.Count(violation => violation.Rules.Contains(rule))}"));
            summary.AddRange(project.GroupBy(type => type.Module).OrderBy(group => group.Key, StringComparer.Ordinal)
                .Select(group => $"{group.Key}: {group.Count()}"));
            summary.AddRange(_map.Errors);
            File.WriteAllLines(Path.Combine(REPORT_FOLDER, "summary.txt"), summary);

            ILookup<string, string> usersByType = edges
                .Where(edge => _map.TryGet(edge.Key, out ProductionType user) && !user.IsExternal)
                .SelectMany(edge => edge.Value.Select(target => (target, user: edge.Key)))
                .ToLookup(pair => pair.target, pair => pair.user);
            File.WriteAllLines(Path.Combine(REPORT_FOLDER, "types.csv"), project
                .OrderBy(type => type.Module, StringComparer.Ordinal).ThenBy(type => type.FullName, StringComparer.Ordinal)
                .Select(type => $"{type.Module},{type.FullName},{type.FilePath},{string.Join(";", usersByType[type.FullName])}"));
        }

        // Names Capture only through a generic method argument.
        private static class GenericArgumentProbe
        {
            private static void Probe<T>()
            {
            }

            public static void Call()
            {
                Probe<System.Text.RegularExpressions.Capture>();
            }
        }
    }
}
