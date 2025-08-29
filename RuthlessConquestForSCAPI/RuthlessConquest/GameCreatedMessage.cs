using Engine.OldSerialization;

namespace RuthlessConquest {
    public class GameCreatedMessage : Message {
        public class Serializer : ISerializer<GameCreatedMessage> {
            public void Serialize(InputArchive archive, ref GameCreatedMessage value) {
                archive.Serialize("GameId", ref value.GameId);
                archive.Serialize("CreationParameters", ref value.CreationParameters);
            }

            public void Serialize(OutputArchive archive, GameCreatedMessage value) {
                archive.Serialize("GameId", value.GameId);
                archive.Serialize("CreationParameters", value.CreationParameters);
            }
        }

        public int GameId;

        public GameCreationParameters CreationParameters;
    }
}