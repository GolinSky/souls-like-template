#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>
    /// Batch mode entry point for a closed project:
    /// <c>Unity -batchmode -quit -executeMethod SoulsLike.Editor.Automation.ProBuilder.ProBuilderBatch.BuildAndValidate
    /// -levelSpec &lt;json&gt; -levelScene &lt;scene&gt;</c>. A failure exits with code 1.
    /// </summary>
    public static class ProBuilderBatch
    {
        public static void BuildAndValidate()
        {
            string scene = GetArgument("-levelScene");
            PrototypeLevelSpec spec = PrototypeLevelSpec.Load(GetArgument("-levelSpec"));
            Log("build", new PrototypeLevelBuilder().Build(spec, scene, false));

            PrototypeValidationResult validation = new PrototypeLevelValidator().Validate(spec, scene);
            Log("validate", validation);
            List<PrototypeElementReport> elements = new PrototypeLevelInspector().Inspect(scene, string.Empty);
            Log("inspect", elements);
            if (!validation.Passed)
            {
                throw new InvalidOperationException($"VALIDATION_FAILED: {scene}");
            }
        }

        private static string GetArgument(string name)
        {
            string[] arguments = Environment.GetCommandLineArgs();
            return arguments[Array.IndexOf(arguments, name) + 1];
        }

        private static void Log(string operation, object result)
        {
            Debug.Log($"[ProBuilder {operation}] {JsonConvert.SerializeObject(result)}");
        }
    }
}
#endif
