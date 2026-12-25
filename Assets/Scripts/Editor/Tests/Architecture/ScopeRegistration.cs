using System.Collections.Generic;

namespace SoulsLike.Editor.Tests.Architecture
{
    // One container registration as written in a scope: Register<PlayerController>(Singleton) AsSelf ...
    internal sealed class ScopeRegistration
    {
        public ScopeRegistration(string method, string typeFullName, string lifetime)
        {
            Method = method;
            TypeFullName = typeFullName;
            Lifetime = lifetime;
        }

        public string Method { get; }
        public string TypeFullName { get; }
        public string Lifetime { get; }
        public List<string> Contracts { get; } = new();
    }
}
