using System.Collections.Generic;
using System.Linq;
using Engine;
using Game;

namespace RuthlessConquest {
    public class SelectLobbyServerDialog : ListSelectionDialog {
        public class NameAndServerDescription {
            public string Name;
            public ServerDescription Description;

            public NameAndServerDescription(string name, ServerDescription description) {
                Name = name;
                Description = description;
            }
        }

        public const string fName = "RCSelectLobbyServerDialog";

        public class SelectLobbyServerItemWidget : CanvasWidget {
            public SelectLobbyServerItemWidget(object item) {
                if (item is not NameAndServerDescription pair) {
                    return;
                }
                Size = new Vector2(560f, 60f);
                HorizontalAlignment = WidgetAlignment.Center;
                ServerDescription desc = pair.Description;
                IsEnabled = desc != null;
                StackPanelWidget root = new() { Direction = LayoutDirection.Horizontal };
                AddChildren(root);
                root.AddChildren(
                    new CanvasWidget {
                        VerticalAlignment = WidgetAlignment.Center,
                        Size = new Vector2(120f, 60f),
                        Children = {
                            new LabelWidget {
                                Text = desc == null ? LanguageControl.Unknown : desc.Name,
                                FontScale = 0.75f,
                                Color = IsEnabled ? Color.White : Color.Gray,
                                VerticalAlignment = WidgetAlignment.Center,
                                WordWrap = true
                            }
                        }
                    }
                );
                string ip = desc?.Address.Address.ToString();
                if (desc == null
                    || pair.Name == ip) {
                    root.AddChildren(
                        new CanvasWidget {
                            VerticalAlignment = WidgetAlignment.Center,
                            Size = new Vector2(310f, 24f),
                            Margin = new Vector2(10f, 0f),
                            Children = {
                                new LabelWidget { Text = pair.Name, Color = IsEnabled ? Color.White : Color.Gray, FontScale = 0.75f, Ellipsis = true }
                            }
                        }
                    );
                }
                else {
                    StackPanelWidget panel1 = new() {
                        Direction = LayoutDirection.Vertical, VerticalAlignment = WidgetAlignment.Center, Margin = new Vector2(10f, 0f)
                    };
                    root.AddChildren(panel1);
                    panel1.AddChildren(
                        new CanvasWidget {
                            Size = new Vector2(310f, 24f),
                            Children = { new LabelWidget { Text = pair.Name, Color = Color.White, FontScale = 0.75f, Ellipsis = true } }
                        }
                    );
                    panel1.AddChildren(
                        new CanvasWidget {
                            Size = new Vector2(310f, 24f),
                            Children = { new LabelWidget { Text = ip, Color = Color.LightGray, FontScale = 0.75f, Ellipsis = true } }
                        }
                    );
                }
                StackPanelWidget panel2 = new() { Direction = LayoutDirection.Vertical, VerticalAlignment = WidgetAlignment.Center };
                root.AddChildren(panel2);
                panel2.AddChildren(
                    new LabelWidget {
                        Text = desc == null
                            ? LanguageControl.Get(fName, "2")
                            : string.Format(LanguageControl.Get(fName, "3"), (desc.Ping * 1000).ToString("0")),
                        Color = IsEnabled ? Color.White : Color.Gray,
                        FontScale = 0.75f,
                        Size = new Vector2(110f, 24f)
                    }
                );
                panel2.AddChildren(
                    new LabelWidget {
                        Text = desc == null
                            ? LanguageControl.Get(fName, "4")
                            : string.Format(LanguageControl.Get(fName, "5"), desc.GameDescriptions.Count),
                        Color = IsEnabled ? Color.White : Color.Gray,
                        FontScale = 0.75f,
                        Size = new Vector2(110f, 24f)
                    }
                );
            }
        }

        public SelectLobbyServerDialog(GameCreationParameters creationParameters) : base(
            LanguageControl.Get(fName, "1"),
            GetServersList(),
            60f,
            o => new SelectLobbyServerItemWidget(o),
            o => {
                if (o is NameAndServerDescription pair
                    && pair.Description != null) {
                    DialogsManager.ShowDialog(null, new ConnectingDialog(creationParameters, ConnectingDialog.GameType.Internet, pair.Description));
                }
            }
        ) { }

        public static List<NameAndServerDescription> GetServersList() {
            List<NameAndServerDescription> servers = [];
            foreach (ServerDescription server in ServersManager.DiscoveredServers) {
                if (ServersManager.ServerAddresses.TryGetValue(server.Address, out string name)) {
                    servers.Add(new NameAndServerDescription(name, server));
                }
            }
            foreach (string name in SettingsManager.LobbyServers) {
                if (servers.All(s => s.Name != name)) {
                    servers.Add(new NameAndServerDescription(name, null));
                }
            }
            return servers;
        }
    }
}