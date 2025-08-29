using Engine;
using Engine.Graphics;
using Game;

namespace RuthlessConquest {
    public class CreditsScreen : Screen {
        public ButtonWidget OkButton;

        public RectangleWidget[] Rectangles = new RectangleWidget[7];

        public ClickableWidget ClickableWidget1;

        public ClickableWidget ClickableWidget2;

        public ClickableWidget ClickableWidget3;

        public CreditsScreen() {
            Widget[] obj = [new BackgroundWidget(), new BoidsWidget(), new InterlaceWidget(), null];
            StackPanelWidget panel1 = new() {
                Direction = LayoutDirection.Vertical,
                HorizontalAlignment = WidgetAlignment.Center,
                Children = {
                    new CanvasWidget { Size = new Vector2(0f, 10f) },
                    new LabelWidget {
                        Text = "RUTHLESS CONQUEST",
                        FontScale = 1.5f,
                        FontSpacing = new Vector2(1f, 0f),
                        Color = Colors.High,
                        HorizontalAlignment = WidgetAlignment.Center
                    },
                    new CanvasWidget { Size = new Vector2(0f, 0f) },
                    new StackPanelWidget {
                        Children = { new LabelWidget { Text = "A GAME BY CANDYRUFUSGAMES", FontScale = 0.75f } },
                        HorizontalAlignment = WidgetAlignment.Center
                    },
                    new CanvasWidget { Size = new Vector2(0f, float.PositiveInfinity) }
                }
            };
            UniformSpacingPanelWidget panel2 = new() { Direction = LayoutDirection.Horizontal, HorizontalAlignment = WidgetAlignment.Center };
            CanvasWidget canvasWidget = new();
            ClickableWidget1 = new ClickableWidget { HorizontalAlignment = WidgetAlignment.Stretch, VerticalAlignment = WidgetAlignment.Stretch };
            canvasWidget.Children.Add(ClickableWidget1);
            canvasWidget.Children.Add(
                new StackPanelWidget {
                    Direction = LayoutDirection.Vertical,
                    HorizontalAlignment = WidgetAlignment.Center,
                    Margin = new Vector2(30f, 0f),
                    IsHitTestVisible = false,
                    Children = {
                        new RectangleWidget {
                            Subtexture = new Subtexture(Textures.Gui.SurvivalcraftIcon, Vector2.Zero, Vector2.One),
                            Size = new Vector2(96f, 96f),
                            FillColor = Color.White,
                            OutlineColor = Color.Transparent,
                            HorizontalAlignment = WidgetAlignment.Center
                        },
                        new CanvasWidget { Size = new Vector2(0f, 15f) },
                        new LabelWidget {
                            Text = "SURVIVALCRAFT\n(free demo)",
                            Color = Colors.ForeDim,
                            FontScale = 0.75f,
                            TextAnchor = TextAnchor.Center,
                            HorizontalAlignment = WidgetAlignment.Center
                        }
                    }
                }
            );
            panel2.Children.Add(canvasWidget);
            CanvasWidget canvasWidget2 = new();
            ClickableWidget2 = new ClickableWidget { HorizontalAlignment = WidgetAlignment.Stretch, VerticalAlignment = WidgetAlignment.Stretch };
            canvasWidget2.Children.Add(ClickableWidget2);
            canvasWidget2.Children.Add(
                new StackPanelWidget {
                    Direction = LayoutDirection.Vertical,
                    HorizontalAlignment = WidgetAlignment.Center,
                    Margin = new Vector2(30f, 0f),
                    IsHitTestVisible = false,
                    Children = {
                        new RectangleWidget {
                            Subtexture = new Subtexture(Textures.Gui.Survivalcraft2Icon, Vector2.Zero, Vector2.One),
                            Size = new Vector2(96f, 96f),
                            FillColor = Color.White,
                            OutlineColor = Color.Transparent,
                            HorizontalAlignment = WidgetAlignment.Center
                        },
                        new CanvasWidget { Size = new Vector2(0f, 15f) },
                        new LabelWidget {
                            Text = "SURVIVALCRAFT 2\n",
                            Color = Colors.ForeDim,
                            FontScale = 0.75f,
                            TextAnchor = TextAnchor.Center,
                            HorizontalAlignment = WidgetAlignment.Center
                        }
                    }
                }
            );
            panel2.Children.Add(canvasWidget2);
            CanvasWidget canvasWidget3 = new();
            ClickableWidget3 = new ClickableWidget { HorizontalAlignment = WidgetAlignment.Stretch, VerticalAlignment = WidgetAlignment.Stretch };
            canvasWidget3.Children.Add(ClickableWidget3);
            canvasWidget3.Children.Add(
                new StackPanelWidget {
                    Direction = LayoutDirection.Vertical,
                    HorizontalAlignment = WidgetAlignment.Center,
                    Margin = new Vector2(30f, 0f),
                    IsHitTestVisible = false,
                    Children = {
                        new RectangleWidget {
                            Subtexture = new Subtexture(Textures.Gui.BugsIcon, Vector2.Zero, Vector2.One),
                            Size = new Vector2(96f, 96f),
                            FillColor = Color.White,
                            OutlineColor = Color.Transparent,
                            HorizontalAlignment = WidgetAlignment.Center
                        },
                        new CanvasWidget { Size = new Vector2(0f, 15f) },
                        new LabelWidget {
                            Text = "BUGS ATTACK\n",
                            Color = Colors.ForeDim,
                            FontScale = 0.75f,
                            TextAnchor = TextAnchor.Center,
                            HorizontalAlignment = WidgetAlignment.Center
                        }
                    }
                }
            );
            panel2.Children.Add(canvasWidget3);
            panel1.Children.Add(panel2);
            panel1.Children.Add(new CanvasWidget { Size = new Vector2(0f, float.PositiveInfinity) });
            panel1.Children.Add(
                new StackPanelWidget {
                    HorizontalAlignment = WidgetAlignment.Center,
                    Children = {
                        new LinkWidget { Text = "GET SUPPORT OR CONTACT US", FontScale = 0.75f, Color = Colors.High, Url = "kaalus.wordpress.com" }
                    }
                }
            );
            panel1.Children.Add(new CanvasWidget { Size = new Vector2(0f, float.PositiveInfinity) });
            OkButton = new BevelledButtonWidget { Text = "OK", Size = new Vector2(200f, 60f), HorizontalAlignment = WidgetAlignment.Center };
            panel1.Children.Add(OkButton);
            panel1.Children.Add(new CanvasWidget { Size = new Vector2(0f, 5f) });
            obj[3] = panel1;
            Children.Add(obj);
        }

        public override void Update() {
            for (int i = 0; i < Rectangles.Length; i++) {
                if (Rectangles[i] != null) {
                    float x = (float)MathUtils.Remainder(Time.RealTime, 10000.0) + i * 1000;
                    Rectangles[i].RenderTransform = Matrix.CreateTranslation(new Vector3(-Rectangles[i].ActualSize / 2f, 0f))
                        * Matrix.CreateRotationZ(6.28f * SimplexNoise.OctavedNoise(x, 0.25f, 4, 2f, 0.5f) + 3.14f)
                        * Matrix.CreateTranslation(new Vector3(Rectangles[i].ActualSize / 2f, 0f));
                }
            }
            if (ClickableWidget1 != null) {
                _ = ClickableWidget1.IsClicked;
            }
            if (ClickableWidget2 != null) {
                _ = ClickableWidget2.IsClicked;
            }
            if (ClickableWidget3 != null) {
                _ = ClickableWidget3.IsClicked;
            }
            if (OkButton.IsClicked) {
                ScreensManager.SwitchScreen("RCMainMenu");
            }
        }
    }
}