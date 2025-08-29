namespace Comms.Drt {
    public class ClientInputMessage : Message {
        public byte[] InputBytes;

        public override void Read(Reader reader) {
            InputBytes = reader.ReadBytes();
        }

        public override void Write(Writer writer) {
            writer.WriteBytes(InputBytes);
        }
    }
}