using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Engine;
using Game;

namespace RuthlessConquest {
    public class PracticeSetupScreen : Screen {
        public SliderWidget PlayersCountSlider;
        public SliderWidget PlanetsCountSlider;
        public SliderWidget SpecialPlanetsCountSlider;
        public SliderWidget NeutralsPopulationSlider;
        public SliderWidget SpecialEventsSlider;
        public BevelledButtonWidget AILevelButton;
        public BevelledButtonWidget ShipRangeButton;
        public BevelledButtonWidget WorldSeedButton;
        public ButtonWidget PlayButton;
        public ButtonWidget BackButton;
        public PlayerType AILevel = PlayerType.EasyAI;
        public ShipRange ShipRange = ShipRange.Short;
        public string WorldSeed = string.Empty;
        public const string fName = "RCPracticeSetupScreen";

        public PracticeSetupScreen() {
            Widget[] obj = [new BackgroundWidget(), new BoidsWidget(), new InterlaceWidget(), null];
            StackPanelWidget panel1 = new() {
                Direction = LayoutDirection.Vertical,
                Margin = new Vector2(20f, 0f),
                Children = {
                    new CanvasWidget { Size = new Vector2(0f, 10f) },
                    new CanvasWidget {
                        Size = new Vector2(float.PositiveInfinity, -1f),
                        Children = {
                            new LabelWidget {
                                Text = LanguageControl.Get(fName, "1"),
                                FontScale = 0.75f,
                                Color = Colors.Fore,
                                HorizontalAlignment = WidgetAlignment.Center
                            }
                        }
                    },
                    new CanvasWidget { Size = new Vector2(0f, 10f) }
                }
            };
            CanvasWidget obj3 = new() {
                Size = new Vector2(float.PositiveInfinity, float.PositiveInfinity), Children = { new RectangleWidget(), new InterlaceWidget() }
            };
            ScrollPanelWidget scrollPanel = new() { Direction = LayoutDirection.Vertical, Margin = new Vector2(2f, 2f) };
            StackPanelWidget panel2 = new() { Direction = LayoutDirection.Vertical };
            UniformSpacingPanelWidget obj6 = new() {
                Margin = new Vector2(0f, 3f),
                Children = {
                    new LabelWidget {
                        Text = LanguageControl.Get(fName, "2"),
                        HorizontalAlignment = WidgetAlignment.Far,
                        VerticalAlignment = WidgetAlignment.Center,
                        Margin = new Vector2(20f, 0f)
                    }
                }
            };
            AILevelButton = new BevelledButtonWidget {
                Margin = new Vector2(20f, 0f),
                HorizontalAlignment = WidgetAlignment.Near,
                VerticalAlignment = WidgetAlignment.Center,
                Size = new Vector2(float.PositiveInfinity, 60f)
            };
            obj6.Children.Add(AILevelButton);
            panel2.Children.Add(obj6);
            UniformSpacingPanelWidget obj8 = new() {
                Margin = new Vector2(0f, 3f),
                Children = {
                    new LabelWidget {
                        Text = LanguageControl.Get(fName, "3"),
                        HorizontalAlignment = WidgetAlignment.Far,
                        VerticalAlignment = WidgetAlignment.Center,
                        Margin = new Vector2(20f, 0f)
                    }
                }
            };
            ShipRangeButton = new BevelledButtonWidget {
                Margin = new Vector2(20f, 0f),
                HorizontalAlignment = WidgetAlignment.Near,
                VerticalAlignment = WidgetAlignment.Center,
                Size = new Vector2(float.PositiveInfinity, 60f)
            };
            obj8.Children.Add(ShipRangeButton);
            panel2.Children.Add(obj8);
            UniformSpacingPanelWidget obj10 = new() {
                Margin = new Vector2(0f, 3f),
                Children = {
                    new LabelWidget {
                        Text = LanguageControl.Get(fName, "4"),
                        HorizontalAlignment = WidgetAlignment.Far,
                        VerticalAlignment = WidgetAlignment.Center,
                        Margin = new Vector2(20f, 0f)
                    }
                }
            };
            WorldSeedButton = new BevelledButtonWidget {
                Margin = new Vector2(20f, 0f),
                HorizontalAlignment = WidgetAlignment.Near,
                VerticalAlignment = WidgetAlignment.Center,
                Size = new Vector2(float.PositiveInfinity, 60f)
            };
            obj10.Children.Add(WorldSeedButton);
            panel2.Children.Add(obj10);
            UniformSpacingPanelWidget obj12 = new() {
                Margin = new Vector2(0f, 3f),
                Children = {
                    new LabelWidget {
                        Text = LanguageControl.Get(fName, "5"),
                        HorizontalAlignment = WidgetAlignment.Far,
                        VerticalAlignment = WidgetAlignment.Center,
                        Margin = new Vector2(20f, 0f)
                    }
                }
            };
            PlayersCountSlider = new SliderWidget { MinValue = 2f, MaxValue = 6f, Granularity = 1f, Margin = new Vector2(20f, 0f) };
            obj12.Children.Add(PlayersCountSlider);
            panel2.Children.Add(obj12);
            UniformSpacingPanelWidget obj14 = new() {
                Margin = new Vector2(0f, 3f),
                Children = {
                    new LabelWidget {
                        Text = LanguageControl.Get(fName, "6"),
                        HorizontalAlignment = WidgetAlignment.Far,
                        VerticalAlignment = WidgetAlignment.Center,
                        Margin = new Vector2(20f, 0f)
                    }
                }
            };
            SpecialEventsSlider = new SliderWidget { MinValue = 10f, MaxValue = 500f, Granularity = 10f, Margin = new Vector2(20f, 0f) };
            obj14.Children.Add(SpecialEventsSlider);
            panel2.Children.Add(obj14);
            UniformSpacingPanelWidget obj16 = new() {
                Margin = new Vector2(0f, 3f),
                Children = {
                    new LabelWidget {
                        Text = LanguageControl.Get(fName, "7"),
                        HorizontalAlignment = WidgetAlignment.Far,
                        VerticalAlignment = WidgetAlignment.Center,
                        Margin = new Vector2(20f, 0f)
                    }
                }
            };
            PlanetsCountSlider = new SliderWidget { MinValue = 4f, MaxValue = 64f, Granularity = 1f, Margin = new Vector2(20f, 0f) };
            obj16.Children.Add(PlanetsCountSlider);
            panel2.Children.Add(obj16);
            UniformSpacingPanelWidget obj18 = new() {
                Margin = new Vector2(0f, 3f),
                Children = {
                    new LabelWidget {
                        Text = LanguageControl.Get(fName, "8"),
                        HorizontalAlignment = WidgetAlignment.Far,
                        VerticalAlignment = WidgetAlignment.Center,
                        Margin = new Vector2(20f, 0f)
                    }
                }
            };
            SpecialPlanetsCountSlider = new SliderWidget { MinValue = 0f, MaxValue = 20f, Granularity = 1f, Margin = new Vector2(20f, 0f) };
            obj18.Children.Add(SpecialPlanetsCountSlider);
            panel2.Children.Add(obj18);
            UniformSpacingPanelWidget obj20 = new() {
                Margin = new Vector2(0f, 3f),
                Children = {
                    new LabelWidget {
                        Text = LanguageControl.Get(fName, "9"),
                        HorizontalAlignment = WidgetAlignment.Far,
                        VerticalAlignment = WidgetAlignment.Center,
                        Margin = new Vector2(20f, 0f)
                    }
                }
            };
            NeutralsPopulationSlider = new SliderWidget { MinValue = 0f, MaxValue = 1500f, Granularity = 25f, Margin = new Vector2(20f, 0f) };
            obj20.Children.Add(NeutralsPopulationSlider);
            panel2.Children.Add(obj20);
            scrollPanel.Children.Add(panel2);
            obj3.Children.Add(scrollPanel);
            panel1.Children.Add(obj3);
            panel1.Children.Add(new CanvasWidget { Size = new Vector2(0f, 20f) });
            StackPanelWidget obj22 = new() { Direction = LayoutDirection.Horizontal, HorizontalAlignment = WidgetAlignment.Center };
            PlayButton = new BevelledButtonWidget {
                Text = LanguageControl.Get(fName, "10"), Size = new Vector2(300f, 60f), Margin = new Vector2(20f, 0f)
            };
            obj22.Children.Add(PlayButton);
            BackButton = new BevelledButtonWidget {
                Text = LanguageControl.Back, Size = new Vector2(200f, 60f), Margin = new Vector2(20f, 0f), Sound = "RCSounds/Click2"
            };
            obj22.Children.Add(BackButton);
            panel1.Children.Add(obj22);
            panel1.Children.Add(new CanvasWidget { Size = new Vector2(0f, 10f) });
            obj[3] = panel1;
            Children.Add(obj);
            PlayersCountSlider.Value = 4f;
            PlanetsCountSlider.Value = 24f;
            SpecialPlanetsCountSlider.Value = 3f;
            NeutralsPopulationSlider.Value = 100f;
            SpecialEventsSlider.Value = 100f;
            scrollPanel.ScrollPosition = 0f;
        }

