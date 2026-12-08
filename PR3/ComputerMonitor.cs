using System;

namespace Practice3Variant9
{
    // Класс монитора из лабораторной работы № 1.
    // Для практической работы № 3 добавлены интерфейсы
    // IComparable<ComputerMonitor> (сравнение по цене) и ICloneable (копирование).
    public class ComputerMonitor : ComputerEquipment,
        IComparable<ComputerMonitor>, ICloneable
    {
        private double diagonalInches = 24;
        private int refreshRateHz = 60;

        public double DiagonalInches
        {
            get
            {
                return diagonalInches;
            }
            set
            {
                if (!double.IsFinite(value) || value <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(DiagonalInches),
                        "Диагональ должна быть положительным конечным числом.");
                }

                diagonalInches = value;
            }
        }

        public int RefreshRateHz
        {
            get
            {
                return refreshRateHz;
            }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(RefreshRateHz),
                        "Частота должна быть больше нуля.");
                }

                refreshRateHz = value;
            }
        }

        public ComputerMonitor()
        {
        }

        public ComputerMonitor(
            string manufacturer,
            string model,
            int price,
            int warrantyMonths,
            double diagonalInches,
            int refreshRateHz)
            : base(manufacturer, model, price, warrantyMonths)
        {
            DiagonalInches = diagonalInches;
            RefreshRateHz = refreshRateHz;
        }

        // IComparable: мониторы сравниваются по цене.
        // Результат < 0 — этот монитор дешевле, 0 — цены равны, > 0 — дороже.
        public int CompareTo(ComputerMonitor? other)
        {
            if (other == null)
            {
                return 1; // любой объект считается больше, чем null
            }

            return Price.CompareTo(other.Price);
        }

        // ICloneable: создаётся новый объект с такими же значениями.
        // Все поля — числа или строки (строки в C# неизменяемы),
        // поэтому копия полностью независима от оригинала.
        public object Clone()
        {
            return new ComputerMonitor(Manufacturer, Model, Price,
                WarrantyMonths, DiagonalInches, RefreshRateHz);
        }

        public override string ToString()
        {
            return "Монитор | " + base.ToString() +
                   $"; диагональ: {DiagonalInches} дюйм.; " +
                   $"частота: {RefreshRateHz} Гц";
        }
    }
}
