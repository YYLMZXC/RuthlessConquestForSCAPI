using System;
using Engine;

namespace RuthlessConquest {
    public struct StructPlanet : IEquatable<StructPlanet> {
        public Point2 Position;
        public Faction Faction;
        public int SizeClass;
        public int ShipsCount;
        public bool IsSpecial;
        public int SatellitesCount;

        public StructPlanet(Point2 position, Faction faction, int sizeClass, int shipsCount, bool isSpecial, int satellitesCount) {
            Position = position;
            Faction = faction;
            SizeClass = sizeClass;
            ShipsCount = shipsCount;
            IsSpecial = isSpecial;
            SatellitesCount = satellitesCount;
        }

        public bool Equals(StructPlanet other) => Position.Equals(other.Position)
            && Faction == other.Faction
            && SizeClass == other.SizeClass
            && ShipsCount == other.ShipsCount
            && IsSpecial == other.IsSpecial
            && SatellitesCount == other.SatellitesCount;

        public override bool Equals(object obj) => obj is StructPlanet other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Position, (int)Faction, SizeClass, ShipsCount, IsSpecial, SatellitesCount);

        public static bool operator ==(StructPlanet left, StructPlanet right) => left.Equals(right);

        public static bool operator !=(StructPlanet left, StructPlanet right) => !left.Equals(right);
    }
}