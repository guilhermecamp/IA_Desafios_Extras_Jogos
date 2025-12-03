using System.Text.Json;
using ML_2025.Models;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using System.Collections.Generic;

namespace ML_2025.Services
{
    public static class FeedbackLogger
    {
        private static readonly object _fileLock = new object();

        public static void AppendAllRequest(IWebHostEnvironment env, InputLogEntry entry)
        {
            var pasta = Path.Combine(env.ContentRootPath, "App_Data");
            Directory.CreateDirectory(pasta);
            var filePath = Path.Combine(pasta, "all_requests.json");

            lock (_fileLock)
            {
                List<InputLogEntry> historico;
                if (File.Exists(filePath))
                {
                    try
                    {
                        var existing = File.ReadAllText(filePath);
                        historico = JsonSerializer.Deserialize<List<InputLogEntry>>(existing) ?? new List<InputLogEntry>();
                    }
                    catch
                    {
                        historico = new List<InputLogEntry>();
                    }
                }
                else
                {
                    historico = new List<InputLogEntry>();
                }

                historico.Add(entry);
                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(filePath, JsonSerializer.Serialize(historico, options));
            }
        }

        public static void AppendUsefulRequest(IWebHostEnvironment env, InputLogEntry entry)
        {
            var pasta = Path.Combine(env.ContentRootPath, "App_Data");
            Directory.CreateDirectory(pasta);
            var filePath = Path.Combine(pasta, "useful_requests.json");

            lock (_fileLock)
            {
                List<InputLogEntry> historico;
                if (File.Exists(filePath))
                {
                    try
                    {
                        var existing = File.ReadAllText(filePath);
                        historico = JsonSerializer.Deserialize<List<InputLogEntry>>(existing) ?? new List<InputLogEntry>();
                    }
                    catch
                    {
                        historico = new List<InputLogEntry>();
                    }
                }
                else
                {
                    historico = new List<InputLogEntry>();
                }

                historico.Add(entry);
                var options = new JsonSerializerOptions { WriteIndented = true };
                File.WriteAllText(filePath, JsonSerializer.Serialize(historico, options));
            }
        }
    }
}
