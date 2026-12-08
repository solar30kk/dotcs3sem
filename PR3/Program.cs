using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Text;

namespace Practice3Variant9
{
    internal class Program
    {
        // Формат строки таблицы мониторов:
        // номер, производитель, модель, цена, диагональ, частота.
        private const string MonitorRow = "{0,4}  {1,-13}  {2,-9}  {3,10}  {4,9}  {5,11}";

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            try
            {
                RunMenu();
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine();
                Console.WriteLine("Ввод закончился, программа завершена.");
            }
        }

        // Главное меню. Задание выполняется только после выбора пункта,
        // затем программа ждёт Enter и возвращается в меню.
        private static void RunMenu()
        {
            while (true)
            {
                ClearScreen();
                Console.WriteLine("Практическая работа № 3. Коллекции и интерфейсы. Вариант 9");
                Console.WriteLine();
                Console.WriteLine("1 — Задание 1. Коллекция ArrayList");
                Console.WriteLine("2 — Задание 2. Коллекции Queue<int> и List<int>");
                Console.WriteLine("3 — Задание 3. Очередь и список мониторов");
                Console.WriteLine("4 — Задание 3. Сравнение и копирование мониторов");
                Console.WriteLine("5 — Задание 4. Коллекция ObservableCollection");
                Console.WriteLine("0 — Выход");
                Console.WriteLine();

                int choice = ReadInt("Выберите пункт меню: ", 0, 5);

                if (choice == 0)
                {
                    return;
                }

                ClearScreen();

                switch (choice)
                {
                    case 1:
                        Part1ArrayList();
                        break;

                    case 2:
                        Part2Queue();
                        break;

                    case 3:
                        Part3Monitors();
                        break;

                    case 4:
                        Part3Interfaces();
                        break;

                    case 5:
                        Part4Observable();
                        break;
                }

                WaitForEnter();
            }
        }

        // ---------- Задание 1. Необобщённая коллекция ArrayList ----------
        private static void Part1ArrayList()
        {
            Console.WriteLine("Задание 1. Необобщённая коллекция ArrayList");
            Console.WriteLine();

            ArrayList arrayList = new ArrayList();
            Random random = new Random();

            // a) Пять случайных целых чисел от 1 до 99.
            for (int i = 0; i < 5; i++)
            {
                arrayList.Add(random.Next(1, 100));
            }

            PrintInLine("a) Пять случайных чисел:", arrayList);

            // b) ArrayList хранит элементы типа object,
            // поэтому в него можно добавить строку.
            arrayList.Add("Привет");
            PrintInLine("b) После добавления строки:", arrayList);

            // c) Удаление заданного элемента — числа или строки.
            // Если такого элемента нет, запрос повторяется.
            object itemToRemove = ReadItem("c) Введите элемент для удаления: ");

            while (!arrayList.Contains(itemToRemove))
            {
                Console.WriteLine("   Такого элемента нет в коллекции, введите другой.");
                itemToRemove = ReadItem("c) Введите элемент для удаления: ");
            }

            arrayList.Remove(itemToRemove);
            Console.WriteLine($"   Элемент {itemToRemove} удалён.");

            // d) Количество элементов и сама коллекция.
            Console.WriteLine($"d) Количество элементов: {arrayList.Count}");
            PrintInLine("   Коллекция:", arrayList);

            // e) IndexOf() возвращает индекс элемента или -1, если его нет.
            object itemToFind = ReadItem("e) Введите элемент для поиска: ");
            int index = arrayList.IndexOf(itemToFind);

            if (index >= 0)
            {
                Console.WriteLine($"   Элемент {itemToFind} найден, индекс {index}.");
            }
            else
            {
                Console.WriteLine($"   Элемент {itemToFind} не найден.");
            }
        }

