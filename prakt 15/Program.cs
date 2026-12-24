using System;
using System.IO;
using System.Text;

namespace PracticalWork15Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Title = "Практическая работа № 15";
            Console.Clear();

            try
            {
                Console.WriteLine("Здравствуйте! Программа работы с файлом случайных целых чисел.");

                Random randomGenerator = new Random();
                string repeatChoice = "д";

                while (repeatChoice == "д" || repeatChoice == "Д")
                {
                    ProcessFile(randomGenerator);
                    repeatChoice = AskRepeat();
                }
            }
            catch (Exception ex)
            {
                PrintError(ex);
            }
            finally
            {
                Console.ResetColor();
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine("\nНажмите любую клавишу для выхода...");
                if (!Console.IsInputRedirected)
                {
                    Console.ReadKey();
                }
            }
        }

        private static void ProcessFile(Random randomGenerator)
        {
            bool isFileProcessed = false;

            while (!isFileProcessed)
            {
                try
                {
                    string filePath = ReadNonEmptyString(
                        "\nУкажите путь или имя файла (например, numbers_pr15.txt): ",
                        "Путь к файлу не может быть пустым. Повторите ввод.");

                    int numbersCount = ReadPositiveInt(
                        "Введите количество чисел: ",
                        "Вы ввели некорректное количество чисел. Введите целое число больше нуля.");

                    WriteRandomNumbers(filePath, numbersCount, randomGenerator);
                    AnalyzeFile(filePath);

                    isFileProcessed = true;
                }
                catch (IOException ioEx)
                {
                    PrintError("Ошибка работы с файлом. Проверьте путь и доступность файла. Повторите ввод.");
                    PrintError(ioEx.Message);
                }
                catch (UnauthorizedAccessException uaEx)
                {
                    PrintError("Нет доступа к файлу. Повторите ввод.");
                    PrintError(uaEx.Message);
                }
                catch (FormatException fEx)
                {
                    PrintError("Ошибка формата: " + fEx.Message);
                }
                catch (ArgumentException aEx)
                {
                    PrintError("Некорректный путь или аргумент: " + aEx.Message);
                }
            }
        }

        private static void WriteRandomNumbers(string filePath, int numbersCount, Random randomGenerator)
        {
            using (FileStream fileStream = new FileStream(filePath, FileMode.Create))
            using (StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8))
            {
                for (int i = 0; i < numbersCount; i++)
                {
                    int randomNumber = randomGenerator.Next(-20, 31);
                    streamWriter.WriteLine(randomNumber);
                }
            }
        }

        private static void AnalyzeFile(string filePath)
        {
            Console.WriteLine("\nСодержимое файла {0}:", filePath);

            long evenNumbersProduct = 1;
            int currentElementNumber = 0;
            bool hasEvenNumberedElements = false;

            using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            using (StreamReader streamReader = new StreamReader(fileStream, Encoding.UTF8))
            {
                string currentLine;
                while ((currentLine = streamReader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(currentLine))
                    {
                        continue;
                    }

                    if (!Int32.TryParse(currentLine.Trim(), out int parsedNumber))
                    {
                        throw new FormatException("В файле найдено нечисловое значение: " + currentLine.Trim());
                    }

                    currentElementNumber++;
                    Console.WriteLine("Элемент номер {0}: {1}", currentElementNumber, parsedNumber);

                    if (currentElementNumber % 2 == 0)
                    {
                        evenNumbersProduct *= parsedNumber;
                        hasEvenNumberedElements = true;
                    }
                }
            }

            if (hasEvenNumberedElements)
            {
                Console.WriteLine("\nПроизведение элементов с чётными номерами: {0}", evenNumbersProduct);
            }
            else
            {
                Console.WriteLine("\nВ файле отсутствуют элементы с чётными номерами.");
            }
        }

        private static string AskRepeat()
        {
            while (true)
            {
                Console.Write("\nНажмите д или н чтобы продолжить: ");
                string input = Console.ReadLine();

                if (input == null)
                {
                    return "н";
                }

                input = input.Trim();

                if (input == "д" || input == "Д" || input == "н" || input == "Н")
                {
                    return input;
                }

                Console.WriteLine("Вы ввели неверный символ. Введите, пожалуйста, 'д' или 'н'.");
            }
        }

        private static string ReadNonEmptyString(string prompt, string errorMessage)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                PrintError(errorMessage);
            }
        }

        private static int ReadPositiveInt(string prompt, string errorMessage)
        {
            while (true)
            {
                Console.Write(prompt);
                if (Int32.TryParse(Console.ReadLine(), out int value) && value > 0)
                {
                    return value;
                }

                PrintError(errorMessage);
            }
        }

        private static void PrintError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
        }

        private static void PrintError(Exception ex)
        {
            PrintError(ex.Message);
        }
    }
}