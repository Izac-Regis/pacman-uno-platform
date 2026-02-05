using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using PacManUno.Models;
using Windows.Storage;

namespace PacManUno.Services
{
    public static class ScoreService
    {
        private const string FileName = "scores.json";
        private static readonly System.Threading.SemaphoreSlim _fileLock = new System.Threading.SemaphoreSlim(1, 1);

        public static async Task<List<ScoreEntry>> LoadScoresAsync()
        {
            await _fileLock.WaitAsync();
            try
            {
                return await LoadScoresInternalAsync();
            }
            finally
            {
                _fileLock.Release();
            }
        }

        public static async Task SaveScoreAsync(string name, int score)
        {
            await _fileLock.WaitAsync();
            try
            {
                var scores = await LoadScoresInternalAsync();
                scores.Add(new ScoreEntry { Name = name, Score = score, Date = DateTime.Now });

                var topScores = scores.OrderByDescending(s => s.Score).Take(10).ToList();
                string json = JsonSerializer.Serialize(topScores, new JsonSerializerOptions { WriteIndented = true });

                StorageFolder localFolder = ApplicationData.Current.LocalFolder;
                StorageFile file = await localFolder.CreateFileAsync(FileName, CreationCollisionOption.OpenIfExists);
                await FileIO.WriteTextAsync(file, json);
            }
            finally
            {
                _fileLock.Release();
            }
        }

        private static async Task<List<ScoreEntry>> LoadScoresInternalAsync()
        {
            StorageFolder localFolder = ApplicationData.Current.LocalFolder;
            StorageFile? directoryFile;

            try
            {
                directoryFile = await localFolder.GetFileAsync(FileName);
            }
            catch (System.IO.FileNotFoundException)
            {
                directoryFile = null;
            }

            if (directoryFile == null)
            {
                try
                {
                    var uri = new Uri("ms-appx:///Assets/scores.json");
                    directoryFile = await StorageFile.GetFileFromApplicationUriAsync(uri);
                    await directoryFile.CopyAsync(localFolder, FileName, NameCollisionOption.ReplaceExisting);
                    directoryFile = await localFolder.GetFileAsync(FileName);
                }
                catch
                {
                    return new List<ScoreEntry>();
                }
            }

            try
            {
                string json = await FileIO.ReadTextAsync(directoryFile);
                return JsonSerializer.Deserialize<List<ScoreEntry>>(json) ?? new List<ScoreEntry>();
            }
            catch
            {
                return new List<ScoreEntry>();
            }
        }
    }
}

