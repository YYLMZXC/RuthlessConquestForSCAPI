namespace Comms.Drt {
    public class ServerDesyncStateRequestMessage : Message {
        public int Step;

        public override void Read(Reader reader) {
            Step = reader.ReadPackedInt32();
        }

        public override void Write(Writer writer) {
            writer.WritePackedInt32(Step);
        }
    }
}