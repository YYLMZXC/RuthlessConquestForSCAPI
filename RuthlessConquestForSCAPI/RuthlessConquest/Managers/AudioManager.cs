using System.Collections.Generic;
using System.Runtime.InteropServices;
using Engine;
using Engine.Audio;

namespace RuthlessConquest {
    public static class AudioManager {
        public struct LastPlayedData {
            public double Time;

            public float Volume;
        }

        // Pre-allocated dictionary with initial capacity to reduce resizing
        public static Dictionary<SoundBuffer, LastPlayedData> LastPlayedTime = new(16);

        public static void PlaySound(SoundBuffer soundBuffer, bool avoidRepetition, float volume = 1f, float pitch = 1f, float pan = 0f) {
            float num = volume * global::Game.SettingsManager.SoundsVolume;
            if (num <= 0f) {
                return;
            }
            if (avoidRepetition) {
                // Use indexer for single lookup instead of TryGetValue + indexer assignment
                ref LastPlayedData value = ref CollectionsMarshal.GetValueRefOrAddDefault(LastPlayedTime, soundBuffer, out bool exists);
                if (Time.FrameStartTime > value.Time + 0.03
                    || num > value.Volume) {
                    value.Time = Time.FrameStartTime;
                    value.Volume = num;
                    new Sound(soundBuffer, num, pitch, pan, false, true).Play();
                }
            }
            else {
                new Sound(soundBuffer, num, pitch, pan, false, true).Play();
            }
        }
    }
}