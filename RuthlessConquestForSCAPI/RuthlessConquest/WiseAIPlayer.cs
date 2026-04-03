using System;
using System.Collections.Generic;
using Engine;
using Engine.OldSerialization;

namespace RuthlessConquest {
    public class WiseAIPlayer : Player {
        public class AttackPlan : ISerializable {
            public Planet Target;

            public int ReinforcementsCount;

            public int ShipsAvailable;

            public int Distance;

            public long ScoreStrength;

            public long ScoreStrategy;

            public DynamicArray<AttackRoute> AttackRoutes = new();

            public void Serialize(InputArchive archive) {
                archive.Serialize("Target", ref Target);
                archive.Serialize("ReinforcementsCount", ref ReinforcementsCount);
                archive.Serialize("ShipsAvailable", ref ShipsAvailable);
                archive.Serialize("Distance", ref Distance);
                archive.Serialize("ScoreStrength", ref ScoreStrength);
                archive.Serialize("ScoreStrategy", ref ScoreStrategy);
                archive.Serialize("AttackRoutes", ref AttackRoutes);
            }

            public void Serialize(OutputArchive archive) {
                archive.Serialize("Target", Target);
                archive.Serialize("ReinforcementsCount", ReinforcementsCount);
                archive.Serialize("ShipsAvailable", ShipsAvailable);
                archive.Serialize("Distance", Distance);
                archive.Serialize("ScoreStrength", ScoreStrength);
                archive.Serialize("ScoreStrategy", ScoreStrategy);
                archive.Serialize("AttackRoutes", AttackRoutes);
            }
        }

        public class AttackRoute : ISerializable {
            public Planet Source;

            public int Ships;

            public void Serialize(InputArchive archive) {
                archive.Serialize("Source", ref Source);
                archive.Serialize("Ships", ref Ships);
            }

            public void Serialize(OutputArchive archive) {
                archive.Serialize("Source", Source);
                archive.Serialize("Ships", Ships);
            }
        }

        public int Level;

        public int NextStep;

        public AttackPlan BestStrategyPlan;

        // Reusable buffers to avoid GC pressure from LINQ allocations
        private readonly List<Planet> _myPlanetsBuffer = new();
        private readonly List<Planet> _enemyPlanetsBuffer = new();
        private readonly List<Planet> _enemyOnlyPlanetsBuffer = new();

        public WiseAIPlayer() { }

        public WiseAIPlayer(PlayerDescription playerDescription, int level) : base(playerDescription) => Level = level;

        public override void Serialize(InputArchive archive) {
            base.Serialize(archive);
            archive.Serialize("Level", ref Level);
            archive.Serialize("NextStep", ref NextStep);
            archive.Serialize("BestStrategyPlan", ref BestStrategyPlan);
        }

        public override void Serialize(OutputArchive archive) {
            base.Serialize(archive);
            archive.Serialize("Level", Level);
            archive.Serialize("NextStep", NextStep);
            archive.Serialize("BestStrategyPlan", BestStrategyPlan);
        }

        public override void Draw(Color colorTransform) { }

        public override void Step() {
            base.Step();
            int num;
            int num2;
            switch (Level) {
                case 0:
                    num = 180;
                    num2 = 1;
                    break;
                case 1:
                    num = 120;
                    num2 = 2;
                    break;
                case 2:
                    num = 60;
                    num2 = 3;
                    break;
                default: throw new InvalidOperationException("Invalid level");
            }
            if (BestStrategyPlan != null
                && BestStrategyPlan.Target.Faction == Faction) {
                BestStrategyPlan = null;
            }
            if (StepModule.StepIndex >= NextStep) {
                NextStep = StepModule.StepIndex + StepModule.Random.Int(num / 2, num);
                for (int i = 0; i < num2; i++) {
                    Move();
                }
                Attack();
                Satellite();
            }
        }

        /// <summary>
        /// Fills planet buffers with pre-filtered lists, avoiding LINQ allocations.
        /// </summary>
        private void FillPlanetBuffers() {
            _myPlanetsBuffer.Clear();
            _enemyPlanetsBuffer.Clear();
            _enemyOnlyPlanetsBuffer.Clear();

            foreach (var p in PlanetsModule.Planets) {
                if (p.Faction == Faction) {
                    _myPlanetsBuffer.Add(p);
                } else {
                    _enemyPlanetsBuffer.Add(p);
                    if (p.Faction != Faction.Neutral) {
                        _enemyOnlyPlanetsBuffer.Add(p);
                    }
                }
            }
        }

