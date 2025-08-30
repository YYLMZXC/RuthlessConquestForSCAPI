using System.Collections.Generic;
using System.Text.Json.Nodes;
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
        public static Dictionary<int, double> TipLastSeenTimes = [];
        public static int TipCount;
        public const string fName = "RCGameMenuDialog";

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
                    new LabelWidget {
                        Text = LanguageControl.Get(fName, "1"), Margin = new Vector2(0f, 5f), HorizontalAlignment = WidgetAlignment.Center
                    },
                    new CanvasWidget { Size = new Vector2(0f, float.PositiveInfinity) },
                    new LabelWidget {
                        HorizontalAlignment = WidgetAlignment.Center,
                        FontScale = 0.75f,
                        Color = Colors.ForeDim,
                        TextAnchor = TextAnchor.HorizontalCenter,
                        WordWrap = true,
                        Margin = new Vector2(0f, 4f),
                        Text = LanguageControl.Get(fName, "2")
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
                    Text = LanguageControl.Get(fName, "3")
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
                    Text = LanguageControl.Get(fName, "4")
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
                    Text = LanguageControl.Get(fName, "5")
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
            StartWidget = new BevelledButtonWidget {
                Text = LanguageControl.Get(fName, "6"), Size = new Vector2(200f, 60f), Sound = "RCSounds/Click2"
            };
            ButtonsContainer1.Children.Add(StartWidget);
            ButtonsContainer1.Children.Add(new CanvasWidget { Size = new Vector2(float.PositiveInfinity, 0f) });
            NoMoreWidget = new CheckboxWidget { Text = LanguageControl.Get(fName, "7"), VerticalAlignment = WidgetAlignment.Center };
            ButtonsContainer1.Children.Add(NoMoreWidget);
            ButtonsContainer1.Children.Add(new CanvasWidget { Size = new Vector2(float.PositiveInfinity, 0f) });
            panel1.Children.Add(ButtonsContainer1);
            ButtonsContainer2 = new StackPanelWidget {
                Direction = LayoutDirection.Horizontal, Children = { new CanvasWidget { Size = new Vector2(float.PositiveInfinity, 0f) } }
            };
            ResumeWidget = new BevelledButtonWidget {
                Text = LanguageControl.Get(fName, "8"), Size = new Vector2(250f, 60f), Sound = "RCSounds/Click2"
            };
            ButtonsContainer2.Children.Add(ResumeWidget);
            ButtonsContainer2.Children.Add(new CanvasWidget { Size = new Vector2(float.PositiveInfinity, 0f) });
            DisconnectWidget = new BevelledButtonWidget {
                Text = LanguageControl.Get(fName, "9"), Size = new Vector2(250f, 60f), Sound = "RCSounds/Click2"
            };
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
            JsonArray tipsArray = LanguageControl.jsonNode["RCTips"]?.AsArray();
            if (tipsArray == null) {
                return;
            }
            TipCount = tipsArray.Count;
            int num = TipIndex % TipCount;
            if (TipLastSeenTimes.TryGetValue(num, out double value)
                && value > 0.0
                && Time.FrameStartTime - value < TipCount * 8) {
                TipWidget.Text = LanguageControl.Get(fName, "10");
                TipLastSeenTimes.Clear();
            }
            else {
                TipWidget.Text = tipsArray[num]?.ToString() ?? string.Empty;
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
            if (Input.Back
                || ResumeWidget.IsClicked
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
                                LanguageControl.Warning,
                                LanguageControl.Get(fName, "11"),
                                LanguageControl.Yes,
                                LanguageControl.No,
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
                            LanguageControl.Warning,
                            LanguageControl.Get(fName, "12"),
                            LanguageControl.Yes,
                            LanguageControl.No,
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
                            LanguageControl.Warning,
                            LanguageControl.Get(fName, "13"),
                            LanguageControl.Yes,
                            LanguageControl.No,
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