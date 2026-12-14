using Microsoft.SqlServer.Server;
using System;

namespace PracticalWork16Task5
{
    class ВодноеСредствоПеремещения
    {
        private string vesselName;

        private string vesselType;

        private double speedKilometersPerHour;

        private double carryingCapacityKilograms;

        private double vesselSizeMeters;

        private string ownerName;

        private string manufacturerCompanyName;


        public string VesselName
        {
            get { return vesselName; }
            set { vesselName = value; }
        }

        public string VesselType
        {
            get { return vesselType; }
            set { vesselType = value; }
        }

        public double SpeedKilometersPerHour
        {
            get { return speedKilometersPerHour; }
            set { speedKilometersPerHour = value; }
        }

        public double CarryingCapacityKilograms
        {
            get { return carryingCapacityKilograms; }
            set { carryingCapacityKilograms = value; }
        }

        public double VesselSizeMeters
        {
            get { return vesselSizeMeters; }
            set { vesselSizeMeters = value; }
        }

        public string OwnerName
        {
            get { return ownerName; }
            set { ownerName = value; }
        }

        public string ManufacturerCompanyName
        {
            get { return manufacturerCompanyName; }
            set { manufacturerCompanyName = value; }
        }

        public ВодноеСредствоПеремещения()
        {
            vesselName = "Без названия";
            vesselType = "Не указан";
            speedKilometersPerHour = 10.0;
            carryingCapacityKilograms = 500.0;
            vesselSizeMeters = 6.0;
            ownerName = "Не указан";
            manufacturerCompanyName = "Не указана";
        }

        public ВодноеСредствоПеремещения(
            string vesselName,
            string vesselType,
            double speedKilometersPerHour,
            double carryingCapacityKilograms,
            double vesselSizeMeters,
            string ownerName,
            string manufacturerCompanyName)
        {
            this.vesselName = vesselName;
            this.vesselType = vesselType;
            this.speedKilometersPerHour = speedKilometersPerHour;
            this.carryingCapacityKilograms = carryingCapacityKilograms;
            this.vesselSizeMeters = vesselSizeMeters;
            this.ownerName = ownerName;
            this.manufacturerCompanyName = manufacturerCompanyName;
        }

        public void InputInfo()
        {
            bool isValidName = false;
            while (!isValidName)
            {
                try
                {
                    Console.Write("Введите название водного средства перемещения: ");
                    string temporaryName = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(temporaryName))
                    {
                        throw new FormatException("Вы ввели некорректное название водного средства перемещения. Повторите ввод.");
                    }
                    vesselName = temporaryName.Trim();
                    isValidName = true;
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

            bool isValidType = false;
            while (!isValidType)
            {
                try
                {
                    Console.Write("Введите тип водного средства перемещения (например, катер, яхта, лодка): ");
                    string temporaryType = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(temporaryType))
                    {
                        throw new FormatException("Вы ввели некорректный тип водного средства перемещения. Повторите ввод.");
                    }
                    vesselType = temporaryType.Trim();
                    isValidType = true;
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

            bool isValidSpeed = false;
            while (!isValidSpeed)
            {
                try
                {
                    Console.Write("Введите скорость движения в километрах в час: ");
                    if (!Double.TryParse(Console.ReadLine(), out double temporarySpeed) || temporarySpeed <= 0)
                    {
                        throw new FormatException("Вы ввели некорректное значение скорости. Введите положительное число.");
                    }
                    speedKilometersPerHour = temporarySpeed;
                    isValidSpeed = true;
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

            bool isValidCapacity = false;
            while (!isValidCapacity)
            {
                try
                {
                    Console.Write("Введите грузоподъёмность в килограммах: ");
                    if (!Double.TryParse(Console.ReadLine(), out double temporaryCapacity) || temporaryCapacity <= 0)
                    {
                        throw new FormatException("Вы ввели некорректное значение грузоподъёмности. Введите положительное число.");
                    }
                    carryingCapacityKilograms = temporaryCapacity;
                    isValidCapacity = true;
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

            bool isValidSize = false;
            while (!isValidSize)
            {
                try
                {
                    Console.Write("Введите размер водного средства перемещения в метрах: ");
                    if (!Double.TryParse(Console.ReadLine(), out double temporarySize) || temporarySize <= 0)
                    {
                        throw new FormatException("Вы ввели некорректное значение размера. Введите положительное число.");
                    }
                    vesselSizeMeters = temporarySize;
                    isValidSize = true;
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

            bool isValidOwner = false;
            while (!isValidOwner)
            {
                try
                {
                    Console.Write("Введите имя владельца водного средства перемещения: ");
                    string temporaryOwner = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(temporaryOwner))


                    {
                        throw new FormatException("Вы ввели некорректное имя владельца. Повторите ввод.");
                    }
                    ownerName = temporaryOwner.Trim();
                    isValidOwner = true;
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

            bool isValidCompany = false;
            while (!isValidCompany)
            {
                try
                {
                    Console.Write("Введите название компании, которая создала это средство передвижения: ");
                    string temporaryCompany = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(temporaryCompany))
                    {
                        throw new FormatException("Вы ввели некорректное название компании-создателя. Повторите ввод.");
                    }
                    manufacturerCompanyName = temporaryCompany.Trim();
                    isValidCompany = true;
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

        public void PrintInfo()
        {
            Console.WriteLine("\nИнформация о водном средстве перемещения:");
            Console.WriteLine("Название водного средства перемещения: {0}", vesselName);
            Console.WriteLine("Тип: {0}", vesselType);
            Console.WriteLine("Скорость: {0} км/ч", speedKilometersPerHour);
            Console.WriteLine("Грузоподъёмность: {0} кг", carryingCapacityKilograms);
            Console.WriteLine("Размер: {0} м", vesselSizeMeters);
            Console.WriteLine("Имя владельца: {0}", ownerName);
            Console.WriteLine("Компания-создатель: {0}", manufacturerCompanyName);
        }

        public double CalculateTravelTimeHours(double distanceKilometers)
        {
            if (distanceKilometers <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(distanceKilometers),
                    distanceKilometers,
                    "Расстояние должно быть больше нуля. Повторите ввод."
                );
            }

            if (speedKilometersPerHour <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(speedKilometersPerHour),
                    speedKilometersPerHour,
                    "Скорость должна быть больше нуля."
                );
            }

            return Math.Round(distanceKilometers / speedKilometersPerHour, 3);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Title = "Практическая работа № 16";
            Console.Clear();

            try
            {
                Console.WriteLine("Здравствуйте! Программа работы с классом «Водное средство перемещения».");

                string repeatChoice = "д";

                while (repeatChoice == "д" || repeatChoice == "Д")
                {
                    Console.WriteLine();
                    ВодноеСредствоПеремещения waterCraft = new ВодноеСредствоПеремещения();
                    waterCraft.InputInfo();
                    waterCraft.PrintInfo();

                    bool isValidTravelTime = false;
                    while(!isValidTravelTime)
                    {
                        try
                        {
                            Console.Write("\nВведите расстояние пути в километрах: ");
                            if (!Double.TryParse(Console.ReadLine(), out double distanceValue))
                            {
                                throw new FormatException("Вы ввели некорректное значение расстояния. Введите число.");
                            }

                            double travelTime = waterCraft.CalculateTravelTimeHours(distanceValue);
                            Console.WriteLine("Расчётное время в пути: {0} ч.", travelTime);
                            isValidTravelTime = true;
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