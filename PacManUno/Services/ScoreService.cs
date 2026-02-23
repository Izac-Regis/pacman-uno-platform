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
            return await LoadScoresInternalAsync();
        }

        public static async Task SaveScoreAsync(string name, int score)
        {
            try
            {
                var scores = await LoadScoresInternalAsync();
                scores.Add(new ScoreEntry { Name = name, Score = score, Date = DateTime.Now });

                var topScores = scores.OrderByDescending(s => s.Score).Take(4).ToList();
                string json = JsonSerializer.Serialize(topScores, new JsonSerializerOptions { WriteIndented = true });

                StorageFolder localFolder = ApplicationData.Current.LocalFolder;
                StorageFile file = await localFolder.CreateFileAsync(FileName, CreationCollisionOption.ReplaceExisting);
                await FileIO.WriteTextAsync(file, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Erro ao salvar scores: " + ex.Message);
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
                return new List<ScoreEntry>();
            }

            try
            {
                string json = await FileIO.ReadTextAsync(directoryFile);
                return JsonSerializer.Deserialize<List<ScoreEntry>>(json) ?? new List<ScoreEntry>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Erro ao carregar scores: " + ex.Message);
                return new List<ScoreEntry>();
            }
        }
    }
}