        public void Move() {
            if (Game.CreationParameters.ShipRange > 20000) {
                return;
            }
            FillPlanetBuffers();
            if (_myPlanetsBuffer.Count <= 0) {
                return;
            }
            int num = 0;
            Planet planet = null;
            int num2 = 0;
            DynamicArray<Planet> dynamicArray = null;
            for (int i = 0; i < 100; i++) {
                Planet source = _myPlanetsBuffer[StepModule.Random.Int(_myPlanetsBuffer.Count)];
                Planet target = _myPlanetsBuffer[StepModule.Random.Int(_myPlanetsBuffer.Count)];
                if (source == target
                    || source.ShipsCount < 8) {
                    continue;
                }
                int routeDistance = RouteFinderModule.GetRouteDistance(source, target);
                if (routeDistance <= 0) {
                    continue;
                }
                // Replace LINQ Sum with for loop
                int num3 = 0;
                for (int j = 0; j < _enemyOnlyPlanetsBuffer.Count; j++) {
                    var ep = _enemyOnlyPlanetsBuffer[j];
                    if (ShipsModule.TestReachability(ep.Position, source.Position)) {
                        num3 += ep.ShipsCount;
                    }
                }
                int num4 = source.ShipsCount - num3 * 7 / 10;
                if (num4 < 8) {
                    continue;
                }
                int num5 = SafeMin(20000, _enemyOnlyPlanetsBuffer, source);
                int num6 = SafeMin(20000, _enemyOnlyPlanetsBuffer, target);
                int num7 = 100 * (num5 - num6) / routeDistance;
                if (BestStrategyPlan != null) {
                    if (HasAttackRouteFrom(BestStrategyPlan, target)) {
                        num7 += 60;
                    }
                    if (HasAttackRouteFrom(BestStrategyPlan, source)) {
                        num7 -= 1000;
                    }
                }
                if (source.ShipsCount >= target.MaxShipsCount * 9 / 10) {
                    num7 += 25;
                }
                if (target.ShipsCount >= target.MaxShipsCount * 9 / 10) {
                    num7 -= target.CanLaunchSatellite(true) ? 25 : 50;
                }
                if (source.SizeClass == 0
                    && target.SizeClass != 0) {
                    num7 += 5;
                }
                if (num7 > num) {
                    DynamicArray<Planet> dynamicArray2 = RouteFinderModule.FindRoute(source, target, false);
                    if (dynamicArray2.Count > 0) {
                        num = num7;
                        planet = source;
                        dynamicArray = dynamicArray2;
                        num2 = num4;
                    }
                }
            }
            if (num > 10
                && planet != null
                && dynamicArray != null
                && num2 > 0) {
                ShipsModule.SendShips(planet, dynamicArray, num2, Faction.None);
            }
        }

        /// <summary>
        /// Checks if an attack plan has a route from the specified planet.
        /// </summary>
        private static bool HasAttackRouteFrom(AttackPlan plan, Planet source) {
            for (int i = 0; i < plan.AttackRoutes.Count; i++) {
                if (plan.AttackRoutes[i].Source == source) {
                    return true;
                }
            }
            return false;
        }

