using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static CancellationTokenSource? cts = null;
    static Task<string>? currentTask = null;

    static async Task Main()
    {
        Console.WriteLine("Введіть текст для аналізу:");
        string inputText = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(inputText))
        {
            Console.WriteLine("Текст не може бути порожнім. Завершення.");
            return;
        }

        Console.WriteLine("Доступні команди:\nstart - почати/повторити аналіз\nstop - зупинити аналіз\nexit - вийти");

        while (true)
        {
            Console.Write("\nВведіть команду: ");
            string? command = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(command))
            {
                Console.WriteLine("Введено порожню команду.");
                continue;
            }

            command = command.Trim().ToLower();

            if (command == "exit")
            {
                StopAnalysis();
                Console.WriteLine("Вихід з програми...");
                break;
            }
            else if (command == "start")
            {
                if (currentTask != null && !currentTask.IsCompleted)
                {
                    Console.WriteLine("Аналіз вже виконується. Зупиніть поточний процес перед повторним запуском.");
                    continue;
                }

                StartAnalysis(inputText);
            }
            else if (command == "stop")
            {
                StopAnalysis();
            }
            else
            {
                Console.WriteLine("Невідома команда.");
            }
        }
    }

    static void StartAnalysis(string text)
    {
        cts = new CancellationTokenSource();
        CancellationToken token = cts.Token;

        Console.WriteLine("Починаємо аналіз тексту...");

        currentTask = Task.Run(() =>
        {
            int steps = 5;
            for (int i = 0; i < steps; i++)
            {
                if (token.IsCancellationRequested)
                {
                    return "Аналіз зупинено користувачем.";
                }
                Thread.Sleep(500); 
            }

            return AnalyzeText(text);

        }, token);

        currentTask.ContinueWith(t =>
        {
            if (t.IsCanceled)
            {
                Console.WriteLine("Аналіз скасовано.");
            }
            else if (t.IsFaulted)
            {
                Console.WriteLine("Виникла помилка: " + t.Exception?.GetBaseException().Message);
            }
            else
            {
                Console.WriteLine("\nРезультат аналізу:\n" + t.Result);
            }
        });
    }

    static void StopAnalysis()
    {
        if (cts != null && !cts.IsCancellationRequested)
        {
            cts.Cancel();
            Console.WriteLine("Запит на зупинку аналізу надіслано.");
        }
        else
        {
            Console.WriteLine("Аналіз не запущено або вже зупинено.");
        }
    }

    static string AnalyzeText(string text)
    {
        int charCount = text.Length;
        int wordCount = Regex.Matches(text, @"\b\w+\b").Count;
        string[] sentences = Regex.Split(text, @"(?<=[\.!\?])\s+");
        int sentenceCount = sentences.Length;
        int questionCount = 0;
        int exclamationCount = 0;

        foreach (var s in sentences)
        {
            string trimmed = s.Trim();
            if (trimmed.EndsWith("?")) questionCount++;
            else if (trimmed.EndsWith("!")) exclamationCount++;
        }

        return
            $"Кількість символів: {charCount}\n" +
            $"Кількість слів: {wordCount}\n" +
            $"Кількість речень: {sentenceCount}\n" +
            $"Кількість питальних речень: {questionCount}\n" +
            $"Кількість окличних речень: {exclamationCount}";
    }
}
