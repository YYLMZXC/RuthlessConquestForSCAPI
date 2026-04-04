using System.Collections.Generic;
using System.Linq;
using Engine;

namespace RuthlessConquest {
    public class RouteFinderModule : Module {
        public class AStar : AStar<Planet> {
            public RouteFinderModule RouteFinder;

            public Faction Faction;

            public Planet Destination;

            public DynamicArray<Planet> PlanetsForRoute;

            public override int Cost(Planet p1, Planet p2) {
                if (p2.Faction == Faction) {
                    return RouteFinder.GetDistance(p1, p2);
                }
                return 10 * RouteFinder.GetDistance(p1, p2);
            }

            public override int Heuristic(Planet p) => RouteFinder.GetDistance(p, Destination);

            public override void Neighbors(Planet p, DynamicArray<Planet> neighbors) {
                DynamicArray<Planet> cachedNeighbors = RouteFinder.PlanetNeighbors[p];
                for (int i = 0; i < cachedNeighbors.Count; i++) {
                    Planet neighbor = cachedNeighbors[i];
                    if (PlanetsForRoute == null
                        || PlanetsForRoute.Contains(neighbor)) {
                        neighbors.Add(neighbor);
                    }
                }
            }

            public override void StorageClear() {
                foreach (Planet planet in RouteFinder.PlanetsModule.Planets) {
                    planet.AStarStorage = null;
                }
            }

            public override void StorageAdd(Planet p, object data) {
                p.AStarStorage = data;
            }

            public override object StorageGet(Planet p) => p.AStarStorage;
        }

        public AStar A = new();

        public Dictionary<Planet, DynamicArray<Planet>> PlanetNeighbors = new();

        public int[,] DistanceMatrix;

        public Dictionary<Planet, int> PlanetToIndex = new();

        public Dictionary<(Planet, Planet), int> RouteDistances = new();

        public RouteFinderModule(Game game) : base(game) { }

        public int GetDistance(Planet p1, Planet p2) => DistanceMatrix[PlanetToIndex[p1], PlanetToIndex[p2]];

        public void CalculateNeighbors() {
            PlanetNeighbors.Clear();
            foreach (Planet planet in PlanetsModule.Planets) {
                DynamicArray<Planet> neighbors = new();
                foreach (Planet other in PlanetsModule.Planets) {
                    if (other != planet
                        && ShipsModule.TestReachability(planet.Position, other.Position)) {
                        neighbors.Add(other);
                    }
                }
                PlanetNeighbors[planet] = neighbors;
            }
        }

        public void CalculateDistanceMatrix() {
            int count = PlanetsModule.Planets.Count;
            DistanceMatrix = new int[count, count];
            PlanetToIndex.Clear();
            for (int i = 0; i < count; i++) {
                PlanetToIndex[PlanetsModule.Planets[i]] = i;
            }
            for (int i = 0; i < count; i++) {
                Planet p1 = PlanetsModule.Planets[i];
                DistanceMatrix[i, i] = 0;
                for (int j = i + 1; j < count; j++) {
                    Planet p2 = PlanetsModule.Planets[j];
                    int dist = IntMath.Distance(p1.Position, p2.Position);
                    DistanceMatrix[i, j] = dist;
                    DistanceMatrix[j, i] = dist;
                }
            }
        }

        public void FindRoute(DynamicArray<Planet> result, Planet start, Planet destination, IEnumerable<Planet> planets) {
            result.Clear();
            if (start == destination) {
                return;
            }
            // Lazy initialization of neighbors and distance matrix
            if (PlanetNeighbors.Count == 0) {
                CalculateNeighbors();
            }
            if (DistanceMatrix == null) {
                CalculateDistanceMatrix();
            }
            if (ShipsModule.TestReachability(start.Position, destination.Position)) {
                result.Add(destination);
                return;
            }
            DynamicArray<Planet> planetsArray = planets as DynamicArray<Planet>;
            if (planetsArray == null) {
                planetsArray = new DynamicArray<Planet>(planets);
            }
            A.RouteFinder = this;
            A.Faction = start.Faction;
            A.Destination = destination;
            A.PlanetsForRoute = planetsArray;
            if (A.FindPath(result, start)) {
                result.Reverse();
            }
            else {
                result.Clear();
            }
        }

        public DynamicArray<Planet> FindRoute(Planet start, Planet destination, IEnumerable<Planet> planets) {
            DynamicArray<Planet> result = new();
            FindRoute(result, start, destination, planets);
            return result;
        }

        public DynamicArray<Planet> FindRoute(Planet start, Planet destination, bool allowEnemyPlanets) {
            IEnumerable<Planet> planets;
            if (allowEnemyPlanets) {
                planets = PlanetsModule.Planets;
            }
            else {
                DynamicArray<Planet> dynamicArray = new(PlanetsModule.Planets.Where(p => p.Faction == start.Faction));
                if (!dynamicArray.Contains(destination)) {
                    dynamicArray.Add(destination);
                }
                planets = dynamicArray;
            }
            return FindRoute(start, destination, planets);
        }

        public int GetRouteDistance(Planet planet1, Planet planet2) {
            if (RouteDistances.Count == 0) {
                CalculateRouteDistances();
            }
            if (RouteDistances.TryGetValue((planet1, planet2), out int value)) {
                return value;
            }
            return int.MaxValue;
        }

        public void CalculateRouteDistances() {
            // Lazy initialization of neighbors and distance matrix
            if (PlanetNeighbors.Count == 0) {
                CalculateNeighbors();
            }
            if (DistanceMatrix == null) {
                CalculateDistanceMatrix();
            }
            DynamicArray<Planet> dynamicArray = new();
            int count = PlanetsModule.Planets.Count;
            for (int i = 0; i < count; i++) {
                Planet planet = PlanetsModule.Planets[i];
                RouteDistances[(planet, planet)] = 0;
                for (int j = i + 1; j < count; j++) {
                    Planet planet2 = PlanetsModule.Planets[j];

                    // Optimization: Skip A* if directly reachable
                    if (ShipsModule.TestReachability(planet.Position, planet2.Position)) {
                        int directDist = GetDistance(planet, planet2);
                        RouteDistances[(planet, planet2)] = directDist;
                        RouteDistances[(planet2, planet)] = directDist;
                        continue;
                    }
                    A.RouteFinder = this;
                    A.Faction = Faction.None;
                    A.Destination = planet2;
                    A.PlanetsForRoute = null;
                    dynamicArray.Clear();
                    if (A.FindPath(dynamicArray, planet)) {
                        dynamicArray.Add(planet);
                        int num = 0;
                        for (int k = 1; k < dynamicArray.Count; k++) {
                            num += GetDistance(dynamicArray[k - 1], dynamicArray[k]);
                        }
                        RouteDistances[(planet, planet2)] = num;
                        RouteDistances[(planet2, planet)] = num;
                    }
                    else {
                        RouteDistances[(planet, planet2)] = int.MaxValue;
                        RouteDistances[(planet2, planet)] = int.MaxValue;
                    }
                }
            }
        }
    }
}