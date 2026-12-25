#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.ProBuilder;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>
    /// Creates the editable mesh parts of an element. Every part owns a non-convex MeshCollider,
    /// which ProBuilder keeps in step with later mesh edits.
    /// </summary>
    public sealed class PrototypeGeometry
    {
        public void Build(PrototypeElementSpec spec, Material material, Transform element)
        {
            Vector3 size = spec.Dimensions;
            switch (spec.Kind)
            {
                case PrototypeElementKind.Floor:
                case PrototypeElementKind.Platform:
                case PrototypeElementKind.Wall:
                    AddBox("mesh", Vector3.zero, size, material, element);
                    break;
                case PrototypeElementKind.Doorway:
                    BuildDoorway(spec, material, element);
                    break;
                case PrototypeElementKind.Stairs:
                    ProBuilderMesh stairs = ShapeGenerator.GenerateStair(
                        PivotLocation.Center, size, spec.StepCount, true);
                    AddPart(stairs, "mesh", new Vector3(0f, size.y / 2f, 0f), material, element);
                    break;
                case PrototypeElementKind.Ramp:
                    AddPart(CreateWedge(size), "mesh", Vector3.zero, material, element);
                    break;
            }
        }

        private static void BuildDoorway(PrototypeElementSpec spec, Material material, Transform element)
        {
            Vector3 size = spec.Dimensions;
            float jambWidth = (size.x - spec.OpeningWidth) / 2f;
            float jambOffset = (spec.OpeningWidth + jambWidth) / 2f;
            var jamb = new Vector3(jambWidth, size.y, size.z);
            var lintel = new Vector3(spec.OpeningWidth, size.y - spec.OpeningHeight, size.z);
            AddBox("jamb-left", new Vector3(-jambOffset, 0f, 0f), jamb, material, element);
            AddBox("jamb-right", new Vector3(jambOffset, 0f, 0f), jamb, material, element);
            AddBox("lintel", new Vector3(0f, spec.OpeningHeight, 0f), lintel, material, element);
        }

        private static void AddBox(string name, Vector3 bottomCentre, Vector3 size, Material material, Transform element)
        {
            ProBuilderMesh box = ShapeGenerator.GenerateCube(PivotLocation.Center, size);
            AddPart(box, name, bottomCentre + new Vector3(0f, size.y / 2f, 0f), material, element);
        }

        private static void AddPart(
            ProBuilderMesh part, string name, Vector3 localPosition, Material material, Transform element)
        {
            part.name = name;
            part.transform.SetParent(element, false);
            part.transform.localPosition = localPosition;
            part.GetComponent<MeshRenderer>().sharedMaterial = material;
            part.gameObject.AddComponent<MeshCollider>();
            part.ToMesh();
            part.Refresh();
        }

        // Bottom-centre origin, rising along +Z. ProBuilder's own prism has its ridge in the middle.
        private static ProBuilderMesh CreateWedge(Vector3 size)
        {
            float x = size.x / 2f;
            float z = size.z / 2f;
            var lowLeft = new Vector3(-x, 0f, -z);
            var lowRight = new Vector3(x, 0f, -z);
            var backLeft = new Vector3(-x, 0f, z);
            var backRight = new Vector3(x, 0f, z);
            var topLeft = new Vector3(-x, size.y, z);
            var topRight = new Vector3(x, size.y, z);
            var positions = new[]
            {
                lowLeft, topLeft, topRight, lowRight,
                backLeft, backRight, topRight, topLeft,
                lowLeft, lowRight, backRight, backLeft,
                lowLeft, backLeft, topLeft,
                lowRight, topRight, backRight
            };
            var faces = new[]
            {
                new Face(new[] { 0, 1, 2, 0, 2, 3 }),
                new Face(new[] { 4, 5, 6, 4, 6, 7 }),
                new Face(new[] { 8, 9, 10, 8, 10, 11 }),
                new Face(new[] { 12, 13, 14 }),
                new Face(new[] { 15, 16, 17 })
            };
            return ProBuilderMesh.Create(positions, faces);
        }
    }
}
#endif
