using System.Collections.Generic;

namespace Practice3Variant9
{
    // IComparer: отдельный класс-«сравниватель».
    // Сравнивает мониторы по диагонали, не меняя сам класс ComputerMonitor.
    public class MonitorDiagonalComparer : IComparer<ComputerMonitor>
    {
        public int Compare(ComputerMonitor? x, ComputerMonitor? y)
        {
            if (x == null && y == null)
            {
                return 0;
            }

            if (x == null)
            {
                return -1;
            }

            if (y == null)
            {
                return 1;
            }

            return x.DiagonalInches.CompareTo(y.DiagonalInches);
        }
    }
}
