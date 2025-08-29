using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Game;

namespace RuthlessConquest {
    public class OrderDialog : ListSelectionDialog {
        public class OrderWidget : StackPanelWidget {
            public HumanPlayer Player { get; }

            public Planet TargetPlanet { get; }

            public IEnumerable<Planet> SelectedPlanets { get; }

            public int OrderIndex { get; }

            public LabelWidget Label1 { get; }

            public LabelWidget Label2 { get; }

            public OrderWidget(HumanPlayer player, Planet targetPlanet, IEnumerable<Planet> selectedPlanets, int orderIndex) {
                HorizontalAlignment = WidgetAlignment.Center;
                VerticalAlignment = WidgetAlignment.Center;
                Player = player;
                TargetPlanet = targetPlanet;
                SelectedPlanets = selectedPlanets;
                OrderIndex = orderIndex;
                Direction = LayoutDirection.Vertical;
                Children.Add(Label1 = new LabelWidget { HorizontalAlignment = WidgetAlignment.Center });
                Label2 = new LabelWidget { FontScale = 0.75f, Color = Colors.ForeDisabled, HorizontalAlignment = WidgetAlignment.Center };
                Children.Add(Label2);
            }

            public override void MeasureOverride(Vector2 parentAvailableSize) {
                IEnumerable<Planet> source = SelectedPlanets.Where(p => p != TargetPlanet);
                if (OrderIndex == 0) {
                    Label1.Text = "SEND ALL";
                    Label2.Text = $"{source.Sum(p => p.ShipsCount)} ships";
                }
                else if (OrderIndex == 1) {
                    Label1.Text = "SEND 20%";
                    Label2.Text = $"{MathUtils.Ceiling(source.Sum(p => p.ShipsCount) * 0.2f)} ships";
                }
                else if (OrderIndex == 2) {
                    Label1.Text = "CONTINUOUS";
                    Label2.Text = "Sends ships as they are produced";
                }
                else if (OrderIndex == 3) {
                    Label1.Text = "GIFT SHIPS...";
                    Label2.Text = "Gift ships to another player";
                }
                else if (OrderIndex == 4) {
                    Label1.Text = TargetPlanet.Satellites.Count() == 0 ? "LAUNCH 1st SATELLITE" : "LAUNCH 2nd SATELLITE";
                    Label1.Color = TargetPlanet.CanLaunchSatellite(false) ? Colors.Fore : Colors.ForeDisabled;
                    Label2.Text = $"Costs {TargetPlanet.GetSatelliteCost()} ships";
                }
                base.MeasureOverride(parentAvailableSize);
            }
        }

        public HumanPlayer Player;

        public Planet TargetPlanet;

        public OrderDialog(HumanPlayer player, Planet targetPlanet, IEnumerable<Planet> selectedPlanets) : base(
            "Issue Order",
            CreateItems(player, targetPlanet, selectedPlanets),
            68f,
            o => new OrderWidget(player, targetPlanet, selectedPlanets, (int)o),
            null
        ) {
            OrderDialog orderDialog = this;
            SelectionColor = global::RuthlessConquest.Player.GetColor(player.Faction);
            Player = player;
            TargetPlanet = targetPlanet;
            ContentSize = new Vector2(420f, 300f);
            SelectionHandler = (Action<object>)Delegate.Combine(
                SelectionHandler,
                (Action<object>)delegate(object o) {
                    switch ((int)o) {
                        case 0: orderDialog.Player.IssueMoveOrder(orderDialog.TargetPlanet, selectedPlanets, 1f, Faction.None); break;
                        case 1: orderDialog.Player.IssueMoveOrder(orderDialog.TargetPlanet, selectedPlanets, 0.2f, Faction.None); break;
                        case 2: orderDialog.Player.IssueContinuousMoveOrder(orderDialog.TargetPlanet, selectedPlanets); break;
                        case 3:
                            DialogsManager.ShowDialog(null, new GiftOrderDialog(orderDialog.Player, orderDialog.TargetPlanet, selectedPlanets));
                            break;
                        case 4:
                            if (targetPlanet.CanLaunchSatellite(false)) {
                                orderDialog.Player.IssueLaunchSatelliteOrder(targetPlanet);
                            }
                            else {
                                player.Game.Screen.MessagesListWidget.AddMessage("Cannot launch satellite", Planet.GetColor(player.Faction), true);
                            }
                            break;
                    }
                }
            );
        }

        public static IEnumerable<int> CreateItems(HumanPlayer player, Planet targetPlanet, IEnumerable<Planet> selectedPlanets) {
            if (selectedPlanets.Where(p => p != targetPlanet).Count() > 0) {
                yield return 0;
                yield return 1;
                yield return 2;
                if (player.Faction != targetPlanet.Faction) {
                    yield return 3;
                }
            }
            if (player.Faction == targetPlanet.Faction
                && targetPlanet.CanLaunchSatellite(true)) {
                yield return 4;
            }
        }
    }
}