#if UNITY_EDITOR
using System;
using Unity.Pipeline.Commands;
using UnityEditor.PackageManager;
using UnityEngine.ProBuilder;
using UnityEngine.Rendering;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>The <c>unity command probuilder ...</c> surface over the prototype level builder.</summary>
    public static class ProBuilderCommands
    {
        private const string GROUP = "probuilder";

        [CliCommand(GROUP, "status", "Reports the ProBuilder package and what the level builder supports.",
            Effect = CommandEffect.ReadOnly)]
        public static ExitCode Status(CommandContext cmd)
        {
            cmd.Result.Write(new
            {
                PackageVersion = PackageInfo.FindForAssembly(typeof(ProBuilderMesh).Assembly).version,
                RenderPipeline = GraphicsSettings.currentRenderPipeline.renderPipelineShaderTag,
                SchemaVersion = PrototypeLevelSpec.SCHEMA_VERSION,
                Kinds = Enum.GetNames(typeof(PrototypeElementKind)),
                SceneFolder = PrototypeLevelScene.SCENE_FOLDER,
                MetadataFolder = PrototypeLevelScene.METADATA_FOLDER
            });
            return ExitCode.Success;
        }

        [CliCommand(GROUP, "build", "Builds or updates an owned prototype scene from a level spec.",
            Effect = CommandEffect.Destructive)]
        public static ExitCode Build(
            CommandContext cmd,
            [CliArg("spec", "Path of the level spec JSON", Required = true)] string spec,
            [CliArg("scene", "Scene path inside Assets/Prototypes/ProBuilder/Scenes", Required = true)] string scene,
            [CliArg("preview", "Report the changes without writing anything")] bool preview = false)
        {
            return Run(cmd, () =>
            {
                cmd.Result.Write(new PrototypeLevelBuilder().Build(PrototypeLevelSpec.Load(spec), scene, preview));
                return ExitCode.Success;
            });
        }

        [CliCommand(GROUP, "inspect", "Reports generated elements: transform, bounds, mesh, materials, collider.",
            Effect = CommandEffect.ReadOnly)]
        public static ExitCode Inspect(
            CommandContext cmd,
            [CliArg("scene", "Generated scene path", Required = true)] string scene,
            [CliArg("element", "One element ID; all elements when omitted")] string element = "")
        {
            return Run(cmd, () =>
            {
                foreach (PrototypeElementReport report in new PrototypeLevelInspector().Inspect(scene, element))
                {
                    cmd.Result.WriteRecord(report);
                }

                return ExitCode.Success;
            });
        }

        [CliCommand(GROUP, "validate", "Checks a generated scene against its level spec without changing it.",
            Effect = CommandEffect.ReadOnly)]
        public static ExitCode Validate(
            CommandContext cmd,
            [CliArg("spec", "Path of the level spec JSON", Required = true)] string spec,
            [CliArg("scene", "Generated scene path", Required = true)] string scene)
        {
            return Run(cmd, () =>
            {
                PrototypeValidationResult result =
                    new PrototypeLevelValidator().Validate(PrototypeLevelSpec.Load(spec), scene);
                cmd.Result.Write(result);
                if (!result.Passed)
                {
                    cmd.Log.Error("VALIDATION_FAILED: see the failed checks in the result.");
                }

                return result.Passed ? ExitCode.Success : ExitCode.Failed;
            });
        }

        private static ExitCode Run(CommandContext cmd, Func<ExitCode> operation)
        {
            try
            {
                return operation();
            }
            catch (PrototypeLevelException exception)
            {
                // An expected refusal: reported with its code instead of a stack trace.
                cmd.Result.Write(new { exception.Code, exception.Details });
                cmd.Log.Error(exception.Message);
                return ExitCode.Failed;
            }
        }
    }
}
#endif
