namespace Comms.Drt {
    public class ServerConnectRefusedMessage : Message {
        public string Reason;

        public override void Read(Reader reader) {
            Reason = reader.ReadString();
        }

        public override void Write(Writer writer) {
            writer.WriteString(Reason);
        }
    }
}