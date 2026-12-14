using System;

namespace SmartHomeSystem
{
    abstract class УмноеУстройство
    {
        private string deviceName;
        private string operatingMode;
        private double powerKilowatts;
        private double dailyActiveHours;

        public string DeviceName
        {
            get { return deviceName; }
            set { deviceName = value; }
        }

        public string OperatingMode
        {
            get { return operatingMode; }
            set { operatingMode = value; }
        }

        public double PowerKilowatts
        {
            get { return powerKilowatts; }
            set { powerKilowatts = value; }
        }

        public double DailyActiveHours
        {
            get { return dailyActiveHours; }
            set { dailyActiveHours = value; }
        }

        protected УмноеУстройство(string deviceName, string operatingMode, double powerKilowatts, double dailyActiveHours)
        {
            this.deviceName = deviceName;
            this.operatingMode = operatingMode;
            this.powerKilowatts = powerKilowatts;
            this.dailyActiveHours = dailyActiveHours;
        }

        public void ChangeOperatingMode(string newOperatingMode, double newPowerKilowatts)
        {
            if (string.IsNullOrWhiteSpace(newOperatingMode))
            {
                throw new FormatException("Название нового режима работы не может быть пустым. Повторите ввод.");
            }

            if (newPowerKilowatts <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(newPowerKilowatts),
                    newPowerKilowatts,
                    "Мощность должна быть больше нуля. Повторите ввод."
                );
            }

            operatingMode = newOperatingMode.Trim();
            powerKilowatts = newPowerKilowatts;
        }

        public abstract double CalculateMonthlyEnergyKilowattHours(int daysInMonth);

