namespace SoulsLike.Gameplay.Characters
{
    /// <summary>Owns the local binding that submits intent to one actor runtime.</summary>
    public interface IPlayerSession
    {
        PlayerSessionSnapshot Snapshot { get; }
        void Submit(in CharacterInputFrame input);
        void ClearInput();
    }
}
