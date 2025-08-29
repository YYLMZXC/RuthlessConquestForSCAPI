namespace Comms.Drt {
    public class ClientJoinGameAcceptedMessage : Message {
        public int ClientID;

        public override void Read(Reader reader) {
            ClientID = reader.ReadPackedInt32();
        }

        public override void Write(Writer writer) {
            writer.WritePackedInt32(ClientID);
        }
    }
}