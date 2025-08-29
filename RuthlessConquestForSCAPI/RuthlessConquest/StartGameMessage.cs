using Engine.OldSerialization;

namespace RuthlessConquest {
    public class StartGameMessage : Message {
        public class Serializer : ISerializer<StartGameMessage> {
            public void Serialize(InputArchive archive, ref StartGameMessage value) { }

            public void Serialize(OutputArchive archive, StartGameMessage value) { }
        }
    }
}