namespace Comms.Drt {
    public abstract class Message {
        public abstract void Read(Reader reader);

        public abstract void Write(Writer writer);
    }
}