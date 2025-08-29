using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using Engine;
using Game;

namespace RuthlessConquest {
    public class ConnectingDialog : BusyDialog {
        public enum GameType {
            InProcess,
            Local,
            Internet
        }

        public Exception Error;

        public Server Server;

        public Client Client;

        public double FirstUpdateTime;

        public GameCreationParameters CreationParameters;

        public ConnectingDialog(GameDescription gameDescription, bool spectate) : base(
            "CONNECTING",
            "Waiting for " + gameDescription.ServerDescription.Name + "..."
        ) {
            try {
                Client = new Client(false);
                Client.JoinGame(gameDescription.ServerDescription.Address, gameDescription.GameId, spectate);
            }
            catch (Exception error) {
                Client?.Dispose();
                Error = error;
            }
        }

        public ConnectingDialog(GameCreationParameters creationParameters, GameType gameType) : base(null, null) {
            try {
                switch (gameType) {
                    case GameType.InProcess:
                        LargeMessage = "STARTING GAME";
                        Server = new Server(false, true);
                        Client = new Client(true);
                        Client.CreateGame(Server.Peer.Address, creationParameters);
                        break;
                    case GameType.Local: {
                        LargeMessage = "CONNECTING";
                        SmallMessage = "Waiting for local server...";
                        Server = new Server(false, false);
                        Client = new Client(false);
                        IPEndPoint serverAddress = new(Client.Peer.Address.Address, Server.Peer.Address.Port);
                        Client.CreateGame(serverAddress, creationParameters);
                        break;
                    }
                    case GameType.Internet:
                        LargeMessage = "SEARCHING FOR SERVER";
                        CreationParameters = creationParameters;
                        break;
                    default: throw new InvalidOperationException("Unknown GameType.");
                }
            }
            catch (Exception error) {
                Server?.Dispose();
                Client?.Dispose();
                Error = error;
            }
        }

        public override void Update() {
            base.Update();
            if (Error != null) {
                DialogsManager.HideDialog(this);
                if (Error is SocketException ex) {
                    DialogsManager.ShowDialog(
                        null,
                        new MessageDialog("NETWORK ERROR", $"Error code: {ex.SocketErrorCode} ({(int)ex.SocketErrorCode}).", "OK", null, null)
                    );
                }
                else {
                    DialogsManager.ShowDialog(null, new MessageDialog("ERROR", Error.Message, "OK", null, null));
                }
                return;
            }
            if (FirstUpdateTime == 0.0) {
                FirstUpdateTime = Time.FrameStartTime;
            }
            if (Client != null) {
                if (Client.Game != null) {
                    if (Time.FrameStartTime - FirstUpdateTime > 0.75) {
                        DialogsManager.HideDialog(this);
                        ScreensManager.SwitchScreen("RCGame", Server, Client);
                    }
                }
                else if (Client.Error != null) {
                    DialogsManager.HideDialog(this);
                    bool notFound = true;
                    foreach (Dialog dialog in DialogsManager.Dialogs) {
                        if (dialog is MessageDialog messageDialog) {
                            notFound = false;
                            messageDialog.LargeLabelWidget.Text = "CANNOT CONNECT";
                            messageDialog.SmallLabelWidget.Text = Client.Error.Message;
                            messageDialog.Button1Widget.Text = "OK";
                            messageDialog.Button1Widget.IsVisible = true;
                            messageDialog.Button2Widget.IsVisible = false;
                            messageDialog.Handler = null;
                        }
                    }
                    if (notFound) {
                        DialogsManager.ShowDialog(null, new MessageDialog("CANNOT CONNECT", Client.Error.Message, "OK", null, null));
                    }
                    Client.Dispose();
                    Server?.Dispose();
                }
            }
            else if (ServersManager.DiscoveredServers.Count > 0) {
                if (Time.FrameStartTime > FirstUpdateTime + 1.0) {
                    ServerDescription serverDescription = ServersManager.DiscoveredServers.OrderByDescending(s => 1000000.0 * s.Priority - s.Ping)
                        .First();
                    Client = new Client(false);
                    Client.CreateGame(serverDescription.Address, CreationParameters);
                    SmallMessage = "Waiting for " + serverDescription.Name + "...";
                }
            }
            else {
                ServersManager.StartServerDiscovery(1.0);
                if (Time.FrameStartTime > FirstUpdateTime + 6.0) {
                    DialogsManager.HideDialog(this);
                    DialogsManager.ShowDialog(
                        null,
                        new MessageDialog(
                            "NO SERVER FOUND",
                            "No internet server is currently available. You can still create a LAN/WIFI game.",
                            "OK",
                            null,
                            null
                        )
                    );
                }
            }
            if (Input.Back) {
                DialogHidden();
                DialogsManager.HideDialog(this);
            }
        }

        public void DialogHidden() {
            if (ServersManager.IsDiscoveryStarted) {
                ServersManager.StartServerDiscovery();
            }
        }
    }
}