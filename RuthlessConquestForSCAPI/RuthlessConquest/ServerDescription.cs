using System.Net;
using Engine;

namespace RuthlessConquest {
    public class ServerDescription {
        public IPEndPoint Address;

        public bool IsLocal;

        public double DiscoveryTime;

        public float Ping;

        public int Priority;

        public string Name;

        public DynamicArray<GameDescription> GameDescriptions = new();
    }
}