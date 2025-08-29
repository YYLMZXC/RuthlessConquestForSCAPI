using System;
using Engine;
using Engine.Graphics;
using Game;

namespace RuthlessConquest {
    public class GameMenuDialog : Dialog {
        public RectangleWidget Planet1Widget;

        public RectangleWidget Planet2Widget;

        public RectangleWidget ShipsWidget;

        public LabelWidget TipWidget;

        public ButtonWidget ResumeWidget;

        public ButtonWidget DisconnectWidget;

        public ButtonWidget StartWidget;

        public CheckboxWidget NoMoreWidget;

        public ContainerWidget ButtonsContainer1;

        public ContainerWidget ButtonsContainer2;

        public GameScreen GameScreen;

        public static int TipIndex;

        public static string[] Tips = [
            "TIP: players with a * share IP address (cheating possible)",
            "TIP: bigger planets produce more ships",
            "TIP: capture all special planets to win",
            "TIP: launch satellites to defend your planets",
            "TIP: a satellite will fire on any enemy ships in range",
            "TIP: disable satellites to let your enemy's enemy reinforcements pass",
            "TIP: watch out for the Antarans, they ruled this galaxy once!",
            "TIP: when your enemies weaken themselves against each other, attack!",
            "TIP: neutral satellites only fire on ships attacking neutral planets",
            "TIP: weaker players might occasionally receive reinforcements",
            "TIP: freshly captured planet stops production for a while",
            "TIP: empire productivity falls when it's very large",
            "TIP: numbers on planets turn grey when empire productivity is low",
            "TIP: don't expend your forces on neutrals when enemy is at the door",
            "TIP: send ships in small groups to reduce losses from satellites",
            "TIP: attack is silver, defence is gold, counterattack is priceless",
            "TIP: gift ships to neutrals separating you from a powerful enemy",
            "TIP: practice against AI to hone your skills",
            "TIP: it's often a mistake to attack the weaker of two opponents",
            "TIP: Antarans don't like factions that grow too big",
            "TIP: a planet stops production if it reaches capacity",
            "TIP: it's ruinous to sit between two warring factions",
            "TIP: ships will slowly die on an overcrowded planet",
            "TIP: neutral planets slowly gather strength",
            "TIP: rush his large planets if he stretches himself too thin",
            "TIP: if he sends ships, attack the planet they launched from",
            "TIP: set up continuous ship delivery from safe planets in the back",
            "TIP: build up reserves before attack",
            "TIP: against satellites, attack in small groups to reduce losses"
        ];

        public static double[] TipLastSeenTimes = new double[Tips.Length];

