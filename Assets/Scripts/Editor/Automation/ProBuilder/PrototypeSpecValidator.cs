#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>Checks an external spec before anything is opened or written.</summary>
    public sealed class PrototypeSpecValidator
    {
        private const int MAX_ELEMENTS = 256;
        private const int MAX_STEPS = 64;
        private const string ID_PATTERN = "^[a-z0-9]+(-[a-z0-9]+)*$";

        private readonly List<string> _errors = new();

        public void Validate(PrototypeLevelSpec spec)
        {
            _errors.Clear();
            Require(spec.SchemaVersion == PrototypeLevelSpec.SCHEMA_VERSION,
                $"schemaVersion must be {PrototypeLevelSpec.SCHEMA_VERSION}");
            Require(Regex.IsMatch(spec.SpecId, ID_PATTERN), $"specId '{spec.SpecId}' must be kebab-case");
            Require(spec.Elements.Length is > 0 and <= MAX_ELEMENTS, $"elements must hold 1 to {MAX_ELEMENTS} entries");
            RequireUnique(spec.Elements.Select(element => element.ElementId), "elementId");
            RequireUnique(spec.Materials.Select(material => material.Role), "material role");

            foreach (PrototypeMaterialSpec material in spec.Materials)
            {
                ValidateMaterial(material);
            }

            HashSet<string> roles = spec.Materials.Select(material => material.Role).ToHashSet();
            foreach (PrototypeElementSpec element in spec.Elements)
            {
                ValidateElement(element, roles);
            }

            ValidateRoute(spec);
            if (_errors.Count > 0)
            {
                throw new PrototypeLevelException(PrototypeLevelException.SPEC_INVALID, _errors.ToArray());
            }
        }

        private void ValidateMaterial(PrototypeMaterialSpec material)
        {
            var asset = AssetDatabase.LoadAssetAtPath<Material>(material.Path);
            if (asset == null)
            {
                _errors.Add($"material role '{material.Role}': no material at '{material.Path}'");
                return;
            }

            string pipeline = GraphicsSettings.currentRenderPipeline.renderPipelineShaderTag;
            Shader shader = asset.shader;
            bool supportsPipeline = Enumerable.Range(0, shader.subshaderCount).Any(index =>
                shader.FindSubshaderTagValue(index, new ShaderTagId("RenderPipeline")).name == pipeline);
            Require(supportsPipeline, $"material role '{material.Role}': shader '{shader.name}' does not target {pipeline}");
        }

        private void ValidateElement(PrototypeElementSpec element, HashSet<string> roles)
        {
            string id = element.ElementId;
            Vector3 position = element.Position;
            Vector3 size = element.Dimensions;
            Require(Regex.IsMatch(id, ID_PATTERN), $"elementId '{id}' must be kebab-case");
            Require(float.IsFinite(position.x + position.y + position.z + element.YawDegrees),
                $"'{id}': position and yawDegrees must be finite");
            if (!element.HasGeometry)
            {
                return;
            }

            Require(size.x > 0f && size.y > 0f && size.z > 0f && float.IsFinite(size.x + size.y + size.z),
                $"'{id}': dimensions must be positive");
            Require(roles.Contains(element.MaterialRole), $"'{id}': unknown materialRole '{element.MaterialRole}'");
            if (element.Kind == PrototypeElementKind.Doorway)
            {
                Require(element.OpeningWidth > 0f && element.OpeningWidth < size.x
                    && element.OpeningHeight > 0f && element.OpeningHeight < size.y,
                    $"'{id}': the opening must be smaller than the doorway");
            }

            if (element.Kind == PrototypeElementKind.Stairs)
            {
                Require(element.StepCount is > 0 and <= MAX_STEPS, $"'{id}': stepCount must be 1 to {MAX_STEPS}");
            }
        }

        private void ValidateRoute(PrototypeLevelSpec spec)
        {
            HashSet<string> ids = spec.Elements.Select(element => element.ElementId).ToHashSet();
            IEnumerable<string> references = spec.Connections
                .SelectMany(connection => new[] { connection.From, connection.To })
                .Append(spec.EntryId)
                .Append(spec.ExitId)
                .Distinct();
            foreach (string reference in references)
            {
                Require(ids.Contains(reference), $"route refers to unknown element '{reference}'");
            }
        }

        private void RequireUnique(IEnumerable<string> values, string label)
        {
            foreach (IGrouping<string, string> group in values.GroupBy(value => value))
            {
                Require(group.Count() == 1, $"duplicate {label} '{group.Key}'");
            }
        }

        private void Require(bool condition, string error)
        {
            if (!condition)
            {
                _errors.Add(error);
            }
        }
    }
}
#endif
