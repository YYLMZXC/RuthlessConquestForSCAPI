using Engine;
using Engine.OldSerialization;
using Game;
using System.Collections.Generic;

namespace RuthlessConquest {
    public class SpecialEventsModule : Module {
        public int NextEventStep;
        public int LastEventStep;
        public bool FirstEventHappened;
        public const string fName = "RCSpecialEventsModule";

        public SpecialEventsModule(Game game) : base(game) { }

        public override void Serialize(InputArchive archive) {
            archive.Serialize("NextEventStep", ref NextEventStep);
        }

        public override void Serialize(OutputArchive archive) {
            archive.Serialize("NextEventStep", NextEventStep);
        }

        public void Step() {
            if (NextEventStep == 0) {
                LastEventStep = StepModule.StepIndex;
                NextEventStep = StepModule.StepIndex + Game.CreationParameters.SpecialEventsPeriod * StepModule.Random.Int(20, 40) / 10 * 60;
            }
            if (SettingsManager.DisplayMoreNotices) {
                if (FirstEventHappened) {
                    if (StepModule.StepIndex - LastEventStep == Game.CreationParameters.SpecialEventsPeriod * 15 / 10 * 60 - 1) {
                        Game.Screen.MessagesListWidget.AddMessage(
                            string.Format(LanguageControl.Get(fName, "5"), Game.CreationParameters.SpecialEventsPeriod * 5 / 10),
                            Color.LightGray,
                            true
                        );
                    }
                }
                else {
                    if (StepModule.StepIndex - LastEventStep == Game.CreationParameters.SpecialEventsPeriod * 20 / 10 * 60 - 1) {
                        Game.Screen.MessagesListWidget.AddMessage(
                            string.Format(LanguageControl.Get(fName, "5"), Game.CreationParameters.SpecialEventsPeriod * 20 / 10),
                            Color.LightGray,
                            true
                        );
                    }
                }
            }
            if (StepModule.StepIndex >= NextEventStep) {
                if (StepModule.Random.Int() % 2 == 0) {
                    SendAliens();
                }
                else {
                    SendReinforcements();
                }
                FirstEventHappened = true;
                LastEventStep = StepModule.StepIndex;
                NextEventStep = StepModule.StepIndex + Game.CreationParameters.SpecialEventsPeriod * StepModule.Random.Int(15, 20) / 10 * 60;
            }
        }

        public void SendAliens() {
            int num = MathUtils.Clamp(StepModule.Random.Int(PlanetsModule.Planets.Count / 12, PlanetsModule.Planets.Count / 6), 1, 5);
            // 手动遍历替代LINQ查询，减少中间对象和闭包分配
            List<Faction> factions = new List<Faction>();
            for (int i = 0; i < PlayersModule.Players.Count; i++)
            {
                Player p = PlayersModule.Players[i];
                if (p.Status == FactionStatus.Undecided)
                {
                    factions.Add(p.Faction);
                }
            }
            if (factions.Count <= 0) {
                return;
            }
            // 按派系强度降序排序
            factions.Sort((a, b) => GetFactionStrength(b).CompareTo(GetFactionStrength(a)));
            Faction faction = factions[0];
            DynamicArray<Planet> dynamicArray2 = new();
            for (int i = 0; i < 1000; i++) {
                if (dynamicArray2.Count >= num) {
                    break;
                }
                Planet planet = PlanetsModule.Planets[StepModule.Random.Int(PlanetsModule.Planets.Count)];
                if (planet.Faction == faction
                    && planet.SizeClass >= 1
                    && !dynamicArray2.Contains(planet)
                    && PlanetsModule.GetFactionPlanetsCount(faction) - dynamicArray2.Count - 1 > dynamicArray2.Count) {
                    dynamicArray2.Add(planet);
                }
            }
            if (dynamicArray2.Count <= 0) {
                return;
            }
            int factionStrength = GetFactionStrength(faction);
            // 手动遍历替代Where().Sum()
            int num2 = 0;
            for (int i = 0; i < factions.Count; i++)
            {
                if (factions[i] != faction)
                {
                    num2 += GetFactionStrength(factions[i]);
                }
            }
            num2 /= (factions.Count - 1);
            int num3 = factionStrength * Game.CreationParameters.AliensFactors.X / 100;
            int num4 = -num2 * Game.CreationParameters.AliensFactors.Y / 100;
            int z = Game.CreationParameters.AliensFactors.Z;
            int num5 = MathUtils.Clamp(num3 + num4 + z, 150, 700);
            int totalShipsCount = 0;
            foreach (Planet item in dynamicArray2) {
                int shipsCount = num5 / dynamicArray2.Count;
                totalShipsCount += shipsCount;
                ShipsModule.SendOutsideShips(Faction.Neutral, item, shipsCount);
            }
            Game.Screen.AliensAttackMessageWidget.SetMessage(
                SettingsManager.DisplayMoreNotices ? string.Format(LanguageControl.Get(fName, "3"), totalShipsCount) : LanguageControl.Get(fName, "1")
            );
            AudioManager.PlaySound(Sounds.Aliens, false);
        }