        // ---------- Задание 2. Queue<int> -> List<int> ----------
        private static void Part2Queue()
        {
            Console.WriteLine("Задание 2. Обобщённые коллекции Queue<int> и List<int>");
            Console.WriteLine();

            Queue<int> queue = new Queue<int>();

            for (int i = 1; i <= 5; i++)
            {
                queue.Enqueue(i * 10); // 10, 20, 30, 40, 50
            }

            // a) Вывод очереди.
            PrintInLine("a) Очередь Queue<int>:", queue);

            // b) Из очереди можно удалить только первый элемент — методом Dequeue().
            int n = ReadInt($"b) Сколько элементов удалить (0-{queue.Count}): ",
                0, queue.Count);

            for (int i = 0; i < n; i++)
            {
                int removed = queue.Dequeue();
                Console.WriteLine($"   Удалён элемент {removed}");
            }

            PrintInLine("   Очередь после удаления:", queue);

            // c) У Queue<T> единственный метод добавления — Enqueue().
            // Он ставит элемент в конец очереди.
            queue.Enqueue(60);
            queue.Enqueue(70);
            queue.Enqueue(80);
            PrintInLine("c) После Enqueue(60), Enqueue(70), Enqueue(80):", queue);

            // d) Вторая коллекция заполняется элементами очереди.
            // У обеих коллекций один параметр типа, поэтому ключи не нужны.
            List<int> list = new List<int>();

            foreach (int item in queue)
            {
                list.Add(item);
            }

            Console.WriteLine($"d) Создан список List<int>, скопировано элементов: {list.Count}");

            // e) Вывод второй коллекции.
            PrintInLine("e) Список List<int>:", list);

            // f) Поиск заданного значения в списке.
            int value = ReadInt("f) Введите значение для поиска: ");
            int index = list.IndexOf(value);

            if (index >= 0)
            {
                Console.WriteLine($"   Значение {value} найдено, индекс {index}.");
            }
            else
            {
                Console.WriteLine($"   Значение {value} не найдено.");
            }
        }

        // ---------- Задание 3. Queue<ComputerMonitor> -> List<ComputerMonitor> ----------
        private static void Part3Monitors()
        {
            Console.WriteLine("Задание 3. Очередь и список мониторов");
            Console.WriteLine();

            Queue<ComputerMonitor> queue = new Queue<ComputerMonitor>();
            queue.Enqueue(new ComputerMonitor("AOC", "24G2", 18000, 36, 23.8, 144));
            queue.Enqueue(new ComputerMonitor("Samsung", "S24C310", 11000, 24, 24, 75));
            queue.Enqueue(new ComputerMonitor("LG", "27GP850", 35000, 24, 27, 165));
            queue.Enqueue(new ComputerMonitor("Dell", "S3222DGM", 30000, 36, 31.5, 165));

            // a) Вывод очереди.
            PrintMonitors("a) Очередь Queue<ComputerMonitor>:", queue);

            // b) Удаление n мониторов из начала очереди.
            int n = ReadInt($"b) Сколько мониторов удалить (0-{queue.Count}): ",
                0, queue.Count);

            for (int i = 0; i < n; i++)
            {
                ComputerMonitor removed = queue.Dequeue();
                Console.WriteLine($"   Удалён монитор {ShortName(removed)}");
            }

            PrintMonitors("   Очередь после удаления:", queue);

            // c) Добавление новых мониторов методом Enqueue().
            queue.Enqueue(new ComputerMonitor("Philips", "221V8", 8000, 36, 21.5, 75));
            queue.Enqueue(new ComputerMonitor("Xiaomi", "G34WQi", 25000, 12, 34, 180));
            PrintMonitors("c) После добавления двух мониторов методом Enqueue():", queue);

            // d) Заполнение списка элементами очереди.
            List<ComputerMonitor> list = new List<ComputerMonitor>();

            foreach (ComputerMonitor monitor in queue)
            {
                list.Add(monitor);
            }

            Console.WriteLine($"d) Создан список List<ComputerMonitor>, " +
                              $"скопировано мониторов: {list.Count}");

            // e) Вывод списка.
            PrintMonitors("e) Список List<ComputerMonitor>:", list);

            // f) Поиск монитора по модели (регистр букв не учитывается).
            string model = ReadText("f) Введите модель монитора для поиска: ");
            ComputerMonitor? found = null;

            foreach (ComputerMonitor monitor in list)
            {
                if (string.Equals(monitor.Model, model, StringComparison.OrdinalIgnoreCase))
                {
                    found = monitor;
                    break;
                }
            }

            if (found != null)
            {
                Console.WriteLine($"   Найден монитор {ShortName(found)}, " +
                                  $"индекс {list.IndexOf(found)}.");
            }
            else
            {
                Console.WriteLine($"   Монитор модели «{model}» не найден.");
            }
        }

