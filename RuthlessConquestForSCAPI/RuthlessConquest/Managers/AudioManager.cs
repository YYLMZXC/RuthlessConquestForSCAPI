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

        // Cleanup configuration
        const int MaxDictionarySize = 256; // Maximum entries before forced cleanup
        const double CleanupInterval = 30.0; // Cleanup check interval in seconds
        const double EntryExpirationTime = 60.0; // Time after which entries expire

        static double _lastCleanupTime;

        public static void PlaySound(SoundBuffer soundBuffer, bool avoidRepetition, float volume = 1f, float pitch = 1f, float pan = 0f) {
            float num = volume * global::Game.SettingsManager.SoundsVolume;
            if (num <= 0f) {
                return;
            }

            // Periodic cleanup check
            TryCleanup();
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

        /// <summary>
        /// Periodically cleans up old entries to prevent memory leaks.
        /// Called automatically during PlaySound.
        /// </summary>
        static void TryCleanup() {
            double currentTime = Time.FrameStartTime;

            // Only check at intervals to avoid performance impact
            if (currentTime < _lastCleanupTime + CleanupInterval
                && LastPlayedTime.Count < MaxDictionarySize) {
                return;
            }
            _lastCleanupTime = currentTime;

            // Remove expired entries (not played recently)
            if (LastPlayedTime.Count > 0) {
                double expirationThreshold = currentTime - EntryExpirationTime;
                List<SoundBuffer> toRemove = null;
                foreach (KeyValuePair<SoundBuffer, LastPlayedData> kvp in LastPlayedTime) {
                    if (kvp.Value.Time < expirationThreshold) {
                        toRemove ??= new List<SoundBuffer>();
                        toRemove.Add(kvp.Key);
                    }
                }
                if (toRemove != null) {
                    foreach (SoundBuffer key in toRemove) {
                        LastPlayedTime.Remove(key);
                    }
                }
            }
        }

        /// <summary>
        /// Forces immediate cleanup of all expired entries.
        /// Can be called manually when needed (e.g., scene changes).
        /// </summary>
        public static void ForceCleanup() {
            _lastCleanupTime = Time.FrameStartTime;
            if (LastPlayedTime.Count > 0) {
                double expirationThreshold = Time.FrameStartTime - EntryExpirationTime;
                List<SoundBuffer> toRemove = null;
                foreach (KeyValuePair<SoundBuffer, LastPlayedData> kvp in LastPlayedTime) {
                    if (kvp.Value.Time < expirationThreshold) {
                        toRemove ??= new List<SoundBuffer>();
                        toRemove.Add(kvp.Key);
                    }
                }
                if (toRemove != null) {
                    foreach (SoundBuffer key in toRemove) {
                        LastPlayedTime.Remove(key);
                    }
                }
            }
        }

        /// <summary>
        /// Clears all cached audio data. Use for scene transitions or memory pressure situations.
        /// </summary>
        public static void ClearCache() {
            LastPlayedTime.Clear();
            _lastCleanupTime = 0;
        }
    }
}