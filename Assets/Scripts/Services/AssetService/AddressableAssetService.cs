using UnityEngine;
using UnityEngine.AddressableAssets;

namespace SoulsLike.Services.Repository
{
    public interface IAssetService
    {
        TSource Load<TSource>(string key) where TSource : Object;
        GameObject LoadPrefab(string key);
    
    }
    
    public class AddressableAssetService:IAssetService
    {
        public TSource Load<TSource>(string key) where TSource : Object
        {
            TSource asset = Addressables.LoadAssetAsync<TSource>(key).WaitForCompletion();
            if (asset == null)
            {
                throw new System.InvalidOperationException($"Addressable asset for key '{key}' was not found.");
            }

            return asset;
        }

        public GameObject LoadPrefab(string key)
        {
            return Load<GameObject>(key);
        }
    }
}