        public GameMenuDialog(GameScreen gameScreen, bool initialInstructions) {
            GameScreen = gameScreen;
            Size = new Vector2(720f, 420f);
            ClampToBounds = true;
            HorizontalAlignment = WidgetAlignment.Center;
            VerticalAlignment = WidgetAlignment.Center;
            Widget[] obj = [
                new RectangleWidget { FillColor = Colors.Back, OutlineColor = Colors.ForeDim, OutlineThickness = 2f }, new InterlaceWidget(), null
            ];
            StackPanelWidget panel1 = new() {
                Direction = LayoutDirection.Vertical,
                Margin = new Vector2(10f, 10f),
                Children = {
                    new LabelWidget { Text = "INSTRUCTIONS", Margin = new Vector2(0f, 5f), HorizontalAlignment = WidgetAlignment.Center },
                    new CanvasWidget { Size = new Vector2(0f, float.PositiveInfinity) },
                    new LabelWidget {
                        HorizontalAlignment = WidgetAlignment.Center,
                        FontScale = 0.75f,
                        Color = Colors.ForeDim,
                        TextAnchor = TextAnchor.HorizontalCenter,
                        WordWrap = true,
                        Margin = new Vector2(0f, 4f),
                        Text = "You need to capture all special planets to win:"
                    }
                }
            };
            StackPanelWidget panel2 = new() { Margin = new Vector2(0f, 8f), HorizontalAlignment = WidgetAlignment.Center };
            CanvasWidget obj4 = new() { Size = new Vector2(120f, 100f) };
            Planet1Widget = new RectangleWidget {
                HorizontalAlignment = WidgetAlignment.Center,
                VerticalAlignment = WidgetAlignment.Near,
                Size = new Vector2(76f, 76f),
                Texcoord1 = new Vector2(0.1f, 0.1f),
                Texcoord2 = new Vector2(0.9f, 0.9f),
                FillColor = Color.White,
                OutlineColor = Color.Transparent,
                Subtexture = new Subtexture(Textures.Planet, Vector2.Zero, Vector2.One)
            };
            obj4.Children.Add(Planet1Widget);
            obj4.Children.Add(
                new LabelWidget {
                    HorizontalAlignment = WidgetAlignment.Center,
                    VerticalAlignment = WidgetAlignment.Far,
                    FontScale = 0.75f,
                    Color = Colors.HighDim,
                    TextAnchor = TextAnchor.HorizontalCenter,
                    Margin = new Vector2(0f, 4f),
                    Text = "Your planet"
                }
            );
            panel2.Children.Add(obj4);
            CanvasWidget obj6 = new() { Size = new Vector2(120f, 100f) };
            ShipsWidget = new RectangleWidget {
                HorizontalAlignment = WidgetAlignment.Center,
                VerticalAlignment = WidgetAlignment.Near,
                Size = new Vector2(76f, 76f),
                FillColor = Color.White,
                OutlineColor = Color.Transparent,
                Subtexture = new Subtexture(Textures.Gui.Ships, Vector2.Zero, Vector2.One)
            };
            obj6.Children.Add(ShipsWidget);
            panel2.Children.Add(obj6);
            CanvasWidget obj8 = new() { Size = new Vector2(120f, 100f) };
            Planet2Widget = new RectangleWidget {
                HorizontalAlignment = WidgetAlignment.Center,
                VerticalAlignment = WidgetAlignment.Near,
                Size = new Vector2(76f, 76f),
                Texcoord1 = new Vector2(0.1f, 0.1f),
                Texcoord2 = new Vector2(0.9f, 0.9f),
                FillColor = Color.White,
                OutlineColor = Color.Transparent,
                Subtexture = new Subtexture(Textures.Planet2, Vector2.Zero, Vector2.One)
            };
            obj8.Children.Add(Planet2Widget);
            obj8.Children.Add(
                new LabelWidget {
                    HorizontalAlignment = WidgetAlignment.Center,
                    VerticalAlignment = WidgetAlignment.Far,
                    FontScale = 0.75f,
                    Color = Colors.HighDim,
                    TextAnchor = TextAnchor.HorizontalCenter,
                    Margin = new Vector2(0f, 4f),
                    Text = "Special planet"
                }
            );
            panel2.Children.Add(obj8);
            panel1.Children.Add(panel2);
            panel1.Children.Add(
                new LabelWidget {
                    HorizontalAlignment = WidgetAlignment.Center,
                    FontScale = 0.75f,
                    Color = Colors.ForeDim,
                    TextAnchor = TextAnchor.HorizontalCenter,
                    WordWrap = true,
                    Margin = new Vector2(0f, 4f),
                    Text =
                        "Tap your planet, then tap on another planet to attack.\nLong-press a planet for more options.\nSelect multiple planets by dragging a rectangle across the screen."
                }
            );
            TipWidget = new LabelWidget {
                HorizontalAlignment = WidgetAlignment.Center,
                FontScale = 0.75f,
                Color = Colors.HighDim,
                TextAnchor = TextAnchor.HorizontalCenter,
                WordWrap = true,
                Margin = new Vector2(0f, 12f)
            };
            panel1.Children.Add(TipWidget);
            panel1.Children.Add(new CanvasWidget { Size = new Vector2(0f, float.PositiveInfinity) });
            panel1.Children.Add(new CanvasWidget { Size = new Vector2(0f, 10f) });
            ButtonsContainer1 = new StackPanelWidget {
                Direction = LayoutDirection.Horizontal, Children = { new CanvasWidget { Size = new Vector2(float.PositiveInfinity, 0f) } }
            };
            StartWidget = new BevelledButtonWidget { Text = "START", Size = new Vector2(200f, 60f), Sound = "RCSounds/Click2" };
            ButtonsContainer1.Children.Add(StartWidget);
            ButtonsContainer1.Children.Add(new CanvasWidget { Size = new Vector2(float.PositiveInfinity, 0f) });
            NoMoreWidget = new CheckboxWidget { Text = "DON'T SHOW AGAIN", VerticalAlignment = WidgetAlignment.Center };
            ButtonsContainer1.Children.Add(NoMoreWidget);
            ButtonsContainer1.Children.Add(new CanvasWidget { Size = new Vector2(float.PositiveInfinity, 0f) });
            panel1.Children.Add(ButtonsContainer1);
            ButtonsContainer2 = new StackPanelWidget {
                Direction = LayoutDirection.Horizontal, Children = { new CanvasWidget { Size = new Vector2(float.PositiveInfinity, 0f) } }
            };
            ResumeWidget = new BevelledButtonWidget { Text = "RESUME", Size = new Vector2(250f, 60f), Sound = "RCSounds/Click2" };
            ButtonsContainer2.Children.Add(ResumeWidget);
            ButtonsContainer2.Children.Add(new CanvasWidget { Size = new Vector2(float.PositiveInfinity, 0f) });
            DisconnectWidget = new BevelledButtonWidget { Text = "DISCONNECT", Size = new Vector2(250f, 60f), Sound = "RCSounds/Click2" };
            ButtonsContainer2.Children.Add(DisconnectWidget);
            ButtonsContainer2.Children.Add(new CanvasWidget { Size = new Vector2(float.PositiveInfinity, 0f) });
            panel1.Children.Add(ButtonsContainer2);
            obj[2] = panel1;
            Children.Add(obj);
            SettingsManager.InstructionsShown = true;
            ButtonsContainer1.IsVisible = initialInstructions;
            ButtonsContainer2.IsVisible = !initialInstructions;
            HumanPlayer controllingPlayer = GameScreen.Client.Game.PlayersModule.ControllingPlayer;
            Faction faction = controllingPlayer != null && controllingPlayer.Faction != Faction.None
                ? controllingPlayer.Faction
                : GameScreen.Client.Game.CreationParameters.CreatingPlayerFaction;
            Planet1Widget.FillColor = Planet.GetColor(faction);
            ShipsWidget.FillColor = Ship.GetColor(faction);
            Planet2Widget.FillColor = Planet.GetColor((Faction)((int)(faction + new Random().Int(4) + 1) % 6));
            int num = TipIndex % Tips.Length;
            if (TipLastSeenTimes[num] > 0.0
                && Time.FrameStartTime - TipLastSeenTimes[num] < Tips.Length * 8) {
                TipWidget.Text = "It's very naughty to read too many tips in one go :-(";
                Array.Clear(TipLastSeenTimes, 0, TipLastSeenTimes.Length);
            }
            else {
                TipWidget.Text = Tips[num];
                TipLastSeenTimes[num] = Time.FrameStartTime;
                TipIndex++;
            }
        }

