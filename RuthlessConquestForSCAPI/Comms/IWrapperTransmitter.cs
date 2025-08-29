namespace Comms {
    public interface IWrapperTransmitter : ITransmitter {
        ITransmitter BaseTransmitter { get; }
    }
}