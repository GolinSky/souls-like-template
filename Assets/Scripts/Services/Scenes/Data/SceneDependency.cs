using System;
using UnityEngine;

namespace SoulsLike.Platform.Scenes
{
    [Serializable]
    public struct SceneDependency
    {
        [field: SerializeField] public SceneReference[] Dependencies { get; private set; }
    }
}