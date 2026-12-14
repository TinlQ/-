using System;

namespace PracticalWork13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Title = "Практическая работа № 13";
            Console.Clear();

            try
            {
                Console.WriteLine("Здравствуйте! Программа обработки массива целых чисел.");

                const int maximumArrayLength = 10000;
                string repeatChoice = "д";

                while (repeatChoice == "д" || repeatChoice == "Д")
                {
                    int arrayLength = 0;
                    bool isValidLength = false;

                    while (!isValidLength)
                    {
                        try
                        {
                            Console.Write("\nВведите размерность массива: ");
                            if (!Int32.TryParse(Console.ReadLine(), out arrayLength))
                            {
                                throw new FormatException("Вы ввели некорректное значение размерности массива. Введите целое число.");
                            }

                            if (arrayLength <= 0)
                            {
                                throw new ArgumentOutOfRangeException(
                                    nameof(arrayLength),
                                    arrayLength,
                                    "Размерность массива должна быть больше нуля. Повторите ввод."
                                );
                            }

                            if (arrayLength > maximumArrayLength)
                            {
                                throw new ArgumentOutOfRangeException(
                                    nameof(arrayLength),
                                    arrayLength,
                                    string.Format(
                                        "Значение слишком велико: максимум {0}. Повторите ввод.",
                                        maximumArrayLength
                                    )
                                );
                            }

                            isValidLength = true;
                        }
                        catch (FormatException fEx)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("{0}", fEx.Message);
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

                    int[] numbersArray = new int[arrayLength];
                    for (int i = 0; i < arrayLength; i++)
                    {
                        bool isValidElement = false;
                        while (!isValidElement)
                        {
                            try
                            {
                                Console.Write("Введите элемент массива с индексом {0}: ", i);
                                if (!Int32.TryParse(Console.ReadLine(), out numbersArray[i]))
                                {
                                    throw new FormatException(
                                        string.Format("Вы ввели некорректное значение элемента с индексом {0}. Введите целое число.", i)


);
                                }
                                isValidElement = true;
                            }
                            catch (FormatException fEx)
                            {
                                Console.ForegroundColor = ConsoleColor.Red;
                                Console.WriteLine("{0}", fEx.Message);
                                Console.ResetColor();
                                Console.BackgroundColor = ConsoleColor.White;
                                Console.ForegroundColor = ConsoleColor.Black;
                            }
                        }
                    }

                    int finalResult = 0;
                    for (int i = 0; i < numbersArray.Length; i++)
                    {
                        if (numbersArray[i] % 2 != 0)
                        {
                            finalResult += numbersArray[i];
                        }
                        else
                        {
                            finalResult -= numbersArray[i];
                        }
                    }

                    Console.WriteLine(
                        "Результат вычислений (сумма нечётных минус чётные числа) = {0}",
                        finalResult
                    );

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