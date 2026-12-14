using System;

namespace PracticalWork14Task5
{
    struct Платежи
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

        public Платежи(string payerAccountNumber, string receiverAccountNumber, double transferAmountRubles)
        {
            this.payerAccountNumber = payerAccountNumber;
            this.receiverAccountNumber = receiverAccountNumber;
            this.transferAmountRubles = transferAmountRubles;
        }

        public void PrintPaymentInfo()
        {
            Console.WriteLine(
                "Расчётный счёт плательщика: {0} | Расчётный счёт получателя: {1} | Сумма перевода: {2} руб.",
                payerAccountNumber,
                receiverAccountNumber,
                transferAmountRubles
            );
        }
    }

    internal class Program
    {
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
                                    "Количество платежей должно быть больше нуля. Повторите ввод."
                                );
                            }

                            isValidCount = true;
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

                    Платежи[] paymentsArray = new Платежи[paymentsCount];

                    for (int i = 0; i < paymentsArray.Length; i++)


                    {
                        Console.WriteLine("\nПлатёж номер {0}:", i + 1);

                        string temporaryPayerAccount = "";
                        bool isValidPayer = false;
                        while (!isValidPayer)
                        {
                            try
                            {
                                Console.Write("\tВведите расчётный счёт плательщика: ");
                                temporaryPayerAccount = Console.ReadLine();
                                if (string.IsNullOrWhiteSpace(temporaryPayerAccount))
                                {
                                    throw new FormatException("Расчётный счёт плательщика не может быть пустым. Повторите ввод.");
                                }
                                isValidPayer = true;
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

                        string temporaryReceiverAccount = "";
                        bool isValidReceiver = false;
                        while (!isValidReceiver)
                        {
                            try
                            {
                                Console.Write("\tВведите расчётный счёт получателя: ");
                                temporaryReceiverAccount = Console.ReadLine();
                                if (string.IsNullOrWhiteSpace(temporaryReceiverAccount))
                                {
                                    throw new FormatException("Расчётный счёт получателя не может быть пустым. Повторите ввод.");
                                }
                                isValidReceiver = true;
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

                        double temporaryAmount = 0;
                        bool isValidAmount = false;
                        while (!isValidAmount)
                        {
                            try
                            {
                                Console.Write("\tВведите перечисляемую сумму в рублях: ");
                                if (!Double.TryParse(Console.ReadLine(), out temporaryAmount) || temporaryAmount < 0)
                                {
                                    throw new FormatException("Вы ввели некорректную сумму платежа. Введите неотрицательное число.");
                                }
                                isValidAmount = true;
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

                        paymentsArray[i] = new Платежи(
                            temporaryPayerAccount.Trim(),
                            temporaryReceiverAccount.Trim(),
                            temporaryAmount
                        );
                    }

                    int maximumPaymentIndex = 0;
                    double totalPaymentsAmount = 0;

                    for (int i = 0; i < paymentsArray.Length; i++)
                    {
                        totalPaymentsAmount += paymentsArray[i].TransferAmountRubles;
                        if (paymentsArray[i].TransferAmountRubles > paymentsArray[maximumPaymentIndex].TransferAmountRubles)
                        {
                            maximumPaymentIndex = i;
                        }
                    }

                    Console.WriteLine("\nИнформация о плательщике с наибольшей суммой платежа:");
                    paymentsArray[maximumPaymentIndex].PrintPaymentInfo();

                    Console.WriteLine(
                        "\nОбщая сумма всех поступивших платежей: {0} руб.",
                        totalPaymentsAmount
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