#if UNITY_EDITOR
using System.Globalization;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.ProBuilder;

namespace SoulsLike.Editor.Automation.ProBuilder
{
    /// <summary>
    /// Hashes what a person can edit on an element: hierarchy, transforms, components, topology,
    /// materials and colliders. The same content gives the same hash after a reload.
    /// </summary>
    public sealed class PrototypeContentHasher
    {
        private readonly StringBuilder _content = new();

        public string Compute(GameObject element)
        {
            _content.Clear();
            if (element.transform.parent != null)
            {
                AppendTransform(element.transform.parent);
            }

            AppendHierarchy(element.transform);
            return Hash128.Compute(_content.ToString()).ToString();
        }

        private void AppendHierarchy(Transform transform)
        {
            GameObject gameObject = transform.gameObject;
            _content.Append('{').Append(gameObject.name).Append('|').Append(gameObject.activeSelf)
                .Append('|').Append(gameObject.layer).Append('|')
                .Append((int)GameObjectUtility.GetStaticEditorFlags(gameObject));
            AppendTransform(transform);
            foreach (Component component in gameObject.GetComponents<Component>())
            {
                AppendComponent(component);
            }

            foreach (Transform child in transform)
            {
                AppendHierarchy(child);
            }

            _content.Append('}');
        }

        private void AppendTransform(Transform transform)
        {
            Append(transform.localPosition);
            Quaternion rotation = transform.localRotation;
            Append(rotation.x);
            Append(rotation.y);
            Append(rotation.z);
            Append(rotation.w);
            Append(transform.localScale);
        }

        private void AppendComponent(Component component)
        {
            if (component == null)
            {
                _content.Append("|missing script");
                return;
            }

            _content.Append('|').Append(component.GetType().FullName);
            switch (component)
            {
                case ProBuilderMesh mesh:
                    AppendTopology(mesh);
                    break;
                case MeshRenderer renderer:
                    _content.Append(renderer.enabled);
                    foreach (Material material in renderer.sharedMaterials)
                    {
                        _content.Append(AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(material))).Append(',');
                    }

                    break;
                case MeshCollider collider:
                    _content.Append(collider.enabled).Append(collider.isTrigger).Append(collider.convex)
                        .Append(collider.sharedMesh == collider.GetComponent<MeshFilter>().sharedMesh);
                    break;
            }
        }

        private void AppendTopology(ProBuilderMesh mesh)
        {
            foreach (Vector3 position in mesh.positions)
            {
                Append(position);
            }

            foreach (Face face in mesh.faces)
            {
                _content.Append('/').Append(face.submeshIndex).Append(':').AppendJoin(',', face.indexes);
            }
        }

        private void Append(Vector3 value)
        {
            Append(value.x);
            Append(value.y);
            Append(value.z);
        }

        private void Append(float value)
        {
            _content.Append(value.ToString("R", CultureInfo.InvariantCulture)).Append(',');
        }
    }
}
#endif
