using System;
using System.Collections.Generic;
using System.Linq;
using Engine;
using Engine.Graphics;

namespace RuthlessConquest {
    public class PlanetsModule : Module {
        public DynamicArray<Planet> publicPlanets = [];

        //public DynamicArray<Satellite> publicSatellites = [];
        public DynamicArray<Planet> TmpPlanetsList = []; //Selected and reachable planets
        public HashSet<Planet>[] FactionOwnPlanets = new HashSet<Planet>[7];
        public int[] FactionOwnSatelliteCount = new int[7];
        public HashSet<Planet> SpecialPlanets = [];

        public ReadOnlyList<Planet> Planets => new(publicPlanets);
        //public ReadOnlyList<Satellite> Satellites => new(publicSatellites);

        public PlanetsModule(Game game) : base(game) {
            /*game.EntityAdded += delegate(Entity e) {
                if (e is Planet item) {
                    publicPlanets.Add(item);
                }
                else if (e is Satellite item2) {
                    if (publicSatellites.TryGetValue(item2.Planet, out HashSet<Satellite> satellites)) {
                        satellites.Add(item2);
                    }
                    else {
                        publicSatellites.Add(item2.Planet, [item2]);
                    }
                }
            };
            game.EntityRemoved += delegate(Entity e) {
                if (e is Planet item3) {
                    publicPlanets.Remove(item3);
                }
                else if (e is Satellite item4) {
                    if (publicSatellites.TryGetValue(item4.Planet, out HashSet<Satellite> satellites2)) {
                        satellites2.Remove(item4);
                    }
                }
            };*/
            for (int i = 0; i < 7; i++) {
                FactionOwnPlanets[i] = [];
            }
        }

        public Planet PickPlanet(Vector2 screenPoint) {
            Vector2 v = Vector2.Transform(screenPoint, CameraModule.ScreenToWorldMatrix);
            foreach (Planet planet in Planets) {
                if (Vector2.Distance(v, new Vector2(planet.Position)) <= planet.Radius * 1.4f) {
                    return planet;
                }
            }
            return null;
        }

        public void Step() {
            foreach (Planet planet in Planets) {
                planet.Step();
            }
            foreach (Planet planet in Planets) {
                foreach (Satellite satellite in planet.Satellites) {
                    satellite.Step();
                }
            }
        }

        public void Draw(Color colorTransform) {
            foreach (Planet planet in Planets) {
                planet.ShowRangeDisc = false;
                planet.ShowHighlight = false;
            }
            TmpPlanetsList.Clear();
            TmpPlanetsList.AddRange(Planets.Where(p => p.IsSelected));
            FindReachablePlanetsSet(TmpPlanetsList);
            foreach (Planet tmpPlanets in TmpPlanetsList) {
                tmpPlanets.ShowHighlight = true;
                if (tmpPlanets.Faction == PlayersModule.ControllingPlayer.Faction) {
                    tmpPlanets.ShowRangeDisc = true;
                }
            }
            foreach (Planet planet2 in Planets) {
                planet2.DrawPlanet(colorTransform);
            }
            foreach (Planet planet in Planets) {
                foreach (Satellite satellite in planet.Satellites) {
                    satellite.Draw(colorTransform);
                }
            }
            foreach (Planet planet3 in Planets) {
                planet3.DrawOverlays(colorTransform);
            }
            CameraModule.PrimitivesRenderer.Flush(CameraModule.WorldToScreenMatrix * PrimitivesRenderer2D.ViewportMatrix());
        }

        public void FindReachablePlanetsSet(DynamicArray<Planet> set) {
            if (PlayersModule.ControllingPlayer == null) {
                return;
            }
            for (int i = 0; i < set.Count; i++) {
                Planet planet = set[i];
                if (planet.Faction != PlayersModule.ControllingPlayer.Faction) {
                    continue;
                }
                foreach (Planet planet2 in Planets) {
                    if (ShipsModule.TestReachability(planet2.Position, planet.Position)
                        && !set.Contains(planet2)) {
                        set.Add(planet2);
                    }
                }
            }
        }

        public int GetFactionPlanetsCount(Faction faction) {
            return Planets.Where(p => p.Faction == faction).Count();
        }

