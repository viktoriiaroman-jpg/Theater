using System;
using System.Text;

namespace Theater
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;

            while (running)
            {
                Console.WriteLine("=== Театр ===");
                Console.WriteLine("1 — довідка про програму та сутність");
                Console.WriteLine("2 — таблиця вартості квитків (табулювання)");
                Console.WriteLine("3 — таблиця продажів квитків за рядами та днями тижня");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowTicketCostTable();
                        Pause();
                        break;
                    case "3":
                        ShowSalesTable();
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("Роботу завершено. До побачення!");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту меню. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        // Пункт 1: Довідка про тему, сутності та поля
        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: 24. Театр");
            Console.WriteLine("Сутності: Користувач, Вистава, Жанр (довідник).");
            Console.WriteLine("Підсумкова величина: найкасовіші вистави сезону.");
            Console.WriteLine("\nПоля головної сутності «Вистава» (8 полів):");
            Console.WriteLine("1. int код — унікальний номер вистави");
            Console.WriteLine("2. string назва — назва вистави");
            Console.WriteLine("3. int код_жанру — посилання на довідник «Жанр»");
            Console.WriteLine("4. string режисер — ПІБ режисера-постановника");
            Console.WriteLine("5. DateTime дата_й_час — дата та час початку показу");
            Console.WriteLine("6. int тривалість — тривалість вистави у хвилинах");
            Console.WriteLine("7. double ціна_квитка — базова вартість одного квитка");
            Console.WriteLine("8. int продано_квитків — кількість реалізованих квитків");
        }

        // Пункт 2: Табулювання функції (вартість замовлення залежно від коефіцієнта попиту/місць)
        static void ShowTicketCostTable()
        {
            double basePrice = 250.0; // Базова ціна квитка (грн)
            double from = 1.0;        // Початковий коефіцієнт місця (від балкону до партеру)
            double to = 3.0;          // Кінцевий коефіцієнт
            double step = 0.25;       // Дробовий крок (дасть 9 рядків)

            Console.WriteLine($"Табулювання вартості квитка (базова ціна: {basePrice:F2} грн)");
            Console.WriteLine($"{"Коефіцієнт",12} | {"Ціна квитка",14} | {"Збір (5%)",12}");
            Console.WriteLine(new string('-', 44));

            // Додаємо 1e-9 для уникнення похибки дробової арифметики на останньому кроці
            for (double coef = from; coef <= to + 1e-9; coef += step)
            {
                double finalPrice = basePrice * coef;
                double serviceFee = finalPrice * 0.05;
                Console.WriteLine($"{coef,12:F2} | {finalPrice,14:F2} | {serviceFee,12:F2}");
            }
        }

        // Пункт 3: Таблиця з двома входами (Рівень А + Рівень Б)
        static void ShowSalesTable()
        {
            Console.Write("Введіть кількість секторів залу (рядків, наприклад 5): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка: кількість рядків має бути цілим додатним числом.");
                return;
            }

            Console.Write("Введіть кількість днів показу (стовпців, наприклад 7): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
            {
                Console.WriteLine("Помилка: кількість стовпців має бути цілим додатним числом.");
                return;
            }

            Console.WriteLine("\nКількість проданих квитків за секторами (рядки) та днями показу (стовпці):\n");

            // Масив для накопичення підсумків по кожному стовпцю (Рівень Б)
            int[] colTotals = new int[cols];
            int grandTotal = 0;

            // Шапка таблиці
            Console.Write($"{"Сектор \\ День",-15}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{$"День {col}",9}");
            }
            Console.WriteLine($"{"Разом",10}");
            Console.WriteLine(new string('-', 15 + cols * 9 + 10));

            // Основна частина таблиці
            for (int row = 1; row <= rows; row++)
            {
                int rowTotal = 0; // Лічильник суми для поточного рядка
                Console.Write($"{$"Сектор {row}",-15}");

                for (int col = 1; col <= cols; col++)
                {
                    // Формула імітації продажів залежно від сектора та дня тижня
                    int ticketsSold = (row * 5) + (col * 3);
                    rowTotal += ticketsSold;
                    colTotals[col - 1] += ticketsSold;

                    Console.Write($"{ticketsSold,9}");
                }

                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,10}");
            }

            // Нижній рядок підсумків по стовпцях (Рівень Б)
            Console.WriteLine(new string('-', 15 + cols * 9 + 10));
            Console.Write($"{"Всього за день",-15}");
            for (int col = 0; col < cols; col++)
            {
                Console.Write($"{colTotals[col],9}");
            }
            Console.WriteLine($"{grandTotal,10}");
        }

        // Пауза та очищення екрана перед поверненням у меню
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}