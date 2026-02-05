using Windows.Media.Core;
using Windows.Media.Playback;
using System.Collections.Generic;
using System.IO;

namespace PacManUno.Services
{
    public static class AudioController
    {
        private static readonly List<MediaPlayer> _effectPlayers = new List<MediaPlayer>();
        private const int MaxEffectPlayers = 10;

        private static readonly MediaPlayer _musicPlayer = new MediaPlayer();
        private static readonly MediaPlayer _ambientPlayer = new MediaPlayer();
        private static readonly MediaPlayer _ghostPlayer = new MediaPlayer();
        private static readonly Dictionary<string, MediaSource> _sourceCache = new Dictionary<string, MediaSource>();

        public static bool IsMuted { get; private set; } = false;

        private static MediaSource? GetMediaSource(string assetName, bool useCache = true)
        {
            if (useCache && _sourceCache.TryGetValue(assetName, out var source))
            {
                return source;
            }

            try
            {
                var localPath = Path.Combine(AppContext.BaseDirectory, "Assets", "Sounds", assetName);
                if (File.Exists(localPath))
                {
                    var uri = new Uri(localPath);
                    var newSource = MediaSource.CreateFromUri(uri);
                    if (useCache) _sourceCache[assetName] = newSource;
                    return newSource;
                }

                var msAppxUri = new Uri($"ms-appx:///Assets/Sounds/{assetName}");
                var msAppxSource = MediaSource.CreateFromUri(msAppxUri);
                if (useCache) _sourceCache[assetName] = msAppxSource;
                return msAppxSource;
            }
            catch
            {
            }
            return null;
        }

        private static bool _isMusicPlaying = false;
        private static bool _isAmbientPlaying = false;
        private static bool _isGhostPlaying = false;

        public static void PlayEffect(string effectName)
        {
            if (IsMuted) return;
            var source = GetMediaSource(effectName, useCache: false);
            if (source != null)
            {
                MediaPlayer? player = _effectPlayers.Find(p => p.PlaybackSession.PlaybackState != MediaPlaybackState.Playing);

                if (player == null && _effectPlayers.Count < MaxEffectPlayers)
                {
                    player = new MediaPlayer();
                    _effectPlayers.Add(player);
                }

                if (player != null)
                {
                    player.Source = source;
                    player.Play();
                }
            }
        }

        public static void PlayMusic(string musicName)
        {
            if (IsMuted) return;
            if (_isMusicPlaying) return;

            var source = GetMediaSource(musicName, useCache: true);
            if (source != null)
            {
                if (_musicPlayer.Source != source)
                {
                    _musicPlayer.Source = source;
                    _musicPlayer.IsLoopingEnabled = true;
                }
                _musicPlayer.Play();
                _isMusicPlaying = true;
            }
        }

        public static void PlayAmbient(string ambientName)
        {
            if (IsMuted) return;

            var source = GetMediaSource(ambientName, useCache: true);
            if (source != null)
            {
                if (_ambientPlayer.Source != source)
                {
                    _ambientPlayer.Source = source;
                    _ambientPlayer.IsLoopingEnabled = true;
                }
                _ambientPlayer.Play();
                _isAmbientPlaying = true;
            }
        }

        public static void PlayGhostSound(string soundName)
        {
            if (IsMuted) return;
            if (_isGhostPlaying) return;

            var source = GetMediaSource(soundName, useCache: true);
            if (source != null)
            {
                if (_ghostPlayer.Source != source)
                {
                    _ghostPlayer.Source = source;
                    _ghostPlayer.IsLoopingEnabled = true;
                }
                _ghostPlayer.Play();
                _isGhostPlaying = true;
            }
        }

        public static void StopAmbient()
        {
            if (!_isAmbientPlaying) return;
            try
            {
                _ambientPlayer.Pause();
                _isAmbientPlaying = false;
            }
            catch { }
        }

        public static void StopGhostSound()
        {
            if (!_isGhostPlaying) return;
            try
            {
                _ghostPlayer.Pause();
                _isGhostPlaying = false;
            }
            catch { }
        }

        public static void StopMusic()
        {
            if (!_isMusicPlaying) return;
            try
            {
                _musicPlayer.Pause();
                _isMusicPlaying = false;
            }
            catch { }
        }

        public static void ClearSources()
        {
            try
            {
                _musicPlayer.Source = null;
                _ambientPlayer.Source = null;
                _ghostPlayer.Source = null;
                foreach (var p in _effectPlayers) p.Source = null;
                _effectPlayers.Clear();

                _isMusicPlaying = false;
                _isAmbientPlaying = false;
                _isGhostPlaying = false;
            }
            catch { }
        }

        public static void ToggleMute(string? musicToRestart = null)
        {
            IsMuted = !IsMuted;
            if (IsMuted)
            {
                StopMusic();
                StopAmbient();
                StopGhostSound();
                foreach (var p in _effectPlayers) p.Pause();
            }
            else
            {
                if (!string.IsNullOrEmpty(musicToRestart)) PlayMusic(musicToRestart);
                else
                {
                    _musicPlayer.Play();
                    _isMusicPlaying = true;
                }

                if (_ambientPlayer.Source != null)
                {
                    _ambientPlayer.Play();
                    _isAmbientPlaying = true;
                }
                if (_ghostPlayer.Source != null)
                {
                    _ghostPlayer.Play();
                    _isGhostPlaying = true;
                }
            }
        }
    }
}
