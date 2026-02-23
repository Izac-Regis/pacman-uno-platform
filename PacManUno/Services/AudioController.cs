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

        public static bool IsMuted { get; private set; } = false;

        static AudioController()
        {
            _musicPlayer.MediaEnded += (sender, args) =>
            {
                if (_isMusicPlaying && !IsMuted)
                {
                    sender.PlaybackSession.Position = TimeSpan.Zero;
                    sender.Play();
                }
            };

            _ambientPlayer.MediaEnded += (sender, args) =>
            {
                if (_isAmbientPlaying && !IsMuted)
                {
                    sender.PlaybackSession.Position = TimeSpan.Zero;
                    sender.Play();
                }
            };

            _ghostPlayer.MediaEnded += (sender, args) =>
            {
                if (_isGhostPlaying && !IsMuted)
                {
                    sender.PlaybackSession.Position = TimeSpan.Zero;
                    sender.Play();
                }
            };
        }

        private static MediaSource? GetMediaSource(string assetName)
        {
            try
            {
                var localPath = Path.Combine(AppContext.BaseDirectory, "Assets", "Sounds", assetName);
                if (File.Exists(localPath))
                {
                    var uri = new Uri(localPath);
                    return MediaSource.CreateFromUri(uri);
                }

                var msAppxUri = new Uri($"ms-appx:///Assets/Sounds/{assetName}");
                return MediaSource.CreateFromUri(msAppxUri);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Erro ao carregar som " + assetName + ": " + ex.Message);
                return null;
            }
        }

        private static bool _isMusicPlaying = false;
        private static bool _isAmbientPlaying = false;
        private static bool _isGhostPlaying = false;

        private static string _atualNomeMusica = "";
        private static string _atualNomeAmbiente = "";
        private static string _atualNomeFantasma = "";

        public static void TocarEfeito(string effectName)
        {
            if (IsMuted) return;
            var source = GetMediaSource(effectName);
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

        public static void TocarMusica(string musicName)
        {
            if (IsMuted) return;
            if (_isMusicPlaying && _atualNomeMusica == musicName) return;

            if (_atualNomeMusica != musicName)
            {
                var source = GetMediaSource(musicName);
                if (source != null)
                {
                    _musicPlayer.Source = source;
                    _musicPlayer.IsLoopingEnabled = true;
                    _atualNomeMusica = musicName;
                }
            }

            _musicPlayer.Play();
            _isMusicPlaying = true;
        }

        public static void TocarAmbiente(string ambientName)
        {
            if (IsMuted) return;

            if (_atualNomeAmbiente != ambientName)
            {
                var source = GetMediaSource(ambientName);
                if (source != null)
                {
                    _ambientPlayer.Source = source;
                    _ambientPlayer.IsLoopingEnabled = true;
                    _atualNomeAmbiente = ambientName;
                }
            }

            _ambientPlayer.Play();
            _isAmbientPlaying = true;
        }

        public static void TocarSomFantasma(string soundName)
        {
            if (IsMuted) return;
            if (_isGhostPlaying && _atualNomeFantasma == soundName) return;

            if (_atualNomeFantasma != soundName)
            {
                var source = GetMediaSource(soundName);
                if (source != null)
                {
                    _ghostPlayer.Source = source;
                    _ghostPlayer.IsLoopingEnabled = false;
                    _atualNomeFantasma = soundName;
                }
            }

            _ghostPlayer.Play();
            _isGhostPlaying = true;
        }

        public static void RepetirSomFantasma()
        {
            if (IsMuted || !_isGhostPlaying) return;

            var session = _ghostPlayer.PlaybackSession;
            if (session.PlaybackState != MediaPlaybackState.Playing)
            {
                _ghostPlayer.Play();
            }
            else if (session.NaturalDuration.TotalMilliseconds > 0)
            {
                if (session.Position.TotalMilliseconds >= session.NaturalDuration.TotalMilliseconds - 150)
                {
                    session.Position = TimeSpan.Zero;
                    _ghostPlayer.Play();
                }
            }
        }

        public static void PararAmbiente()
        {
            if (!_isAmbientPlaying) return;
            try
            {
                _ambientPlayer.Pause();
                _isAmbientPlaying = false;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Erro PararAmbiente: " + ex.Message); }
        }

        public static void PararSomFantasma()
        {
            if (!_isGhostPlaying) return;
            try
            {
                _ghostPlayer.Pause();
                _isGhostPlaying = false;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Erro PararSomFantasma: " + ex.Message); }
        }

        public static void PararMusica()
        {
            if (!_isMusicPlaying) return;
            try
            {
                _musicPlayer.Pause();
                _isMusicPlaying = false;
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Erro PararMusica: " + ex.Message); }
        }

        public static void LimparFontesDeAudio()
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

                _atualNomeMusica = "";
                _atualNomeAmbiente = "";
                _atualNomeFantasma = "";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Erro ao limpar audio: " + ex.Message);
            }
        }

        public static void AlternarMudo(string? musicToRestart = null)
        {
            IsMuted = !IsMuted;
            if (IsMuted)
            {
                PararMusica();
                PararAmbiente();
                PararSomFantasma();
                foreach (var p in _effectPlayers) p.Pause();
            }
            else
            {
                if (!string.IsNullOrEmpty(musicToRestart)) TocarMusica(musicToRestart);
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