        public virtual void PrintDeviceInfo(int daysInMonth)
        {
            double monthlyEnergy = CalculateMonthlyEnergyKilowattHours(daysInMonth);
            Console.WriteLine("\nСведения об устройстве:");
            Console.WriteLine("Наименование устройства: {0}", deviceName);
            Console.WriteLine("Текущий рабочий режим: {0}", operatingMode);
            Console.WriteLine("Потребляемая мощность: {0} кВт", powerKilowatts);
            Console.WriteLine("Среднее время работы в сутки: {0} ч.", dailyActiveHours);
            Console.WriteLine("Расход электроэнергии за месяц ({0} дн.): {1} кВт*ч", daysInMonth, monthlyEnergy);
        }
    }

    class УмныйОбогреватель : УмноеУстройство
    {
        private int targetTemperatureCelsius;

        public int TargetTemperatureCelsius
        {
            get { return targetTemperatureCelsius; }
            set { targetTemperatureCelsius = value; }
        }

        public УмныйОбогреватель(
            string deviceName,
            string operatingMode,
            double powerKilowatts,
            double dailyActiveHours,
            int targetTemperatureCelsius)
            : base(deviceName, operatingMode, powerKilowatts, dailyActiveHours)
        {
            this.targetTemperatureCelsius = targetTemperatureCelsius;
        }

        public override double CalculateMonthlyEnergyKilowattHours(int daysInMonth)
        {
            if (daysInMonth <= 0 || daysInMonth > 31)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(daysInMonth),
                    daysInMonth,
                    "Количество дней в месяце должно быть в пределах от 1 до 31."
                );
            }

            double modeCoefficient = 1.0;
            string lowerMode = OperatingMode.ToLower();
            if (lowerMode == "эко" || lowerMode == "экономичный")
            {
                modeCoefficient = 0.75;
            }
            else if (lowerMode == "турбо" || lowerMode == "максимальный")
            {


                modeCoefficient = 1.2;
            }

            double result = PowerKilowatts * DailyActiveHours * daysInMonth * modeCoefficient;
            return Math.Round(result, 2);
        }

        public override void PrintDeviceInfo(int daysInMonth)
        {
            base.PrintDeviceInfo(daysInMonth);
            Console.WriteLine("Целевая температура нагрева: {0} градусов Цельсия", targetTemperatureCelsius);
        }
    }

    class УмныйКондиционер : УмноеУстройство
    {
        private int targetCoolingCelsius;

        public int TargetCoolingCelsius
        {
            get { return targetCoolingCelsius; }
            set { targetCoolingCelsius = value; }
        }

        public УмныйКондиционер(
            string deviceName,
            string operatingMode,
            double powerKilowatts,
            double dailyActiveHours,
            int targetCoolingCelsius)
            : base(deviceName, operatingMode, powerKilowatts, dailyActiveHours)
        {
            this.targetCoolingCelsius = targetCoolingCelsius;
        }

        public override double CalculateMonthlyEnergyKilowattHours(int daysInMonth)
        {
            if (daysInMonth <= 0 || daysInMonth > 31)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(daysInMonth),
                    daysInMonth,
                    "Количество дней в месяце должно быть в пределах от 1 до 31."
                );
            }

            double modeCoefficient = 1.0;
            string lowerMode = OperatingMode.ToLower();
            if (lowerMode == "ночной" || lowerMode == "эко")
            {
                modeCoefficient = 0.8;
            }
            else if (lowerMode == "интенсивный" || lowerMode == "турбо")
            {
                modeCoefficient = 1.25;
            }

            double result = PowerKilowatts * DailyActiveHours * daysInMonth * modeCoefficient;
            return Math.Round(result, 2);
        }

        public override void PrintDeviceInfo(int daysInMonth)
        {
            base.PrintDeviceInfo(daysInMonth);
            Console.WriteLine("Целевая температура охлаждения: {0} градусов Цельсия", targetCoolingCelsius);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Title = "Система «Умный дом»";
            Console.Clear();

            try
            {
                Console.WriteLine("Здравствуйте! Программа контроля потребления электроэнергии в системе «Умный дом».");

                string repeatChoice = "д";

                while (repeatChoice == "д" || repeatChoice == "Д")
                {
                    int daysInMonth = 0;
                    bool isValidDays = false;

                    while (!isValidDays)
                    {
                        try
                        {
                            Console.Write("\nВведите количество дней в расчётном месяце (от 1 до 31): ");
                            if (!Int32.TryParse(Console.ReadLine(), out daysInMonth))
                            {
                                throw new FormatException("Вы ввели некорректное количество дней. Введите целое число.");
                            }

                            if (daysInMonth <= 0 || daysInMonth > 31)
                            {
                                throw new ArgumentOutOfRangeException(
                                    nameof(daysInMonth),
                                    daysInMonth,
                                    "Количество дней в месяце должно быть от 1 до 31. Повторите ввод."
                                );
                            }

                            isValidDays = true;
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

                    УмныйОбогреватель firstDevice = new УмныйОбогреватель(
                        "Обогреватель гостиной",
                        "Эко",
                        1.8,
                        6.0,
                        22
                    );

                    УмныйКондиционер secondDevice = new УмныйКондиционер(
                        "Кондиционер спальни",
                        "Ночной",
                        1.4,
                        5.0,
                        20
                    );

                    Console.WriteLine("\n--- Исходные параметры устройств ---");
                    firstDevice.PrintDeviceInfo(daysInMonth);
                    secondDevice.PrintDeviceInfo(daysInMonth);

                    bool isModeSwitched = false;
                    while (!isModeSwitched)
                    {
                        try
                        {
                            Console.Write("\nВыберите устройство для переключения режима (1 — обогреватель, 2 — кондиционер): ");
                            if (!Int32.TryParse(Console.ReadLine(), out int deviceChoice) || (deviceChoice != 1 && deviceChoice != 2))
                            {
                                throw new FormatException("Выберите устройство 1 или 2. Повторите ввод.");
                            }

                            Console.Write("Введите новый рабочий режим (например, Эко, Турбо, Ночной, Обычный): ");
                            string newMode = Console.ReadLine();

                            Console.Write("Введите новую мощность устройства в киловаттах: ");
                            if (!Double.TryParse(Console.ReadLine(), out double newPower))
                            {
                                throw new FormatException("Вы ввели некорректное значение мощности. Введите число.");
                            }

                            if (deviceChoice == 1)
                            {
                                firstDevice.ChangeOperatingMode(newMode, newPower);
                            }
                            else
                            {
                                secondDevice.ChangeOperatingMode(newMode, newPower);
                            }

                            isModeSwitched = true;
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

                    Console.WriteLine("\n--- Обновлённые сведения об устройствах после переключения режима ---");
                    firstDevice.PrintDeviceInfo(daysInMonth);
                    secondDevice.PrintDeviceInfo(daysInMonth);

                    double totalMonthlyEnergy =
                        firstDevice.CalculateMonthlyEnergyKilowattHours(daysInMonth) +
                        secondDevice.CalculateMonthlyEnergyKilowattHours(daysInMonth);

                    Console.WriteLine(
                        "\nСуммарное потребление электроэнергии обоими устройствами за месяц: {0} кВт*ч",
                        Math.Round(totalMonthlyEnergy, 2)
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