        // ---------- Задание 3. IComparable, IComparer и ICloneable ----------
        private static void Part3Interfaces()
        {
            Console.WriteLine("Задание 3. Интерфейсы IComparable, IComparer и ICloneable");
            Console.WriteLine();

            List<ComputerMonitor> list = new List<ComputerMonitor>();
            list.Add(new ComputerMonitor("AOC", "24G2", 18000, 36, 23.8, 144));
            list.Add(new ComputerMonitor("Samsung", "S24C310", 11000, 24, 24, 75));
            list.Add(new ComputerMonitor("LG", "27GP850", 35000, 24, 27, 165));
            list.Add(new ComputerMonitor("Dell", "S3222DGM", 30000, 36, 31.5, 165));
            list.Add(new ComputerMonitor("Philips", "221V8", 8000, 36, 21.5, 75));
            list.Add(new ComputerMonitor("Xiaomi", "G34WQi", 25000, 12, 34, 180));

            PrintMonitors("Исходный список мониторов:", list);

            // IComparable: CompareTo() сравнивает мониторы по цене.
            Console.WriteLine();
            Console.WriteLine("IComparable — сравнение по цене:");

            ComputerMonitor first = list[0];
            ComputerMonitor second = list[1];
            int result = first.CompareTo(second);

            Console.WriteLine($"   {ShortName(first)}.CompareTo({ShortName(second)}) = {result}");

            if (result < 0)
            {
                Console.WriteLine($"   {ShortName(first)} дешевле, чем {ShortName(second)}.");
            }
            else if (result > 0)
            {
                Console.WriteLine($"   {ShortName(first)} дороже, чем {ShortName(second)}.");
            }
            else
            {
                Console.WriteLine("   Цены равны.");
            }

            // Sort() без параметров использует метод CompareTo().
            list.Sort();
            PrintMonitors("   list.Sort() — по возрастанию цены:", list);

            // IComparer: Sort() с объектом-сравнивателем использует его метод Compare().
            Console.WriteLine();
            Console.WriteLine("IComparer — сравнение по диагонали:");

            MonitorDiagonalComparer comparer = new MonitorDiagonalComparer();
            list.Sort(comparer);
            PrintMonitors("   list.Sort(comparer) — по возрастанию диагонали:", list);

            // ICloneable: Clone() создаёт новый независимый объект.
            Console.WriteLine();
            Console.WriteLine("ICloneable — копирование:");

            ComputerMonitor original = list[0];
            ComputerMonitor sameObject = original;                    // копия ссылки
            ComputerMonitor copy = (ComputerMonitor)original.Clone(); // новый объект

            Console.WriteLine("   sameObject = original:   тот же объект — " +
                              (ReferenceEquals(original, sameObject) ? "да" : "нет"));
            Console.WriteLine("   copy = original.Clone(): тот же объект — " +
                              (ReferenceEquals(original, copy) ? "да" : "нет"));

            copy.Model = original.Model + " (копия)";
            copy.Price = original.Price + 1000;

            Console.WriteLine("   У копии изменены модель и цена:");
            Console.WriteLine($"   Оригинал: {ShortName(original)}, {original.Price} руб.");
            Console.WriteLine($"   Копия:    {ShortName(copy)}, {copy.Price} руб.");
        }

        // ---------- Задание 4. ObservableCollection<ComputerMonitor> ----------
        private static void Part4Observable()
        {
            Console.WriteLine("Задание 4. Наблюдаемая коллекция ObservableCollection<ComputerMonitor>");
            Console.WriteLine();

            ObservableCollection<ComputerMonitor> monitors =
                new ObservableCollection<ComputerMonitor>();

            // Регистрируем свой метод на событие изменения коллекции.
            monitors.CollectionChanged += OnMonitorsChanged;

            ComputerMonitor aoc =
                new ComputerMonitor("AOC", "24G2", 18000, 36, 23.8, 144);
            ComputerMonitor lg =
                new ComputerMonitor("LG", "27GP850", 35000, 24, 27, 165);
            ComputerMonitor philips =
                new ComputerMonitor("Philips", "221V8", 8000, 36, 21.5, 75);

            Console.WriteLine("monitors.Add(AOC 24G2)");
            monitors.Add(aoc);

            Console.WriteLine("monitors.Add(LG 27GP850)");
            monitors.Add(lg);

            Console.WriteLine("monitors.Add(Philips 221V8)");
            monitors.Add(philips);

            Console.WriteLine("monitors.Remove(AOC 24G2)");
            monitors.Remove(aoc);

            Console.WriteLine("monitors.RemoveAt(0)");
            monitors.RemoveAt(0);

            Console.WriteLine();
            PrintMonitors("Итоговая коллекция:", monitors);
        }

