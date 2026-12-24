using System.IO;
using System.Media;

namespace Otaku_Greed
{
    /// <summary>
    /// How a sound is played.
    /// </summary>
    internal enum AudioPlayMode
    {
        /// <summary>Play the sound and wait until it is finished before carrying on.</summary>
        WaitToComplete = 0,

        /// <summary>Play the sound once while the game carries on.</summary>
        Background = 1,

        /// <summary>Play the sound over and over while the game carries on.</summary>
        BackgroundLoop = 2
    }

    /// <summary>
    /// Plays the music and sound cues of the game. Only one sound plays at a time:
    /// starting a new sound stops the one that was playing.
    /// </summary>
    internal static class Audio
    {
        private static SoundPlayer sound;

        public static void Play(Stream stream, AudioPlayMode playMode)
        {
            SoundPlayer player = new SoundPlayer(stream);

            if (sound != null)
            {
                sound.Stop();
            }

            sound = player;

            switch (playMode)
            {
                case AudioPlayMode.Background:
                    sound.Play();
                    break;
                case AudioPlayMode.WaitToComplete:
                    sound.PlaySync();
                    break;
                case AudioPlayMode.BackgroundLoop:
                    sound.PlayLooping();
                    break;
            }
        }

        public static void Stop()
        {
            // stopping any SoundPlayer stops whatever sound is currently playing
            new SoundPlayer().Stop();
        }
    }
}
