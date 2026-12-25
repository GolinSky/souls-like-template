namespace SoulsLike.Core
{
    public interface ISaveService
    {
        bool Exists(string fileName);
        void Save<T>(string fileName, T data);
        T Load<T>(string fileName);
        void Delete(string fileName);
        void DeleteAll();
    }
}
