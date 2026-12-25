using SoulsLike.Platform.Scenes;
using UnityEngine;

namespace SoulsLike.Gameplay.World
{
    public class CharacterSpawnData
    {
        public bool ResumesAtGrace { get; set; }
        public bool HasCurrentPosition { get; set; }
        public SceneType CurrentScene { get; set; } = SceneType.Workshop;
        public Vector3 CurrentPosition { get; set; }
        public GraceId LastGraceId { get; set; } = GraceId.WorkshopGrace01;
    }
}
