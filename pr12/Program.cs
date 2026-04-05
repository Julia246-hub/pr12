using System;
using System.IO;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace AsyncFileReader
{
    class Program
    {
        private const string FilePath = "data.txt";

        static async Task Main(string[] args)
        {
            // НЕ устанавливаем кодировку — оставляем стандартную (CP866 в Windows)
            Console.WriteLine("=== Асинхронное чтение файла ===\n");

            Console.Write("Введите ваше имя: ");
            string firstName = Console.ReadLine();
            Console.Write("Введите вашу фамилию: ");
            string lastName = Console.ReadLine();
            Console.WriteLine($"\nЗдравствуйте, {firstName} {lastName}!");

            EnsureFileExists();

            Task<string[]> readingTask = ReadFileLinesAsync(FilePath);

            Console.Write("\nВывести содержимое файла? (да/нет): ");
            string answer = Console.ReadLine();

            // Отладка: посмотрим, что на самом деле ввёл пользователь
            // Console.WriteLine($"Вы ввели: '{answer}' (длина {answer?.Length})"); // раскомментировать при необходимости

            // Сравниваем, удалив пробелы и приведя к нижнему регистру
            if (answer != null && answer.Trim().ToLower() == "да")
            {
                string[] lines = await readingTask;
                Console.WriteLine($"\nСодержимое файла (всего строк: {lines.Length}):\n");
                Console.WriteLine(new string('-', 50));
                foreach (string line in lines)
                {
                    Console.WriteLine(line);
                }
                Console.WriteLine(new string('-', 50));
            }
            else
            {
                Console.WriteLine("Вы решили не выводить содержимое файла (или ввели не 'да').");
                await readingTask;
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        private static async Task<string[]> ReadFileLinesAsync(string path)
        {
            var lines = new List<string>();
            using (StreamReader reader = new StreamReader(path)) // кодировка по умолчанию
            {
                string line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    lines.Add(line);
                }
            }
            return lines.ToArray();
        }

        private static void EnsureFileExists()
        {
            if (!File.Exists(FilePath))
            {
                Console.WriteLine("Файл data.txt не найден. Создаём тестовый файл с 300 строками...");
                using (StreamWriter writer = new StreamWriter(FilePath, false)) // кодировка по умолчанию
                {
                    for (int i = 1; i <= 300; i++)
                    {
                        writer.WriteLine($"Строка номер {i}. Это тестовый текст для асинхронного чтения.");
                    }
                }
                Console.WriteLine("Файл успешно создан.\n");
            }
            else
            {
                Console.WriteLine($"Файл {FilePath} найден.\n");
            }
        }
    }
}