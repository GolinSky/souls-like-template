#if UNITY_EDITOR
using System;
using System.Collections.Generic;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>An expected refusal or failure of a prototype level operation, with a stable code.</summary>
    public sealed class PrototypeLevelException : Exception
    {
        public const string SPEC_INVALID = "SPEC_INVALID";
        public const string TARGET_OUT_OF_SCOPE = "TARGET_OUT_OF_SCOPE";
        public const string BLOCKED_DIRTY_SCENE = "BLOCKED_DIRTY_SCENE";
        public const string MANUAL_EDIT_CONFLICT = "MANUAL_EDIT_CONFLICT";
        public const string ELEMENT_NOT_FOUND = "ELEMENT_NOT_FOUND";
        public const string SAVE_FAILED = "SAVE_FAILED";

        public string Code { get; }
        public IReadOnlyList<string> Details { get; }

        public PrototypeLevelException(string code, params string[] details)
            : base($"{code}: {string.Join("; ", details)}")
        {
            Code = code;
            Details = details;
        }
    }
}
#endif
