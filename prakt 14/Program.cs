using System;
using System.Linq;

namespace PracticalWork14Task5
{
    struct Payment
    {
        private string payerAccountNumber;
        private string receiverAccountNumber;
        private double transferAmountRubles;

        public string PayerAccountNumber
        {
            get { return payerAccountNumber; }
            set { payerAccountNumber = value; }
        }

        public string ReceiverAccountNumber
        {
            get { return receiverAccountNumber; }
            set { receiverAccountNumber = value; }
        }

        public double TransferAmountRubles
        {
            get { return transferAmountRubles; }
            set { transferAmountRubles = value; }
        }

        public Payment(string payerAccountNumber, string receiverAccountNumber, double transferAmountRubles)
        {
            this.payerAccountNumber = payerAccountNumber;
            this.receiverAccountNumber = receiverAccountNumber;
            this.transferAmountRubles = transferAmountRubles;
        }

        private static bool IsDigitsOnly(string value)
        {
            string trimmed = value.Trim();
            return trimmed.Length > 0 && trimmed.All(char.IsDigit);
        }

        public void InputInfo()
        {
            bool isValidPayer = false;
            while (!isValidPayer)
            {
                try
                {
                    Console.Write("\tВведите расчётный счёт плательщика: ");
                    string temp = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        throw new FormatException("Расчётный счёт плательщика не может быть пустым. Повторите ввод.");
                    }
                    if (!IsDigitsOnly(temp))
                    {
                        throw new FormatException("Номер счёта плательщика должен состоять только из цифр. Повторите ввод.");
                    }
                    payerAccountNumber = temp.Trim();
                    isValidPayer = true;
                }
                catch (FormatException fEx)
                {
                    Program.HandleError(fEx);
                }
            }

            bool isValidReceiver = false;
            while (!isValidReceiver)
            {
                try
                {
                    Console.Write("\tВведите расчётный счёт получателя: ");
                    string temp = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        throw new FormatException("Расчётный счёт получателя не может быть пустым. Повторите ввод.");
                    }
                    if (!IsDigitsOnly(temp))
                    {
                        throw new FormatException("Номер счёта получателя должен состоять только из цифр. Повторите ввод.");
                    }
                    if (temp.Trim() == payerAccountNumber)
                    {
                        throw new FormatException("Счёт получателя совпадает со счётом плательщика. Перевод самому себе невозможен. Повторите ввод.");
                    }
                    receiverAccountNumber = temp.Trim();
                    isValidReceiver = true;
                }
                catch (FormatException fEx)
                {
                    Program.HandleError(fEx);
                }
            }

            bool isValidAmount = false;
            while (!isValidAmount)
            {
                try
                {
                    Console.Write("\tВведите перечисляемую сумму в рублях: ");
                    if (!Double.TryParse(Console.ReadLine(), out double tempAmount) || tempAmount <= 0)
                    {
                        throw new FormatException("Вы ввели некорректную сумму платежа. Введите число больше нуля.");
                    }
                    transferAmountRubles = tempAmount;
                    isValidAmount = true;
                }
                catch (FormatException fEx)
                {
                    Program.HandleError(fEx);
                }
            }
        }

        public void PrintInfo()
        {
            Console.WriteLine(
                "Расчётный счёт плательщика: {0} | Расчётный счёт получателя: {1} | Сумма перевода: {2} руб.",
                payerAccountNumber,
                receiverAccountNumber,
                transferAmountRubles
            );
        }

        public static int FindMaxIndex(Payment[] array)
        {
            int maxIndex = 0;
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i].transferAmountRubles > array[maxIndex].transferAmountRubles)
                {
                    maxIndex = i;
                }
            }
            return maxIndex;
        }

        public static double SumAmounts(Payment[] array)
        {
            double sum = 0;
            for (int i = 0; i < array.Length; i++)
            {
                sum += array[i].transferAmountRubles;
            }
            return sum;
        }
    }

    internal class Program
    {
        public static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\t{0}", ex.Message);
            Console.ForegroundColor = ConsoleColor.Black;
        }

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Title = "Практическая работа № 14";
            Console.Clear();

            try
            {
                Console.WriteLine("Здравствуйте! Программа учёта платежей.");

                string repeatChoice = "д";

                while (repeatChoice == "д" || repeatChoice == "Д")
                {
                    int paymentsCount = 0;
                    bool isValidCount = false;

                    while (!isValidCount)
                    {
                        try
                        {
                            Console.Write("\nВведите количество платежей: ");
                            if (!Int32.TryParse(Console.ReadLine(), out paymentsCount))
                            {
                                throw new FormatException("Вы ввели некорректное количество платежей. Введите целое число.");
                            }

                            if (paymentsCount <= 0)
                            {
                                throw new ArgumentOutOfRangeException(
                                    nameof(paymentsCount),
                                    paymentsCount,
                                    "Количество платежей должно быть больше нуля. Повторите ввод.");
                            }

                            isValidCount = true;
                        }
                        catch (FormatException fEx)
                        {
                            HandleError(fEx);
                        }
                        catch (ArgumentOutOfRangeException aoorEx)
                        {
                            HandleError(aoorEx);
                        }
                    }

                    Payment[] paymentsArray = new Payment[paymentsCount];

                    for (int i = 0; i < paymentsArray.Length; i++)
                    {
                        Console.WriteLine("\nПлатёж номер {0}:", i + 1);
                        paymentsArray[i] = new Payment();
                        paymentsArray[i].InputInfo();
                    }

                    int maxIndex = Payment.FindMaxIndex(paymentsArray);

                    Console.WriteLine("\nИнформация о плательщике с наибольшей суммой платежа:");
                    paymentsArray[maxIndex].PrintInfo();

                    double total = Payment.SumAmounts(paymentsArray);
                    Console.WriteLine("\nОбщая сумма всех поступивших платежей: {0} руб.", total);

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

                        if (repeatChoice != "д" && repeatChoice != "Д" &&
                            repeatChoice != "н" && repeatChoice != "Н")
                        {
                            Console.WriteLine("Вы ввели неверный символ. Введите пожалуйста 'д' или 'н'.");
                        }
                    }
                    while (repeatChoice != "д" && repeatChoice != "Д" &&
                           repeatChoice != "н" && repeatChoice != "Н");
                }
            }
            catch (Exception ex)
            {
                HandleError(ex);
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