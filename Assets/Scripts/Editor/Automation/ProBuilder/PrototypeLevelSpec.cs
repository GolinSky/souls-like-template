#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>Versioned description of a prototype level, read from JSON.</summary>
    [Serializable]
    public sealed class PrototypeLevelSpec
    {
        public const int SCHEMA_VERSION = 1;

        [JsonProperty(Required = Required.Always)] public int SchemaVersion;
        [JsonProperty(Required = Required.Always)] public string SpecId;
        [JsonProperty(Required = Required.Always)] public PrototypeMaterialSpec[] Materials;
        [JsonProperty(Required = Required.Always)] public string EntryId;
        [JsonProperty(Required = Required.Always)] public string ExitId;
        [JsonProperty(Required = Required.Always)] public PrototypeConnectionSpec[] Connections;
        [JsonProperty(Required = Required.Always)] public PrototypeElementSpec[] Elements;

        public static PrototypeLevelSpec Load(string path)
        {
            if (!File.Exists(path))
            {
                throw new PrototypeLevelException(PrototypeLevelException.SPEC_INVALID, $"No spec file at '{path}'.");
            }

            return Parse(File.ReadAllText(path));
        }

        public static PrototypeLevelSpec Parse(string json)
        {
            var settings = new JsonSerializerSettings { MissingMemberHandling = MissingMemberHandling.Error };
            try
            {
                return JsonConvert.DeserializeObject<PrototypeLevelSpec>(json, settings);
            }
            catch (JsonException exception)
            {
                // Not ignored: malformed input is reported to the caller as an invalid spec.
                throw new PrototypeLevelException(PrototypeLevelException.SPEC_INVALID, exception.Message);
            }
        }

        public Material LoadMaterial(PrototypeElementSpec element)
        {
            return AssetDatabase.LoadAssetAtPath<Material>(MaterialPath(element));
        }

        /// <summary>Changes whenever the element would be built differently.</summary>
        public string ComputeHash(PrototypeElementSpec element)
        {
            string material = element.HasGeometry ? MaterialPath(element) : string.Empty;
            return Hash128.Compute(JsonUtility.ToJson(element) + material).ToString();
        }

        private string MaterialPath(PrototypeElementSpec element)
        {
            return Materials.Single(material => material.Role == element.MaterialRole).Path;
        }
    }
}
#endif
