using System;

namespace Practic16
{
    class WaterVehicle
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

        private static string ReadNonEmptyText(string prompt, string errorMessage)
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

        private static string ReadVesselType(string prompt)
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

        private static string ReadPersonName(string prompt)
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

        private static double ReadPositiveDouble(string prompt, string errorMessage)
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
            Console.Title = "Практическая работа № 16";
            Console.Clear();

            try
            {
                Console.WriteLine("Здравствуйте! Программа работы с классом «Водное средство перемещения».");

                string repeatChoice = "д";

                while (repeatChoice == "д" || repeatChoice == "Д")
                {
                    Console.WriteLine();
                    WaterVehicle waterCraft = new WaterVehicle();
                    waterCraft.InputInfo();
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
            }
        }
    }
}