        public void Attack() {
            int num;
            int num2;
            switch (Level) {
                case 0:
                    num = 15;
                    num2 = 100;
                    break;
                case 1:
                    num = 5;
                    num2 = 80;
                    break;
                case 2:
                    num = 3;
                    num2 = 60;
                    break;
                default: throw new InvalidOperationException("Invalid level");
            }
            FillPlanetBuffers();
            Faction faction = FindStrongestEnemyFaction();
            if (_myPlanetsBuffer.Count <= 0
                || _enemyPlanetsBuffer.Count <= 0) {
                return;
            }
            // Precompute planets that have our ships en route to avoid O(ships × planets) complexity
            HashSet<Planet> planetsWithEnRouteShips = new HashSet<Planet>();
            foreach (var ship in ShipsModule.Ships) {
                if (ship.Faction == Faction) {
                    foreach (var planet in ship.Route) {
                        planetsWithEnRouteShips.Add(planet);
                    }
                }
            }
            DynamicArray<AttackPlan> dynamicArray = new();
            foreach (Planet ep in _enemyPlanetsBuffer) {
                if (planetsWithEnRouteShips.Contains(ep)) {
                    continue;
                }
                int num3 = SafeMinDistance(20000, _myPlanetsBuffer, ep.Position) + 3000;
                AttackPlan plan = new() { Target = ep };
                foreach (Planet item in _myPlanetsBuffer) {
                    if (!ShipsModule.TestReachability(item.Position, ep.Position)) {
                        continue;
                    }
                    int num4 = IntMath.ApproxDistance(ep.Position, item.Position);
                    if (num4 <= num3) {
                        int num5 = SafeMinRouteDistanceExcluding(20000, _enemyOnlyPlanetsBuffer, ep);
                        int num6 = MathUtils.Clamp(100 * num5 / 5000, 50, 100);
                        int num7 = item.ShipsCount * num6 / 100;
                        plan.ShipsAvailable += num7;
                        plan.AttackRoutes.Add(new AttackRoute { Source = item, Ships = num7 });
                        plan.Distance = MathUtils.Max(plan.Distance, num4);
                    }
                }
                if (plan.AttackRoutes.Count > 0) {
                    // Calculate reinforcements without LINQ
                    int reinforcements = 0;
                    for (int i = 0; i < _enemyPlanetsBuffer.Count; i++) {
                        var p = _enemyPlanetsBuffer[i];
                        if (p != ep && ShipsModule.TestReachability(p.Position, ep.Position)) {
                            reinforcements += p.ShipsCount;
                        }
                    }
                    plan.ReinforcementsCount = reinforcements;
                    dynamicArray.Add(plan);
                }
            }
            foreach (AttackPlan plan2 in dynamicArray) {
                int num8 = SafeMinRouteDistanceByFaction(20000, _enemyOnlyPlanetsBuffer, plan2.Target);
                int num9 = plan2.Target.ShipsCount + plan2.ReinforcementsCount / 5;
                int satelliteCount = plan2.Target.Satellites.Count;
                for (int i = 0; i < satelliteCount; i++) {
                    num9 = num9 * 3 / 2 + 15;
                }
                plan2.ScoreStrength += MathUtils.Min(100 * plan2.ShipsAvailable / (num9 + 1), 1000);
                plan2.ScoreStrategy = 1L;
                plan2.ScoreStrategy += 10000 / (plan2.Target.ShipsCount + plan2.ReinforcementsCount / 5 + 1);
                plan2.ScoreStrategy *= 10000L;
                plan2.ScoreStrategy /= plan2.Target.ProductionPeriod + 50;
                plan2.ScoreStrategy *= 1000L;
                plan2.ScoreStrategy /= 1000 + plan2.Distance;
                if (plan2.Target.Faction == Faction.Neutral) {
                    plan2.ScoreStrategy = plan2.ScoreStrategy * 80 / 100;
                }
                if (plan2.Target.IsSpecial) {
                    plan2.ScoreStrategy *= 2L;
                }
                plan2.ScoreStrategy *= 2 + plan2.AttackRoutes.Count;
                for (int j = 0; j < satelliteCount; j++) {
                    plan2.ScoreStrategy = plan2.ScoreStrategy * 9 / 10;
                }
                if (Level > 0) {
                    plan2.ScoreStrategy *= 1000 + num8;
                    if (plan2.Target.Faction == faction) {
                        plan2.ScoreStrategy = plan2.ScoreStrategy * 15 / 10;
                    }
                }
            }
            BestStrategyPlan = FindMaxByScoreStrategy(dynamicArray);
            AttackPlan attackPlan = FindMaxByStrengthStrategy(dynamicArray);
            if (attackPlan == null) {
                return;
            }
            bool flag = attackPlan.Target.Faction == Faction.Neutral;
            int num10 = flag ? 5 : 25;
            int num11 = 100 * attackPlan.ShipsAvailable / (attackPlan.Target.ShipsCount + num10);
            if (attackPlan.Target.DefenceFactor > 0) {
                num11 = num11 * attackPlan.Target.DefenceFactor / 100;
            }
            int attackSatCount = attackPlan.Target.Satellites.Count;
            for (int k = 0; k < attackSatCount; k++) {
                num11 = num11 * 2 / 3;
            }
            if (num11 <= 0) {
                return;
            }
            int num12 = flag ? 100 : 120;
            int num13 = num11 < 80 ? 2 * num :
                num11 < num12 ? 6 * num :
                num11 >= 200 ? 500 : 250;
            if (StepModule.Random.Int(1000) >= num13) {
                return;
            }
            foreach (AttackRoute attackRoute in attackPlan.AttackRoutes) {
                DynamicArray<Planet> dynamicArray2 = RouteFinderModule.FindRoute(attackRoute.Source, attackPlan.Target, true);
                if (dynamicArray2.Count > 0) {
                    int num14 = MathUtils.Min(attackRoute.Ships * 100 / num11, attackRoute.Ships);
                    int num15 = (attackRoute.Ships - num14) * num2 / 100;
                    int count = MathUtils.Clamp(num14 + num15, 0, attackRoute.Ships);
                    ShipsModule.SendShips(attackRoute.Source, dynamicArray2, count, Faction.None);
                }
            }
            if (BestStrategyPlan == attackPlan) {
                BestStrategyPlan = null;
            }
        }

