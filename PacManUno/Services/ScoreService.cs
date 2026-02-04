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

        public static async Task<List<ScoreEntry>> LoadScoresAsync()
        {
            StorageFolder localFolder = ApplicationData.Current.LocalFolder;
            StorageFile directoryFile;

            // Try to get from local storage first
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
                // Fallback to embedded asset
                try
                {
                    var uri = new Uri("ms-appx:///Assets/scores.json");
                    directoryFile = await StorageFile.GetFileFromApplicationUriAsync(uri);

                    // Copy to local folder for future writes
                    // But maybe we only copy if we want to save? 
                    // Let's copy it now to ensure it exists for saving.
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

        public static async Task SaveScoreAsync(string name, int score)
        {
            var scores = await LoadScoresAsync();
            scores.Add(new ScoreEntry { Name = name, Score = score, Date = DateTime.Now });

            // Sort by score descending and keep top 10
            var topScores = scores.OrderByDescending(s => s.Score).Take(10).ToList();

            string json = JsonSerializer.Serialize(topScores, new JsonSerializerOptions { WriteIndented = true });

            StorageFolder localFolder = ApplicationData.Current.LocalFolder;
            StorageFile file = await localFolder.CreateFileAsync(FileName, CreationCollisionOption.OpenIfExists);
            await FileIO.WriteTextAsync(file, json);
        }
    }
}