        public override void Update() {
            if (AILevelButton.IsClicked) {
                IEnumerable<PlayerType> items = from t in Enum.GetValues(typeof(PlayerType)).OfType<PlayerType>()
                    where t != PlayerType.Human
                    select t;
                DialogsManager.ShowDialog(
                    this,
                    new ListSelectionDialog(
                        LanguageControl.Get(fName, "11"),
                        items,
                        56f,
                        o => Player.GetPlayerTypeName((PlayerType)o).ToUpper(),
                        delegate(object o) {
                            if (o != null) {
                                AILevel = (PlayerType)o;
                            }
                        }
                    )
                );
            }
            if (ShipRangeButton.IsClicked) {
                Array values = Enum.GetValues(typeof(ShipRange));
                DialogsManager.ShowDialog(
                    this,
                    new ListSelectionDialog(
                        LanguageControl.Get(fName, "12"),
                        values,
                        56f,
                        o => Ship.GetShipRangeName((ShipRange)o).ToUpper(),
                        delegate(object o) {
                            if (o != null) {
                                ShipRange = (ShipRange)o;
                            }
                        }
                    )
                );
            }
            if (WorldSeedButton.IsClicked) {
                DialogsManager.ShowDialog(
                    null,
                    new TextBoxDialog(
                        LanguageControl.Get(fName, "13"),
                        WorldSeed,
                        12,
                        delegate(string s) {
                            if (s != null) {
                                WorldSeed = s;
                            }
                        }
                    )
                );
            }
            if (PlayButton.IsClicked) {
                NamesManager.EnsureValidPlayerNameExists(
                    delegate {
                        GameCreationParameters creationParameters = new(
                            GameCreationParameters.CalculateSeed(WorldSeed),
                            (int)PlanetsCountSlider.Value,
                            (int)SpecialPlanetsCountSlider.Value,
                            (int)NeutralsPopulationSlider.Value * 140 / 100,
                            7500 / (int)SpecialEventsSlider.Value,
                            (int)ShipRange,
                            1,
                            (int)PlayersCountSlider.Value,
                            7,
                            SettingsManager.Faction,
                            SettingsManager.PlayerName,
                            SettingsManager.PlayerGuid,
                            VersionsManager.Platform,
                            AILevel
                        );
                        DialogsManager.ShowDialog(this, new ConnectingDialog(creationParameters, ConnectingDialog.GameType.InProcess));
                    }
                );
            }
            if (Input.Back
                || BackButton.IsClicked) {
                ScreensManager.SwitchScreen(ScreensManager.PreviousScreen);
            }
            AILevelButton.Text = Player.GetPlayerTypeName(AILevel).ToUpper();
            ShipRangeButton.Text = Ship.GetShipRangeName(ShipRange).ToUpper();
            WorldSeedButton.Text = string.IsNullOrEmpty(WorldSeed) ? LanguageControl.Get(fName, "14") : WorldSeed;
            PlayersCountSlider.Text = PlayersCountSlider.Value.ToString(CultureInfo.InvariantCulture);
            if (PlanetsCountSlider.Value < PlayersCountSlider.Value) {
                PlanetsCountSlider.Value = PlayersCountSlider.Value;
            }
            PlanetsCountSlider.MinValue = PlayersCountSlider.Value;
            PlanetsCountSlider.Text = PlanetsCountSlider.Value.ToString(CultureInfo.InvariantCulture);
            float maxSpecialPlanetsCount = Math.Max(PlanetsCountSlider.Value - PlayersCountSlider.Value, 0f);
            if (SpecialPlanetsCountSlider.Value > maxSpecialPlanetsCount) {
                SpecialPlanetsCountSlider.Value = maxSpecialPlanetsCount;
            }
            SpecialPlanetsCountSlider.MaxValue = maxSpecialPlanetsCount;
            SpecialPlanetsCountSlider.Text = SpecialPlanetsCountSlider.Value.ToString(CultureInfo.InvariantCulture);
            NeutralsPopulationSlider.Text = $"{(int)NeutralsPopulationSlider.Value}%";
            SpecialEventsSlider.Text = $"{(int)SpecialEventsSlider.Value}%";
        }
    }
}