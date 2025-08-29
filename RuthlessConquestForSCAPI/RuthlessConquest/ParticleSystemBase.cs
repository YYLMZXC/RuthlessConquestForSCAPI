using Engine;

namespace RuthlessConquest {
    public abstract class ParticleSystemBase {
        public Game Game { get; set; }

        public int Layer { get; set; }

        public abstract void Draw(CameraModule cameraModule, Color colorTransform);

        public abstract bool Run(float dt);
    }
}