        public int GetFactionProductionPercentage(Faction faction) {
            int num = 0;
            int num2 = 0;
            foreach (Planet planet in Planets) {
                if (planet.ProductionPeriod > 0) {
                    if (planet.Faction == faction) {
                        num += 10000 / planet.ProductionPeriod;
                    }
                    num2 += 10000 / planet.ProductionPeriod;
                }
            }
            if (num2 <= 0) {
                return 0;
            }
            return 100 * num / num2;
        }

        public void CreatePlanets() {
            Random random = new(MathUtils.Hash(Game.CreationParameters.Seed));
            Point2 worldSize = Game.WorldSize;
            DynamicArray<Point2> shifts = [];
            for (int i = -1000; i <= 1000; i += 100) {
                for (int j = -1000; j <= 1000; j += 100) {
                    shifts.Add((X: i, Y: j));
                }
            }
            shifts = shifts.OrderBy(s => 1000L * IntMath.LengthSquared(s) + shifts.IndexOf(s)).ToDynamicArray();
            DynamicArray<Rectangle> forbiddenUISpaces = [
                (Left: 0, Top: 0, Width: worldSize.X, Height: worldSize.Y / 12),
                (Left: 0, Top: worldSize.Y * 15 / 16, Width: worldSize.X, Height: worldSize.Y / 16)
            ];
            int testR = 550;
            DynamicArray<Point2> dynamicArray = [];
            DynamicArray<Rectangle> dynamicArray2 = [];
            for (int k = 0; k < 1000; k++) {
                dynamicArray2.Clear();
                bool flag = k >= 900;
                int num = !flag ? random.Int(1, 2) : 0;
                for (int l = 0; l < num; l++) {
                    dynamicArray2.Add(
                        (Left: worldSize.X * random.Int(0, 70) / 100, Top: worldSize.Y * random.Int(0, 70) / 100,
                            Width: worldSize.X * random.Int(25, 32) / 100, Height: worldSize.Y * random.Int(25, 32) / 100)
                    );
                }
                int num2 = !flag ? 5 : 0;
                for (int m = 0; m < num2; m++) {
                    dynamicArray2.Add(
                        (Left: worldSize.X * random.Int(0, 80) / 100, Top: worldSize.Y * random.Int(0, 80) / 100,
                            Width: worldSize.X * random.Int(12, 22) / 100, Height: worldSize.Y * random.Int(12, 22) / 100)
                    );
                }
                bool num3 = dynamicArray2.Any(r => r.Intersection((Left: 0, Top: 0, Width: 3200, Height: 1800)));
                bool flag2 = dynamicArray2.Any(r => r.Intersection((Left: worldSize.X - 3200, Top: 0, Width: 3200, Height: 1800)));
                bool flag3 = dynamicArray2.Any(r => r.Intersection((Left: worldSize.X - 3200, Top: worldSize.Y - 1800, Width: 3200, Height: 1800)));
                bool flag4 = dynamicArray2.Any(r => r.Intersection((Left: 0, Top: worldSize.Y - 1800, Width: 3200, Height: 1800)));
                if ((!num3 && !flag3)
                    || (!flag2 && !flag4)) {
                    break;
                }
            }
            for (int n = 0; n < Game.CreationParameters.PlanetsCount; n++) {
                for (int num4 = 0; num4 < 10000; num4++) {
                    int x = MathUtils.Max(7000 - num4, 1300);
                    int num5 = Game.CreationParameters.ShipRange * 99 / 100;
                    x = MathUtils.Min(x, num5 - 300);
                    bool flag5 = num4 > 9500;
                    Point2 position = new(random.Int(testR, worldSize.X - testR), random.Int(testR, worldSize.Y - testR));
                    int num6 = dynamicArray.Count > 0 ? dynamicArray.Min(p => IntMath.ApproxDistance(p, position)) : 0;
                    if ((dynamicArray.Count == 0 || (num6 >= x && num6 <= num5))
                        && !forbiddenUISpaces.Any(r => r.Intersection(
                                (Left: position.X - testR, Top: position.Y - testR, Width: 2 * testR, Height: 2 * testR)
                            )
                        )
                        && (flag5
                            || !dynamicArray2.Any(r => r.Intersection(
                                    (Left: position.X - testR, Top: position.Y - testR, Width: 2 * testR, Height: 2 * testR)
                                )
                            ))) {
                        dynamicArray.Add(position);
                        break;
                    }
                }
            }
            foreach (Point2 item in shifts) {
                int num7 = int.MaxValue;
                int num8 = int.MaxValue;
                int num9 = int.MinValue;
                int num10 = int.MinValue;
                foreach (Point2 item2 in dynamicArray) {
                    num7 = Math.Min(num7, item2.X);
                    num8 = Math.Min(num8, item2.Y);
                    num9 = Math.Max(num9, item2.X);
                    num10 = Math.Max(num10, item2.Y);
                }
                Point2 point = new Point2(num7 + num9, num8 + num10) / 2;
                Point2 actualShift = worldSize / 2 - point + item;
                IEnumerable<Point2> source = dynamicArray.Select(p => p + actualShift);
                if (!source.Any(p => forbiddenUISpaces.Any(r => r.Intersection(
                                (Left: p.X - testR, Top: p.Y - testR, Width: 2 * testR, Height: 2 * testR)
                            )
                        )
                    )) {
                    dynamicArray = source.ToDynamicArray();
                    break;
                }
            }
            DynamicArray<Point2> playerPositions = [
                dynamicArray.OrderByDescending(p => IntMath.ApproxDistance(p, worldSize / 2)).ToArray()[random.Int(0, dynamicArray.Count / 3)]
            ];
            for (int num11 = 1; num11 < Game.CreationParameters.Factions.Count; num11++) {
                int num12 = dynamicArray.Max(p1 => playerPositions.Min(p2 => IntMath.ApproxDistance(p1, p2)));
                int num13 = random.Int(num12 * 8 / 10, num12);
                foreach (Point2 position2 in dynamicArray) {
                    if (!playerPositions.Contains(position2)
                        && playerPositions.Min(p => IntMath.ApproxDistance(p, position2)) >= num13) {
                        playerPositions.Add(position2);
                        break;
                    }
                }
            }
            DynamicArray<Point2> dynamicArray3 = [];
            for (int num14 = 0; num14 < Game.CreationParameters.SpecialPlanetsCount; num14++) {
                Point2? point2 = null;
                int num15 = 0;
                foreach (Point2 position3 in dynamicArray) {
                    if (!playerPositions.Contains(position3)
                        && !dynamicArray3.Contains(position3)) {
                        int num16 = playerPositions.Min(p => IntMath.ApproxDistance(p, position3));
                        int x2 = dynamicArray3.Count > 0 ? dynamicArray3.Min(p => IntMath.ApproxDistance(p, position3)) : int.MaxValue;
                        int num17 = MathUtils.Min(2 * num16, x2);
                        if (!point2.HasValue
                            || num17 > num15) {
                            point2 = position3;
                            num15 = num17;
                        }
                    }
                }
                if (point2.HasValue) {
                    dynamicArray3.Add(point2.Value);
                }
            }
            int num18 = 0;
            for (int num19 = 0; num19 < dynamicArray.Count; num19++) {
                Faction faction = playerPositions.Contains(dynamicArray[num19]) ? Game.CreationParameters.Factions[num18++] : Faction.Neutral;
                bool flag6 = dynamicArray3.Contains(dynamicArray[num19]);
                int num20 = IntMath.Length(100 * (dynamicArray[num19] - Game.WorldSize / 2) / (IntMath.Length(Game.WorldSize) / 2));
                int num21 = num20 < 25 ? 700 :
                    num20 >= 45 ? 70 : 350;
                int num22;
                int shipsCount;
                if (faction != Faction.Neutral) {
                    num22 = 2;
                    shipsCount = 100;
                }
                else {
                    num22 = random.Int(1000) < num21 ? 2 : random.Int(0, 1);
                    if (flag6) {
                        shipsCount = random.Int(60, 100);
                    }
                    else {
                        int min = 1 + 9 * num22;
                        int max = 15 + 9 * num22;
                        shipsCount = MathUtils.Max(random.Int(min, max) * Game.CreationParameters.NeutralsPopulationFactor / 100, 1);
                    }
                }
                Planet planet = new(dynamicArray[num19], faction, num22, shipsCount, flag6);
                Game.AddEntity(planet);
                if (flag6) {
                    Game.AddEntity(new Satellite(planet, -1));
                    if (random.Int() % 5 == 0) {
                        Game.AddEntity(new Satellite(planet, -1));
                    }
                }
            }
        }
    }
}