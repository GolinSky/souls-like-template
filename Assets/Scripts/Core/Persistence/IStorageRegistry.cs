using System;

namespace SoulsLike.Core
{
    public interface IStorageRegistry
    {
        void SaveData<T>(string key, T data);
        void SaveData<T>(Enum key, T data);
        T GetData<T>(string key, T defaultValue = default);
        T GetData<T>(Enum key, T defaultValue = default);
        void DeleteData(string key);
        void DeleteData(Enum key);
    }
}
