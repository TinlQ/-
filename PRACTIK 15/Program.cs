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

                string repeatChoice = "д";
                Random randomGenerator = new Random();

                while (repeatChoice == "д" || repeatChoice == "Д")
                {
                    bool isFileProcessed = false;

                    while (!isFileProcessed)
                    {
                        try
                        {
                            Console.Write("\nУкажите путь или имя файла (например, numbers_pr15.txt): ");
                            string filePath = Console.ReadLine();
                            if (string.IsNullOrWhiteSpace(filePath))
                            {
                                throw new FormatException("Путь к файлу не может быть пустым. Повторите ввод.");
                            }

                            Console.Write("Введите количество чисел: ");
                            if (!Int32.TryParse(Console.ReadLine(), out int numbersCount))
                            {
                                throw new FormatException("Вы ввели некорректное количество чисел. Введите целое число.");
                            }

                            if (numbersCount <= 0)
                            {
                                throw new ArgumentOutOfRangeException(
                                    nameof(numbersCount),
                                    numbersCount,
                                    "Количество чисел должно быть больше нуля. Повторите ввод."
                                );
                            }

                            string cleanFilePath = filePath.Trim();

                            FileStream fileWriteStream = new FileStream(cleanFilePath, FileMode.Create);
                            StreamWriter streamWriter = new StreamWriter(fileWriteStream, Encoding.Default);

                            for (int i = 0; i < numbersCount; i++)
                            {
                                int randomNumber = randomGenerator.Next(-20, 31);
                                streamWriter.WriteLine(randomNumber);
                            }

                            streamWriter.Close();

                            FileStream fileReadStream = new FileStream(cleanFilePath, FileMode.Open);
                            StreamReader streamReader = new StreamReader(fileReadStream, Encoding.Default);

                            Console.WriteLine("\nСодержимое файла {0}:", cleanFilePath);
                            int evenNumbersProduct = 1;
                            int currentElementNumber = 0;
                            bool hasEvenNumberedElements = false;

                            while (!streamReader.EndOfStream)
                            {
                                string currentLine = streamReader.ReadLine();
                                if (!string.IsNullOrWhiteSpace(currentLine))
                                {
                                    currentElementNumber++;
                                    int parsedNumber = Int32.Parse(currentLine.Trim());
                                    Console.WriteLine("Элемент номер {0}: {1}", currentElementNumber, parsedNumber);

                                    if (currentElementNumber % 2 == 0)
                                    {
                                        evenNumbersProduct *= parsedNumber;
                                        hasEvenNumberedElements = true;
                                    }


                                }
                            }

                            streamReader.Close();

                            if (hasEvenNumberedElements)
                            {
                                Console.WriteLine(
                                    "\nПроизведение элементов с чётными номерами: {0}",
                                    evenNumbersProduct
                                );
                            }
                            else
                            {
                                Console.WriteLine("\nВ файле отсутствуют элементы с чётными номерами.");
                            }

                            isFileProcessed = true;
                        }
                        catch (IOException ioEx)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(
                                "Ошибка работы с файлом. Проверьте путь и доступность файла. Повторите ввод.\n{0}",
                                ioEx.Message
                            );
                            Console.ResetColor();
                            Console.BackgroundColor = ConsoleColor.White;
                            Console.ForegroundColor = ConsoleColor.Black;
                        }
                        catch (FormatException fEx)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Ошибка формата: {0}", fEx.Message);
                            Console.ResetColor();
                            Console.BackgroundColor = ConsoleColor.White;
                            Console.ForegroundColor = ConsoleColor.Black;
                        }
                        catch (ArgumentOutOfRangeException aoorEx)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("{0}", aoorEx.Message);
                            Console.ResetColor();
                            Console.BackgroundColor = ConsoleColor.White;
                            Console.ForegroundColor = ConsoleColor.Black;
                        }
                    }

                    do
                    {
                        Console.Write("\nНажмите д или н чтобы продолжить: ");
                        repeatChoice = Console.ReadLine();
                        if (repeatChoice == null)
                        {
                            repeatChoice = "";
                        }
                        else
                        {
                            repeatChoice = repeatChoice.Trim();
                        }

                        if (repeatChoice != "д" && repeatChoice != "Д" && repeatChoice != "н" && repeatChoice != "Н")
                        {
                            Console.WriteLine("Вы ввели неверный символ. Введите пожалуйста 'д' или 'н'.");
                        }
                    }
                    while (repeatChoice != "д" && repeatChoice != "Д" && repeatChoice != "н" && repeatChoice != "Н");
                }
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("{0}", ex.Message);
                Console.ResetColor();
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Black;
            }
            finally
            {
                Console.ResetColor();
                Console.BackgroundColor = ConsoleColor.White;
                Console.ForegroundColor = ConsoleColor.Black;
                Console.WriteLine("\nНажмите любую клавишу для выхода...");
                Console.ReadKey();
            }
        }
    }
}