        // Обработчик события CollectionChanged.
        // Коллекция вызывает его сама при каждом добавлении или удалении.
        private static void OnMonitorsChanged(object? sender,
            NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add &&
                e.NewItems?[0] is ComputerMonitor added)
            {
                Console.WriteLine($"   [Событие] Добавлен элемент с индексом " +
                                  $"{e.NewStartingIndex}: {ShortName(added)}");
            }
            else if (e.Action == NotifyCollectionChangedAction.Remove &&
                     e.OldItems?[0] is ComputerMonitor removed)
            {
                Console.WriteLine($"   [Событие] Удалён элемент с индексом " +
                                  $"{e.OldStartingIndex}: {ShortName(removed)}");
            }
            else
            {
                Console.WriteLine($"   [Событие] {e.Action}");
            }
        }

        // ---------- Вывод ----------

        // Выводит элементы любой коллекции в одну строку через запятую.
        // IEnumerable реализуют все коллекции: ArrayList, Queue<T>, List<T>.
        private static void PrintInLine(string title, IEnumerable collection)
        {
            Console.Write(title + " ");
            bool isFirst = true;

            foreach (object item in collection)
            {
                if (!isFirst)
                {
                    Console.Write(", ");
                }

                Console.Write(item);
                isFirst = false;
            }

            if (isFirst)
            {
                Console.Write("(пусто)");
            }

            Console.WriteLine();
        }

        // Выводит мониторы таблицей.
        private static void PrintMonitors(string title,
            IEnumerable<ComputerMonitor> monitors)
        {
            Console.WriteLine(title);
            Console.WriteLine(MonitorRow, "№", "Производитель", "Модель",
                "Цена, руб.", "Диагональ", "Частота, Гц");

            int number = 0;

            foreach (ComputerMonitor monitor in monitors)
            {
                number++;
                Console.WriteLine(MonitorRow, number, monitor.Manufacturer, monitor.Model,
                    monitor.Price, monitor.DiagonalInches, monitor.RefreshRateHz);
            }

            if (number == 0)
            {
                Console.WriteLine("   (пусто)");
            }
        }

        // Короткое название монитора: «производитель модель».
        private static string ShortName(ComputerMonitor monitor)
        {
            return $"{monitor.Manufacturer} {monitor.Model}";
        }

        // Очищает экран. Если вывод перенаправлен в файл, очистка пропускается.
        private static void ClearScreen()
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
        }

        private static void WaitForEnter()
        {
            Console.WriteLine();
            Console.Write("Нажмите Enter, чтобы вернуться в меню...");

            if (Console.ReadLine() == null)
            {
                throw new EndOfStreamException();
            }
        }

        // ---------- Ввод ----------

        // Читает непустую строку.
        private static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? text = Console.ReadLine();

                // null означает, что ввод закончился.
                if (text == null)
                {
                    throw new EndOfStreamException();
                }

                text = text.Trim();

                if (text != "")
                {
                    return text;
                }

                Console.WriteLine("   Ошибка: строка не должна быть пустой.");
            }
        }

        // Читает элемент для ArrayList: целое число или строку.
        private static object ReadItem(string prompt)
        {
            string text = ReadText(prompt);

            if (int.TryParse(text, out int number))
            {
                return number; // число упаковывается в object
            }

            return text;
        }

        // Читает любое целое число.
        private static int ReadInt(string prompt)
        {
            return ReadInt(prompt, int.MinValue, int.MaxValue);
        }

        // Читает целое число из диапазона [min; max].
        // Запрос повторяется, пока ввод не станет правильным.
        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                string text = ReadText(prompt);

                if (int.TryParse(text, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                if (min == int.MinValue && max == int.MaxValue)
                {
                    Console.WriteLine("   Ошибка: введите целое число.");
                }
                else
                {
                    Console.WriteLine($"   Ошибка: введите целое число от {min} до {max}.");
                }
            }
        }
    }
}
