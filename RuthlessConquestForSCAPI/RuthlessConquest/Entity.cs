namespace RuthlessConquest {
    public class Entity : GameMember {
        /// <summary>
        /// Index in Game.publicEntities for O(1) removal.
        /// </summary>
        public int EntityIndex = -1;

        public virtual void OnAdded() { }

        public virtual void OnRemoved() { }
    }
}