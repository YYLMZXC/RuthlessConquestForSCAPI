using Engine.OldSerialization;

namespace RuthlessConquest {
    public class RequestGameStateMessage : Message {
        public class Serializer : ISerializer<RequestGameStateMessage> {
            public void Serialize(InputArchive archive, ref RequestGameStateMessage value) { }

            public void Serialize(OutputArchive archive, RequestGameStateMessage value) { }
        }
    }
}