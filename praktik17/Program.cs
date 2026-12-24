using System;

namespace PracticalWork17Task5
{
    // Родительский класс — абстрактный
    abstract class WaterVehicle
    {
        private string vesselName;
        private string vesselType;
        private double speedKilometersPerHour;
        private double carryingCapacityKilograms;
        private double vesselSizeMeters;
        private string ownerName;
        private string manufacturerCompanyName;

        private static readonly string[] AllowedVesselTypes =
        {
            "катер", "яхта", "лодка", "паром", "корабль", "баржа", "катамаран"
        };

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

        // Конструктор по умолчанию (родительский)
        public WaterVehicle()
        {
            vesselName = "Без названия";
            vesselType = "Не указан";
            speedKilometersPerHour = 10.0;
            carryingCapacityKilograms = 500.0;
            vesselSizeMeters = 6.0;
            ownerName = "Не указан";
            manufacturerCompanyName = "Не указана";
        }

        // Параметризованный конструктор (родительский)
        public WaterVehicle(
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

        // Деструктор (финализатор)
        ~WaterVehicle()
        {
            Console.WriteLine("[Деструктор WaterVehicle] Объект водного средства уничтожен: {0}", vesselName);
        }

        public void InputInfo()
        {
            vesselName = ReadNonEmptyText(
                "Введите название водного средства перемещения: ",
                "Некорректное название. Повторите ввод.");

            vesselType = ReadVesselType(
                "Введите тип водного средства (катер, яхта, лодка): ");

            speedKilometersPerHour = ReadPositiveDouble(
                "Введите скорость движения в км/ч: ",
                "Некорректная скорость. Введите положительное число.");

            carryingCapacityKilograms = ReadPositiveDouble(
                "Введите грузоподъёмность в кг: ",
                "Некорректная грузоподъёмность. Введите положительное число.");

            vesselSizeMeters = ReadPositiveDouble(
                "Введите размер в метрах: ",
                "Некорректный размер. Введите положительное число.");

            ownerName = ReadPersonName(
                "Введите имя владельца: ");

            manufacturerCompanyName = ReadNonEmptyText(
                "Введите название компании-создателя: ",
                "Некорректное название компании. Повторите ввод.");
        }

        // Виртуальный метод — наследник может переопределить
        public virtual void PrintInfo()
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
                    "Расстояние должно быть больше нуля. Повторите ввод.");
            }

