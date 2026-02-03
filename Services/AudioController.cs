using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Media;

namespace PacMan.Services
{
    public static class AudioController
    {
        private static readonly Dictionary<string, MediaPlayer> _players = new Dictionary<string, MediaPlayer>();
        private static readonly Dictionary<string, string> _soundFiles = new Dictionary<string, string>
        {
            { "waka", "Eating-The-Pac-dots.wav" },
            { "start", "Start-Music.wav" },
            { "eat_ghost", "Eating-The-Ghost.wav" },
            { "death", "Fail.wav" },
            { "eat_fruit", "Eating-The-Fruit.wav" }
        };

        public static bool IsMuted { get; private set; } = false;

        public static void ToggleMute()
        {
            IsMuted = !IsMuted;
            foreach (var player in _players.Values)
            {
                player.IsMuted = IsMuted;
            }
        }

        public static void PlayLoop(string alias)
        {
            var player = GetPlayer(alias);
            if (player != null)
            {
                player.MediaEnded -= LoopMedia; 
                player.MediaEnded += LoopMedia;
                player.Play();
            }
        }

        private static void LoopMedia(object sender, EventArgs e)
        {
            if (sender is MediaPlayer player)
            {
                player.Position = TimeSpan.Zero;
                player.Play();
            }
        }

        public static void PlayEffect(string alias)
        {
            var player = GetPlayer(alias);
            if (player != null)
            {
                player.Position = TimeSpan.Zero;
                player.Play();
            }
        }

        public static void Stop(string alias)
        {
            if (_players.ContainsKey(alias))
            {
                _players[alias].Stop();
            }
        }

        private static MediaPlayer GetPlayer(string alias)
        {
            if (!_soundFiles.ContainsKey(alias)) return null;

            if (!_players.ContainsKey(alias))
            {
                var player = new MediaPlayer();
                var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds", _soundFiles[alias]);
                if (File.Exists(path))
                {
                    player.Open(new Uri(path));
                    player.IsMuted = IsMuted;
                    _players[alias] = player;
                }
            }
            return _players[alias];
        }
    }
}
