using Engine.OldSerialization;

namespace RuthlessConquest {
    public class RequestGameImageMessage : Message {
        public class Serializer : ISerializer<RequestGameImageMessage> {
            public void Serialize(InputArchive archive, ref RequestGameImageMessage value) { }

            public void Serialize(OutputArchive archive, RequestGameImageMessage value) { }
        }
    }
}