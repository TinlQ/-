using System;

namespace PracticalWork17Task5
{
    abstract class ВодноеСредствоПеремещения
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

        protected ВодноеСредствоПеремещения()
        {
            vesselName = "Без названия";
            vesselType = "Не указан";
            speedKilometersPerHour = 10.0;
            carryingCapacityKilograms = 500.0;
            vesselSizeMeters = 6.0;
            ownerName = "Не указан";
            manufacturerCompanyName = "Не указана";
        }

        protected ВодноеСредствоПеремещения(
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

        public virtual void InputInfo()
        {
            bool isValidName = false;
            while (!isValidName)
            {
                try
                {
                    Console.Write("Введите название водного средства перемещения: ");
                    string temporaryName = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(temporaryName))
                        throw new FormatException("Вы ввели некорректное название. Повторите ввод.");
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
                    Console.Write("Введите тип водного средства перемещения (катер, яхта, лодка): ");
                    string temporaryType = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(temporaryType))
                        throw new FormatException("Вы ввели некорректный тип. Повторите ввод.");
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
                    Console.Write("Введите скорость движения в км/ч: ");
                    if (!Double.TryParse(Console.ReadLine(), out double temporarySpeed) || temporarySpeed <= 0)
                        throw new FormatException("Некорректная скорость. Введите положительное число.");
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
                    Console.Write("Введите грузоподъёмность в кг: ");
                    if (!Double.TryParse(Console.ReadLine(), out double temporaryCapacity) || temporaryCapacity <= 0)
                        throw new FormatException("Некорректная грузоподъёмность. Введите положительное число.");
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
                    Console.Write("Введите размер в метрах: ");
                    if (!Double.TryParse(Console.ReadLine(), out double temporarySize) || temporarySize <= 0)
                        throw new FormatException("Некорректный размер. Введите положительное число.");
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
                    Console.Write("Введите имя владельца: ");
                    string temporaryOwner = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(temporaryOwner))
                        throw new FormatException("Некорректное имя владельца. Повторите ввод.");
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
                    Console.Write("Введите название компании-создателя: ");
                    string temporaryCompany = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(temporaryCompany))
                        throw new FormatException("Некорректное название компании. Повторите ввод.");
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

        public abstract void PrintInfo();

        public virtual double CalculateTravelTimeHours(double distanceKilometers)
        {
            if (distanceKilometers <= 0)
                throw new ArgumentOutOfRangeException(nameof(distanceKilometers),
                    distanceKilometers, "Расстояние должно быть больше нуля.");
            if (speedKilometersPerHour <= 0)
                throw new ArgumentOutOfRangeException(nameof(speedKilometersPerHour),
                    speedKilometersPerHour, "Скорость должна быть больше нуля.");

            return Math.Round(distanceKilometers / speedKilometersPerHour, 3);
        }

        ~ВодноеСредствоПеремещения()
        {
            Console.WriteLine("[Деструктор родительского класса вызван]");
        }
    }

    class МоторноеСудно : ВодноеСредствоПеремещения
    {
        private double enginePowerHorsePower;
        private int numberOfEngines;

        public double EnginePowerHorsePower
        {
            get { return enginePowerHorsePower; }
            set { enginePowerHorsePower = value; }
        }

        public int NumberOfEngines
        {
            get { return numberOfEngines; }
            set { numberOfEngines = value; }
        }

        public МоторноеСудно() : base()
        {
            enginePowerHorsePower = 100.0;
            numberOfEngines = 1;
        }

        public МоторноеСудно(
            string vesselName,
            string vesselType,
            double speedKilometersPerHour,
            double carryingCapacityKilograms,
            double vesselSizeMeters,
            string ownerName,
            string manufacturerCompanyName,
            double enginePowerHorsePower,
            int numberOfEngines)
            : base(vesselName, vesselType, speedKilometersPerHour,
                   carryingCapacityKilograms, vesselSizeMeters,
                   ownerName, manufacturerCompanyName)
        {
            this.enginePowerHorsePower = enginePowerHorsePower;
            this.numberOfEngines = numberOfEngines;
        }

        public override void InputInfo()
        {
            base.InputInfo();

            bool isValidPower = false;
            while (!isValidPower)
            {
                try
                {
                    Console.Write("Введите мощность двигателя в л.с.: ");
                    if (!Double.TryParse(Console.ReadLine(), out double tempPower) || tempPower <= 0)
                        throw new FormatException("Некорректная мощность. Введите положительное число.");
                    enginePowerHorsePower = tempPower;
                    isValidPower = true;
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

            bool isValidCount = false;
            while (!isValidCount)
            {
                try
                {
                    Console.Write("Введите количество двигателей: ");
                    if (!Int32.TryParse(Console.ReadLine(), out int tempCount) || tempCount <= 0)
                        throw new FormatException("Некорректное количество. Введите целое положительное число.");
                    numberOfEngines = tempCount;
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
            }
        }

        public override void PrintInfo()
        {
            Console.WriteLine("\nИнформация о моторном судне:");
            Console.WriteLine("Название: {0}", VesselName);
            Console.WriteLine("Тип: {0}", VesselType);
            Console.WriteLine("Скорость: {0} км/ч", SpeedKilometersPerHour);
            Console.WriteLine("Грузоподъёмность: {0} кг", CarryingCapacityKilograms);
            Console.WriteLine("Размер: {0} м", VesselSizeMeters);
            Console.WriteLine("Владелец: {0}", OwnerName);
            Console.WriteLine("Компания-создатель: {0}", ManufacturerCompanyName);
            Console.WriteLine("Мощность двигателя: {0} л.с.", enginePowerHorsePower);
            Console.WriteLine("Количество двигателей: {0}", numberOfEngines);
        }

        public override double CalculateTravelTimeHours(double distanceKilometers)
        {
            double baseTime = base.CalculateTravelTimeHours(distanceKilometers);

            double correctionFactor = 1.0;
            if (enginePowerHorsePower < 50) correctionFactor = 1.15;
            else if (enginePowerHorsePower < 100) correctionFactor = 1.05;

            return Math.Round(baseTime * correctionFactor, 3);
        }

        ~МоторноеСудно()
        {
            Console.WriteLine("[Деструктор наследника вызван]");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Title = "Практическая работа № 17";
            Console.Clear();

            try
            {
                Console.WriteLine("Здравствуйте! Программа работы с классом «Водное средство перемещения».");

                МоторноеСудно waterCraft = new МоторноеСудно();
                waterCraft.InputInfo();
                waterCraft.PrintInfo();

                bool isValidTravelTime = false;
                while (!isValidTravelTime)
                {
                    try
                    {
                        Console.Write("\nВведите расстояние пути в километрах: ");
                        if (!Double.TryParse(Console.ReadLine(), out double distanceValue))
                            throw new FormatException("Некорректное значение расстояния. Введите число.");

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
