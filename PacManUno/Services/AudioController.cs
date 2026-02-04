using Windows.Media.Core;
using Windows.Media.Playback;
using System.Collections.Generic;
using System.IO;

namespace PacManUno.Services
{
    public static class AudioController
    {
        private static readonly MediaPlayer _effectPlayer = new MediaPlayer();
        private static readonly MediaPlayer _musicPlayer = new MediaPlayer();
        private static readonly MediaPlayer _ambientPlayer = new MediaPlayer();
        private static readonly MediaPlayer _ghostPlayer = new MediaPlayer();
        private static readonly Dictionary<string, MediaSource> _sourceCache = new Dictionary<string, MediaSource>();

        public static bool IsMuted { get; private set; } = false;

        private static MediaSource? GetMediaSource(string assetName)
        {
            if (_sourceCache.TryGetValue(assetName, out var source))
            {
                return source;
            }

            try
            {
                
                var msAppxUri = new Uri($"ms-appx:///Assets/Sounds/{assetName}");
                var newSource = MediaSource.CreateFromUri(msAppxUri);
                _sourceCache[assetName] = newSource;
                return newSource;
            }
            catch 
            {
                try
                {
                    
                    var localPath = Path.Combine(AppContext.BaseDirectory, "Assets", "Sounds", assetName);
                    if (File.Exists(localPath))
                    {
                        var uri = new Uri(localPath);
                        var newSource = MediaSource.CreateFromUri(uri);
                        _sourceCache[assetName] = newSource;
                        return newSource;
                    }
                }
                catch { }
            }
            return null;
        }

        public static void PlayEffect(string effectName)
        {
            if (IsMuted) return;
            var source = GetMediaSource(effectName);
            if (source != null)
            {
                _effectPlayer.Source = source;
                _effectPlayer.Play();
            }
        }

        public static void PlayMusic(string musicName)
        {
            if (IsMuted) return;
            var source = GetMediaSource(musicName);
            if (source != null)
            {
                if (_musicPlayer.Source != source)
                {
                    _musicPlayer.Source = source;
                    _musicPlayer.IsLoopingEnabled = true;
                    _musicPlayer.Play();
                }
                else
                {
                    
                    _musicPlayer.PlaybackSession.Position = TimeSpan.Zero;
                    if (_musicPlayer.PlaybackSession.PlaybackState != MediaPlaybackState.Playing)
                    {
                        _musicPlayer.Play();
                    }
                }
            }
        }

        public static void PlayAmbient(string ambientName)
        {
            if (IsMuted) return;
            var source = GetMediaSource(ambientName);
            if (source != null)
            {
                if (_ambientPlayer.Source != source)
                {
                    _ambientPlayer.Source = source;
                    _ambientPlayer.IsLoopingEnabled = true;
                    _ambientPlayer.Play();
                }
                else if (_ambientPlayer.PlaybackSession.PlaybackState != MediaPlaybackState.Playing)
                {
                    _ambientPlayer.Play();
                }
            }
        }

        public static void PlayGhostSound(string soundName)
        {
            if (IsMuted) return;
            var source = GetMediaSource(soundName);
            if (source != null)
            {
                if (_ghostPlayer.Source != source)
                {
                    _ghostPlayer.Source = source;
                    _ghostPlayer.IsLoopingEnabled = true;
                    _ghostPlayer.Play();
                }
                else if (_ghostPlayer.PlaybackSession.PlaybackState != MediaPlaybackState.Playing)
                {
                    _ghostPlayer.Play();
                }
            }
        }

        public static void StopAmbient()
        {
            try
            {
                _ambientPlayer.Pause();
            }
            catch { }
        }

        public static void StopGhostSound()
        {
            try
            {
                _ghostPlayer.Pause();
            }
            catch { }
        }

        public static void StopMusic()
        {
            try
            {
                _musicPlayer.Pause();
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
                _effectPlayer.Source = null;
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
                _effectPlayer.Source = null;
            }
            else
            {
                if (!string.IsNullOrEmpty(musicToRestart))
                {
                    PlayMusic(musicToRestart);
                }
                else
                {
                    _musicPlayer.Play();
                }
                
                if (_ambientPlayer.Source != null) _ambientPlayer.Play();
                if (_ghostPlayer.Source != null) _ghostPlayer.Play();
            }
        }
    }
}