        /// <summary>
        /// Finds the attack plan with the highest ScoreStrategy without LINQ allocations.
        /// </summary>
        private static AttackPlan FindMaxByScoreStrategy(DynamicArray<AttackPlan> plans) {
            AttackPlan best = null;
            long bestScore = long.MinValue;
            for (int i = 0; i < plans.Count; i++) {
                if (plans[i].ScoreStrategy > bestScore) {
                    bestScore = plans[i].ScoreStrategy;
                    best = plans[i];
                }
            }
            return best;
        }

        /// <summary>
        /// Finds the attack plan with the highest ScoreStrength * ScoreStrategy without LINQ allocations.
        /// </summary>
        private static AttackPlan FindMaxByStrengthStrategy(DynamicArray<AttackPlan> plans) {
            AttackPlan best = null;
            long bestScore = long.MinValue;
            for (int i = 0; i < plans.Count; i++) {
                long score = plans[i].ScoreStrength * plans[i].ScoreStrategy;
                if (score > bestScore) {
                    bestScore = score;
                    best = plans[i];
                }
            }
            return best;
        }

        public void Satellite() {
            Planet planet = null;
            int num = 0;
            FillPlanetBuffers();
            Faction faction = FindStrongestEnemyFaction();
            foreach (Planet planet2 in _myPlanetsBuffer) {
                if (planet2.CanLaunchSatellite(false)
                    && planet2.ShipsCount > planet2.GetSatelliteCost() + 70) {
                    // Count reachable enemy planets without LINQ
                    int x = 0;
                    for (int i = 0; i < _enemyOnlyPlanetsBuffer.Count; i++) {
                        var ep = _enemyOnlyPlanetsBuffer[i];
                        if (ShipsModule.TestReachability(planet2.Position, ep.Position)) {
                            x++;
                        }
                    }
                    bool num2 = IntMath.ApproxLength(100 * (planet2.Position - Game.WorldSize / 2) / (Game.WorldSize / 2)) < 60;
                    int num3 = 10 * MathUtils.Min(x, 4);
                    if (num2) {
                        num3 *= 2;
                    }
                    if (planet2.Faction == faction) {
                        num3 *= 2;
                    }
                    if (num3 > num) {
                        planet = planet2;
                        num = num3;
                    }
                }
            }
            planet?.LaunchSatellite();
        }

        public Faction FindStrongestEnemyFaction() {
            int num = -1;
            Faction result = Faction.Neutral;
            Faction faction = Faction.Faction1;
            while (faction <= Faction.Faction6) {
                if (faction != Faction) {
                    int num2 = 0;
                    // Use for loop instead of LINQ
                    foreach (var p in PlanetsModule.Planets) {
                        if (p.Faction == faction && p.ProductionPeriod > 0) {
                            num2 += 10000 / p.ProductionPeriod;
                        }
                    }
                    if (num2 > num) {
                        num = num2;
                        result = faction;
                    }
                }
                Faction faction2 = faction + 1;
                faction = faction2;
            }
            return result;
        }

        /// <summary>
        /// Finds minimum distance from a planet to any planet in the list.
        /// </summary>
        private static int SafeMinDistance(int initial, List<Planet> planets, Point2 position) {
            int result = initial;
            for (int i = 0; i < planets.Count; i++) {
                int dist = IntMath.ApproxDistance(planets[i].Position, position);
                if (dist < result) {
                    result = dist;
                }
            }
            return result;
        }

        /// <summary>
        /// Finds minimum route distance from a planet to any planet in the list, excluding a specific planet.
        /// </summary>
        private int SafeMinRouteDistanceExcluding(int initial, List<Planet> planets, Planet exclude) {
            int result = initial;
            for (int i = 0; i < planets.Count; i++) {
                var p = planets[i];
                if (p != exclude) {
                    int dist = RouteFinderModule.GetRouteDistance(exclude, p);
                    if (dist < result) {
                        result = dist;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Finds minimum route distance to planets with different faction than the target.
        /// </summary>
        private int SafeMinRouteDistanceByFaction(int initial, List<Planet> planets, Planet target) {
            int result = initial;
            for (int i = 0; i < planets.Count; i++) {
                var p = planets[i];
                if (p.Faction != target.Faction) {
                    int dist = RouteFinderModule.GetRouteDistance(target, p);
                    if (dist < result) {
                        result = dist;
                    }
                }
            }
            return result;
        }

        /// <summary>
        /// Finds minimum route distance from a source planet to any planet in the list.
        /// </summary>
        private int SafeMin(int initial, List<Planet> planets, Planet source) {
            int result = initial;
            for (int i = 0; i < planets.Count; i++) {
                int dist = RouteFinderModule.GetRouteDistance(source, planets[i]);
                if (dist < result) {
                    result = dist;
                }
            }
            return result;
        }
    }
}