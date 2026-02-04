using System;
// using Windows.Media.Core;
// using Windows.Media.Playback;

namespace PacManUno.Services
{
    public static class AudioController
    {
        public static bool IsMuted { get; private set; } = false;

        public static void PlayEffect(string effectName)
        {
            if (IsMuted) return;
        }

        public static void ToggleMute()
        {
            IsMuted = !IsMuted;
        }
    }
}
