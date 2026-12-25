namespace SoulsLike.Platform.Scenes;
public sealed class SceneReference(string path)
{
    public string ScenePath => path;
    public bool IsEmpty => string.IsNullOrEmpty(path);
}
