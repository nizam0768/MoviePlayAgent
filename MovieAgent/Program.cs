using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

class Program
{
    static void Main()
    {
        Console.WriteLine("🤖 Local AI Agent Started");
        Console.WriteLine("Type command (example: play harry potter)");
        Console.WriteLine("Type 'exit' to quit");

        while (true)
        {
            Console.Write("\n> ");
            var input = Console.ReadLine()?.ToLower();

            if (string.IsNullOrWhiteSpace(input))
                continue;

            if (input == "exit")
                break;

            HandleCommand(input);
        }
    }

    static void HandleCommand(string command)
    {
        if (command.StartsWith("play"))
        {
            var movieName = command.Replace("play", "").Trim();
            PlayMovie(movieName);
        }
        else
        {
            Console.WriteLine("❌ Unknown command");
        }
    }

    static void PlayMovie(string movieKeyword)
    {
        string movieDirectory =
            @"F:\HF -I\Harry Potter 1-7\HARRY POTTER 1"; // Provide your folder directiory containing movie.

        var files = Directory.GetFiles(movieDirectory);

        foreach (var file in files)
        {
            if (!IsVideoFile(file))
                continue;

            var normalizedFileName = Normalize(Path.GetFileName(file));

            if (normalizedFileName.Contains(Normalize(movieKeyword)))
            {
                Console.WriteLine($"🎬 Playing: {Path.GetFileName(file)}");

                Process.Start(new ProcessStartInfo
                {
                    FileName = file,
                    UseShellExecute = true
                });

                return;
            }
        }

        Console.WriteLine("❌ Movie not found");
    }

    static bool IsVideoFile(string file)
    {
        return file.EndsWith(".mkv", StringComparison.OrdinalIgnoreCase) ||
               file.EndsWith(".mp4", StringComparison.OrdinalIgnoreCase) ||
               file.EndsWith(".avi", StringComparison.OrdinalIgnoreCase);
    }

    static string Normalize(string text)
    {
        return Regex.Replace(text.ToLower(), @"[^a-z0-9]", "");
    }
}
