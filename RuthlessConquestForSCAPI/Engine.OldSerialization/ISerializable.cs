namespace Engine.OldSerialization {
    public interface ISerializable {
        void Serialize(InputArchive archive);

        void Serialize(OutputArchive archive);
    }
}