            if (speedKilometersPerHour <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(speedKilometersPerHour),
                    speedKilometersPerHour,
                    "Скорость должна быть больше нуля.");
            }

            return Math.Round(distanceKilometers / speedKilometersPerHour, 3);
        }

        // Абстрактный метод — наследник ОБЯЗАН переопределить
        public abstract string GetVehicleKind();

        protected static string ReadNonEmptyText(string prompt, string errorMessage)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Program.HandleError(new FormatException(errorMessage));
            }
        }

        protected static string ReadVesselType(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                string trimmed = input == null ? "" : input.Trim();

                foreach (string allowedType in AllowedVesselTypes)
                {
                    if (allowedType.Equals(trimmed, StringComparison.OrdinalIgnoreCase))
                    {
                        return allowedType;
                    }
                }

                Program.HandleError(new FormatException(
                    "Недопустимый тип. Допустимые: "
                    + string.Join(", ", AllowedVesselTypes)
                    + ". Повторите ввод."));
            }
        }

        protected static string ReadPersonName(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                string trimmed = input == null ? "" : input.Trim();

                if (trimmed.Length == 0)
                {
                    Program.HandleError(new FormatException(
                        "Имя владельца не может быть пустым. Повторите ввод."));
                    continue;
                }

                bool hasLetter = false;
                bool hasDigit = false;
                foreach (char c in trimmed)
                {
                    if (char.IsLetter(c))
                    {
                        hasLetter = true;
                    }
                    if (char.IsDigit(c))
                    {
                        hasDigit = true;
                    }
                }

                if (!hasLetter)
                {
                    Program.HandleError(new FormatException(
                        "Имя владельца должно содержать хотя бы одну букву. Повторите ввод."));
                    continue;
                }

                if (hasDigit)
                {
                    Program.HandleError(new FormatException(
                        "Имя владельца не должно содержать цифры. Повторите ввод."));
                    continue;
                }

                return trimmed;
            }
        }

        protected static double ReadPositiveDouble(string prompt, string errorMessage)
        {
            while (true)
            {
                Console.Write(prompt);
                if (Double.TryParse(Console.ReadLine(), out double value) && value > 0)
                {
                    return value;
                }

                Program.HandleError(new FormatException(errorMessage));
            }
        }
    }

    // Наследник
    class MotorBoat : WaterVehicle
    {
        private int enginePowerHorsepower;
        private int maxPassengers;

        public int EnginePowerHorsepower
        {
            get { return enginePowerHorsepower; }
            set { enginePowerHorsepower = value; }
        }

        public int MaxPassengers
        {
            get { return maxPassengers; }
            set { maxPassengers = value; }
        }

        // Конструктор по умолчанию — вызывает base()
        public MotorBoat() : base()
        {
            enginePowerHorsepower = 100;
            maxPassengers = 5;
        }

        // Параметризованный конструктор — вызывает base(...)
        public MotorBoat(
            string vesselName,
            string vesselType,
            double speedKilometersPerHour,
            double carryingCapacityKilograms,
            double vesselSizeMeters,
            string ownerName,
            string manufacturerCompanyName,
            int enginePowerHorsepower,
            int maxPassengers)
            : base(
                vesselName,
                vesselType,
                speedKilometersPerHour,
                carryingCapacityKilograms,
                vesselSizeMeters,
                ownerName,
                manufacturerCompanyName)
        {
            this.enginePowerHorsepower = enginePowerHorsepower;
            this.maxPassengers = maxPassengers;
        }

        // Деструктор наследника
        ~MotorBoat()
        {
            Console.WriteLine("[Деструктор MotorBoat] Моторный катер уничтожен.");
        }

        // Переопределение абстрактного метода
        public override string GetVehicleKind()
        {
            return "Моторный катер";
        }

        // Переопределение виртуального метода
        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine("Вид (переопределено): {0}", GetVehicleKind());
            Console.WriteLine("Мощность двигателя: {0} л.с.", enginePowerHorsepower);
            Console.WriteLine("Максимум пассажиров: {0}", maxPassengers);
        }

        public void InputExtraInfo()
        {
            enginePowerHorsepower = ReadPositiveInt(
                "Введите мощность двигателя в л.с.: ",
                "Некорректная мощность. Введите целое число больше нуля.");

            maxPassengers = ReadPositiveInt(
                "Введите максимальное число пассажиров: ",
                "Некорректное число пассажиров. Введите целое число больше нуля.");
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

                Program.HandleError(new FormatException(errorMessage));
            }
        }
    }

    internal class Program
    {
        public static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("{0}", ex.Message);
            Console.ResetColor();
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
        }

        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Title = "Практическая работа № 17";
            Console.Clear();

            try
            {
                Console.WriteLine("Здравствуйте! Программа работы с классом «Водное средство перемещения» (наследник — моторный катер).");

                string repeatChoice = "д";

                while (repeatChoice == "д" || repeatChoice == "Д")
                {
                    Console.WriteLine();

                    MotorBoat waterCraft = new MotorBoat(
                        vesselName: "Катер",
                        vesselType: "катер",
                        speedKilometersPerHour: 40.0,
                        carryingCapacityKilograms: 800.0,
                        vesselSizeMeters: 8.0,
                        ownerName: "Пётр",
                        manufacturerCompanyName: "Завод",
                        enginePowerHorsepower: 150,
                        maxPassengers: 6);

                    waterCraft.PrintInfo();

                    bool isValidTravelTime = false;
                    while (!isValidTravelTime)
                    {
                        try
                        {
                            Console.Write("\nВведите расстояние пути в километрах: ");
                            if (!Double.TryParse(Console.ReadLine(), out double distanceValue))
                            {
                                throw new FormatException(
                                    "Вы ввели некорректное значение расстояния. Введите число.");
                            }

                            double travelTime = waterCraft.CalculateTravelTimeHours(distanceValue);
                            Console.WriteLine("Расчётное время в пути: {0} ч.", travelTime);
                            isValidTravelTime = true;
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
                            Console.WriteLine("Вы ввели неверный символ. Введите, пожалуйста, 'д' или 'н'.");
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
                if (!Console.IsInputRedirected)
                {
                    Console.ReadKey();
                }
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }
    }
}