        public override void Update() {
            if (GameScreen.Server != null
                && GameScreen.Server.IsUsingInProcessTransmitter) {
                GameScreen.Server.IsPaused = true;
                GameScreen.Client.IsPaused = true;
            }
            HumanPlayer controllingPlayer = GameScreen.Client.Game.PlayersModule.ControllingPlayer;
            if (StartWidget.IsClicked) {
                Dismiss(false);
            }
            if (NoMoreWidget.IsClicked) {
                SettingsManager.DontShowInstructions = NoMoreWidget.IsChecked;
            }
            if (ResumeWidget.IsClicked
                || (Input.Tap.HasValue && !HitTest(Input.Tap.Value))) {
                Dismiss(false);
            }
            if (DisconnectWidget.IsClicked) {
                if (GameScreen.Server != null) {
                    if (GameScreen.Server.IsUsingInProcessTransmitter) {
                        Dismiss(true);
                    }
                    else {
                        DialogsManager.ShowDialog(
                            this,
                            new MessageDialog(
                                "WARNING",
                                "You are the host, do you want to shutdown the game and disconnect all the players?",
                                "YES",
                                "NO",
                                delegate(MessageDialogButton b) {
                                    if (b == MessageDialogButton.Button1) {
                                        Dismiss(true);
                                    }
                                }
                            )
                        );
                    }
                }
                else if (controllingPlayer != null
                    && controllingPlayer.Faction != Faction.None
                    && controllingPlayer.Status == FactionStatus.Undecided) {
                    DialogsManager.ShowDialog(
                        this,
                        new MessageDialog(
                            "WARNING",
                            "Do you want to disconnect from the game? Other players will continue and AI will take over your empire.",
                            "YES",
                            "NO",
                            delegate(MessageDialogButton b) {
                                if (b == MessageDialogButton.Button1) {
                                    Dismiss(true);
                                }
                            }
                        )
                    );
                }
                else {
                    DialogsManager.ShowDialog(
                        this,
                        new MessageDialog(
                            "WARNING",
                            "Do you want to disconnect from the game?",
                            "YES",
                            "NO",
                            delegate(MessageDialogButton b) {
                                if (b == MessageDialogButton.Button1) {
                                    Dismiss(true);
                                }
                            }
                        )
                    );
                }
            }
            NoMoreWidget.IsChecked = SettingsManager.DontShowInstructions;
        }

        public void Dismiss(bool disconnect) {
            IsUpdateEnabled = false;
            DialogsManager.HideDialog(this);
            if (GameScreen.Server != null
                && GameScreen.Server.IsUsingInProcessTransmitter) {
                GameScreen.Client.IsPaused = false;
                GameScreen.Server.IsPaused = false;
            }
            if (disconnect) {
                GameScreen.Disconnect();
            }
        }
    }
}