        public void SendReinforcements() {
            // 手动遍历替代LINQ查询，减少中间对象和闭包分配
            List<Faction> factions = new List<Faction>();
            for (int i = 0; i < PlayersModule.Players.Count; i++)
            {
                Player p = PlayersModule.Players[i];
                if (p.Status == FactionStatus.Undecided)
                {
                    factions.Add(p.Faction);
                }
            }
            if (factions.Count >= 2) {
                // 按派系强度升序排序
                factions.Sort((a, b) => GetFactionStrength(a).CompareTo(GetFactionStrength(b)));
                Faction faction = factions[0];
                // 手动遍历替代Where().ToDynamicArray()
                DynamicArray<Planet> dynamicArray2 = new DynamicArray<Planet>();
                for (int i = 0; i < PlanetsModule.Planets.Count; i++)
                {
                    Planet p = PlanetsModule.Planets[i];
                    if (p.Faction == faction)
                    {
                        dynamicArray2.Add(p);
                    }
                }
                Planet destination = dynamicArray2.Count <= 0
                    ? PlanetsModule.Planets[StepModule.Random.Int(PlanetsModule.Planets.Count)]
                    : dynamicArray2[StepModule.Random.Int(dynamicArray2.Count)];
                int factionStrength = GetFactionStrength(faction);
                // 手动遍历替代Where().Sum()
                int num = 0;
                for (int i = 0; i < factions.Count; i++)
                {
                    if (factions[i] != faction)
                    {
                        num += GetFactionStrength(factions[i]);
                    }
                }
                num /= (factions.Count - 1);
                int num2 = factionStrength * Game.CreationParameters.ReinforcementsFactors.X / 100;
                int num3 = -num * Game.CreationParameters.ReinforcementsFactors.Y / 100;
                int z = Game.CreationParameters.ReinforcementsFactors.Z;
                int shipsCount = MathUtils.Clamp(num2 + num3 + z, 150, 700);
                ShipsModule.SendOutsideShips(faction, destination, shipsCount);
                Game.Screen.ReinforcementsMessageWidget.SetMessage(
                    faction,
                    SettingsManager.DisplayMoreNotices ? string.Format(LanguageControl.Get(fName, "4"), shipsCount) : LanguageControl.Get(fName, "2")
                );
                AudioManager.PlaySound(Sounds.Reinforcements, false);
            }
        }

        public int GetFactionStrength(Faction faction) {
            int period = Game.CreationParameters.PlanetValue * 60;
            // 手动遍历替代Sum()，减少闭包分配
            HashSet<Planet> planets = PlanetsModule.FactionOwnPlanets[(int)faction];
            int sum = 0;
            foreach (Planet p in planets)
            {
                sum += p.ShipsCount + period / p.ProductionPeriod + p.Satellites.Count * Game.CreationParameters.SatelliteValue;
            }
            return ShipsModule.FactionOwnShips[(int)faction] + sum;
        }
    }
}