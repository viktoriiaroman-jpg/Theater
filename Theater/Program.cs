using System;
using System.Globalization;
using System.Text;

namespace Theater
{
    internal class Program
    {
        const int Capacity = 100;
        static int[] perfIds = new int[Capacity];
        static string[] perfTitles = new string[Capacity];
        static int[] perfGenreIds = new int[Capacity];
        static string[] perfDirectors = new string[Capacity];
        static DateTime[] perfDates = new DateTime[Capacity];
        static int[] perfDurations = new int[Capacity];
        static double[] perfTicketPrices = new double[Capacity];
        static int[] perfTicketsSold = new int[Capacity];

        static int perfCount = 0;
        static int nextPerfId = 1;

        const int GenreCapacity = 20;
        static int[] genreIds = new int[GenreCapacity];
        static string[] genreNames = new string[GenreCapacity];
        static bool[] genreActive = new bool[GenreCapacity];
        static int genreCount = 0;
        static int nextGenreId = 1;

        static readonly string[] MonthShortNames =
        {
            "Січ", "Лют", "Бер", "Кві", "Тра", "Чер",
            "Лип", "Сер", "Вер", "Жов", "Лис", "Гру"
        };

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            SeedDefaultGenres();

            double[] ticketPrices = new double[Capacity];
            int count = 0;

            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowPerformancesTable();
                        Pause();
                        break;

                    case "2":
                        AddPerformance();
                        Pause();
                        break;

                    case "3":
                        SearchByTitleSubstring();
                        Pause();
                        break;

                    case "4":
                        SearchByPriceRange();
                        Pause();
                        break;

                    case "5":
                        EditPerformance();
                        Pause();
                        break;

                    case "6":
                        DeletePerformance();
                        Pause();
                        break;

                    case "7":
                        ShowPerformanceSummary();
                        Pause();
                        break;

                    case "8":
                        SeedPerformances();
                        Pause();
                        break;

                    case "18":
                        ShowGenresTable();
                        Pause();
                        break;

                    case "19":
                        AddGenre();
                        Pause();
                        break;

                    case "20":
                        ToggleGenreActive(false);
                        Pause();
                        break;

                    case "21":
                        ToggleGenreActive(true);
                        Pause();
                        break;

                    case "22":
                        ShowGenreMonthSummaryTable();
                        Pause();
                        break;

                    case "9":
                        ShowAbout();
                        Pause();
                        break;

                    case "10":
                        HandleTabulation();
                        Pause();
                        break;

                    case "11":
                        ShowSalesTable();
                        Pause();
                        break;

                    case "12":
                        double newPrice = ReadDouble("Введіть вартість квитка (від 10 до 10000 грн): ", 10, 10000);
                        int countBefore = count;
                        AddValue(ticketPrices, ref count, newPrice, Capacity);
                        if (count > countBefore)
                        {
                            Console.WriteLine($"Успішно додано! Поточна кількість записів у Main: {count}");
                        }
                        Pause();
                        break;

                    case "13":
                        PrintPricesTable(ticketPrices, count);
                        Pause();
                        break;

                    case "14":
                        if (count == 0)
                        {
                            Console.WriteLine("Список порожній, видаляти нічого.");
                        }
                        else
                        {
                            PrintPricesTable(ticketPrices, count);
                            int userNumber = ReadInt($"Введіть номер запису для видалення (від 1 до {count}): ", 1, count);
                            RemoveAt(ticketPrices, ref count, userNumber - 1);
                        }
                        Pause();
                        break;

                    case "15":
                        ShowStatistics(ticketPrices, count);
                        Pause();
                        break;

                    case "16":
                        int itemsToAdd = ReadInt($"Скільки цін квитків ви хочете ввести (від 1 до {Capacity - count})? ", 1, Capacity - count);
                        Console.WriteLine($"[До виклику методу] Лічильник count у Main = {count}");
                        FillPricesFromInput(ticketPrices, ref count, itemsToAdd, Capacity);
                        Console.WriteLine($"[Після виклику методу] Лічильник count у Main = {count}");
                        Pause();
                        break;

                    case "17":
                        RunExperiment();
                        Pause();
                        break;

                    case "0":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Немає такого пункту меню. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }

            Console.WriteLine("Роботу завершено. До побачення!");
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Театр ===");
            Console.WriteLine("--- Головна сутність: Вистави (Лабораторна №10–11) ---");
            Console.WriteLine("1  — показати всі вистави");
            Console.WriteLine("2  — додати виставу");
            Console.WriteLine("3  — знайти вистави за частиною назви");
            Console.WriteLine("4  — знайти вистави за діапазоном ціни квитка");
            Console.WriteLine("5  — змінити виставу за номером");
            Console.WriteLine("6  — видалити виставу за номером");
            Console.WriteLine("7  — підсумки за виставами (один прохід)");
            Console.WriteLine("8  — заповнити тестовими даними (6 вистав)");
            Console.WriteLine("--- Довідник «Жанр» та зведена таблиця (Лабораторна №12) ---");
            Console.WriteLine("18 — показати довідник жанрів");
            Console.WriteLine("19 — додати жанр до довідника");
            Console.WriteLine("20 — вимкнути жанр (деактивувати)");
            Console.WriteLine("21 — увімкнути жанр (активувати)");
            Console.WriteLine("22 — зведена таблиця (жанри × місяці та підсумки)");
            Console.WriteLine("--- Попередні лабораторні ---");
            Console.WriteLine("9  — довідка про програму та сутність");
            Console.WriteLine("10 — таблиця вартості квитків (табулювання)");
            Console.WriteLine("11 — таблиця продажів квитків за секторами та днями");
            Console.WriteLine("12 — додати вартість квитка (масив цін)");
            Console.WriteLine("13 — показати таблицю введених цін");
            Console.WriteLine("14 — видалити запис ціни за номером");
            Console.WriteLine("15 — показати статистику цін");
            Console.WriteLine("16 — заповнити декілька цін підряд");
            Console.WriteLine("17 — дослід: значимий тип vs посилальний тип");
            Console.WriteLine("0  — вихід");
            Console.Write("Ваш вибір: ");
        }

        static double[,] BuildSummaryGrid(int mode)
        {
            int rows = genreCount;
            const int cols = 12;
            double[,] grid = new double[rows, cols];

            for (int k = 0; k < perfCount; k++)
            {
                int row = FindGenreIndexById(perfGenreIds[k]);
                int col = perfDates[k].Month - 1;
                if (row >= 0 && col >= 0 && col < cols)
                {
                    if (mode == 1)
                    {
                        grid[row, col] += perfTicketPrices[k] * perfTicketsSold[k];
                    }
                    else
                    {
                        grid[row, col] += 1;
                    }
                }
            }

            return grid;
        }

        static void ShowGenreMonthSummaryTable()
        {
            if (genreCount == 0)
            {
                Console.WriteLine("Довідник жанрів порожній. Неможливо побудувати зведену таблицю.");
                return;
            }

            Console.WriteLine("Оберіть режим зведеної таблиці:");
            Console.WriteLine("  1 — кількість вистав");
            Console.WriteLine("  2 — сума каси (ціна × продано квитків, грн)");
            int choice = ReadInt("Ваш вибір (1 або 2): ", 1, 2);
            int mode = (choice == 2) ? 1 : 0;

            double[,] grid = BuildSummaryGrid(mode);
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);

            double[] colTotals = new double[cols];
            double sumOfRowTotals = 0;
            double sumOfColTotals = 0;

            Console.WriteLine();
            Console.WriteLine(mode == 0
                ? "=== Зведена таблиця: кількість вистав (жанр × місяць) ==="
                : "=== Зведена таблиця: сума каси, грн (жанр × місяць) ===");
            Console.WriteLine();

            Console.Write($"{"Жанр",-18}");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{MonthShortNames[j],7}");
            }
            Console.WriteLine($"{"Разом",10}");

            int lineWidth = 18 + cols * 7 + 10;
            Console.WriteLine(new string('-', lineWidth));

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;
                string label = genreActive[i] ? genreNames[i] : $"{genreNames[i]}*";
                if (label.Length > 17)
                {
                    label = label.Substring(0, 17);
                }

                Console.Write($"{label,-18}");

                for (int j = 0; j < cols; j++)
                {
                    double cell = grid[i, j];
                    rowTotal += cell;
                    colTotals[j] += cell;

                    if (mode == 0)
                    {
                        Console.Write($"{(int)Math.Round(cell),7}");
                    }
                    else
                    {
                        Console.Write($"{cell,7:F0}");
                    }
                }

                sumOfRowTotals += rowTotal;
                if (mode == 0)
                {
                    Console.WriteLine($"{(int)Math.Round(rowTotal),10}");
                }
                else
                {
                    Console.WriteLine($"{rowTotal,10:F2}");
                }
            }

            Console.WriteLine(new string('-', lineWidth));
            Console.Write($"{"Разом за міс.",-18}");

            for (int j = 0; j < cols; j++)
            {
                sumOfColTotals += colTotals[j];
                if (mode == 0)
                {
                    Console.Write($"{(int)Math.Round(colTotals[j]),7}");
                }
                else
                {
                    Console.Write($"{colTotals[j],7:F0}");
                }
            }

            if (mode == 0)
            {
                Console.WriteLine($"{(int)Math.Round(sumOfRowTotals),10}");
            }
            else
            {
                Console.WriteLine($"{sumOfRowTotals,10:F2}");
            }

            Console.WriteLine();
            Console.WriteLine("=== Перевірка підсумків ===");
            if (mode == 0)
            {
                Console.WriteLine($"Сума підсумків рядків:  {(int)Math.Round(sumOfRowTotals)}");
                Console.WriteLine($"Сума підсумків стовпців: {(int)Math.Round(sumOfColTotals)}");
            }
            else
            {
                Console.WriteLine($"Сума підсумків рядків:  {sumOfRowTotals:F2} грн");
                Console.WriteLine($"Сума підсумків стовпців: {sumOfColTotals:F2} грн");
            }

            bool totalsMatch = Math.Abs(sumOfRowTotals - sumOfColTotals) < 1e-6;
            Console.WriteLine(totalsMatch
                ? "Результат перевірки: суми збігаються, обхід рядків і стовпців коректний."
                : "УВАГА: суми не збігаються! Перевірте логіку підрахунку.");

            if (perfCount == 0)
            {
                Console.WriteLine("Примітка: сховище вистав наразі порожнє, тому в комірках нулі.");
            }
        }

        static void SeedDefaultGenres()
        {
            string[] initialGenres = { "Драма", "Комедія", "Опера", "Балет" };
            for (int i = 0; i < initialGenres.Length && genreCount < GenreCapacity; i++)
            {
                genreIds[genreCount] = nextGenreId;
                genreNames[genreCount] = initialGenres[i];
                genreActive[genreCount] = true;
                genreCount++;
                nextGenreId++;
            }
        }

        static int FindGenreIndexById(int id)
        {
            for (int i = 0; i < genreCount; i++)
            {
                if (genreIds[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        static string GetGenreName(int id)
        {
            int index = FindGenreIndexById(id);
            if (index >= 0)
            {
                return genreNames[index];
            }
            return "(невідома)";
        }

        static bool IsGenreNameDuplicate(string candidateName)
        {
            for (int i = 0; i < genreCount; i++)
            {
                if (string.Equals(genreNames[i], candidateName, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        static int CountActiveGenres()
        {
            int active = 0;
            for (int i = 0; i < genreCount; i++)
            {
                if (genreActive[i])
                {
                    active++;
                }
            }
            return active;
        }

        static int SelectActiveGenreId(int? optionalCurrentGenreId)
        {
            if (CountActiveGenres() == 0)
            {
                Console.WriteLine("Увага: у довіднику немає активних жанрів.");
                if (optionalCurrentGenreId.HasValue)
                {
                    return optionalCurrentGenreId.Value;
                }
                return -1;
            }

            Console.WriteLine("\nАктивні жанри з довідника:");
            for (int i = 0; i < genreCount; i++)
            {
                if (genreActive[i])
                {
                    Console.WriteLine($"  Код {genreIds[i]} — {genreNames[i]}");
                }
            }

            while (true)
            {
                if (optionalCurrentGenreId.HasValue)
                {
                    Console.Write($"Введіть код активного жанру [поточний: {optionalCurrentGenreId.Value} — {GetGenreName(optionalCurrentGenreId.Value)}] (Enter — залишити): ");
                    string raw = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(raw))
                    {
                        return optionalCurrentGenreId.Value;
                    }

                    if (!int.TryParse(raw.Trim(), out int parsedId))
                    {
                        Console.WriteLine("Помилка: введіть ціле число або натисніть Enter.");
                        continue;
                    }

                    int idx = FindGenreIndexById(parsedId);
                    if (idx >= 0 && genreActive[idx])
                    {
                        return parsedId;
                    }

                    Console.WriteLine("Помилка: жанр не існує або вимкнений. Оберіть активний код зі списку.");
                }
                else
                {
                    int chosenId = ReadInt("Введіть код активного жанру зі списку: ", 1, int.MaxValue);
                    int idx = FindGenreIndexById(chosenId);
                    if (idx >= 0 && genreActive[idx])
                    {
                        return chosenId;
                    }

                    Console.WriteLine("Помилка: вказано неіснуючий або вимкнений код жанру.");
                }
            }
        }

        static void ShowGenresTable()
        {
            if (genreCount == 0)
            {
                Console.WriteLine("Довідник жанрів порожній.");
                return;
            }

            Console.WriteLine($"{"Код",5} | {"Назва жанру",-24} | {"Статус",12}");
            Console.WriteLine(new string('-', 47));

            for (int i = 0; i < genreCount; i++)
            {
                string status = genreActive[i] ? "Активний" : "Вимкнений";
                Console.WriteLine($"{genreIds[i],5} | {genreNames[i],-24} | {status,12}");
            }

            Console.WriteLine(new string('-', 47));
            Console.WriteLine($"Усього позицій у довіднику: {genreCount} / {GenreCapacity}");
        }

        static void AddGenre()
        {
            if (genreCount >= GenreCapacity)
            {
                Console.WriteLine("Довідник жанрів заповнений. Додавання неможливе.");
                return;
            }

            string name = ReadText("Введіть назву нового жанру: ");
            if (IsGenreNameDuplicate(name))
            {
                Console.WriteLine($"Жанр із такою назвою («{name}») уже існує у довіднику.");
                return;
            }

            genreIds[genreCount] = nextGenreId;
            genreNames[genreCount] = name;
            genreActive[genreCount] = true;
            genreCount++;
            nextGenreId++;

            Console.WriteLine($"Жанр №{genreIds[genreCount - 1]} «{name}» додано до довідника.");
        }

        static void ToggleGenreActive(bool activate)
        {
            if (genreCount == 0)
            {
                Console.WriteLine("Довідник жанрів порожній.");
                return;
            }

            ShowGenresTable();
            int id = ReadInt(activate ? "Введіть код жанру для увімкнення: " : "Введіть код жанру для вимкнення: ", 1, int.MaxValue);
            int index = FindGenreIndexById(id);

            if (index == -1)
            {
                Console.WriteLine($"Жанр із кодом {id} не знайдено.");
                return;
            }

            if (genreActive[index] == activate)
            {
                Console.WriteLine(activate
                    ? $"Жанр «{genreNames[index]}» уже активний."
                    : $"Жанр «{genreNames[index]}» уже вимкнений.");
                return;
            }

            genreActive[index] = activate;
            Console.WriteLine(activate
                ? $"Жанр «{genreNames[index]}» увімкнено."
                : $"Жанр «{genreNames[index]}» вимкнено.");
        }

        static int FindIndexByPerfId(int id)
        {
            for (int i = 0; i < perfCount; i++)
            {
                if (perfIds[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        static void SearchByTitleSubstring()
        {
            if (perfCount == 0)
            {
                Console.WriteLine("Сховище вистав порожнє. Пошук неможливий.");
                return;
            }

            string query = ReadText("Введіть фрагмент назви вистави для пошуку: ");
            int matches = 0;
            bool headerPrinted = false;

            for (int i = 0; i < perfCount; i++)
            {
                if (perfTitles[i].Contains(query))
                {
                    if (!headerPrinted)
                    {
                        PrintPerformanceTableHeader();
                        headerPrinted = true;
                    }
                    PrintPerformanceRow(i);
                    matches++;
                }
            }

            if (matches == 0)
            {
                Console.WriteLine($"За фрагментом «{query}» вистав не знайдено.");
                return;
            }

            Console.WriteLine(new string('-', 134));
            Console.WriteLine($"Знайдено збігів: {matches}.");
        }

        static void SearchByPriceRange()
        {
            if (perfCount == 0)
            {
                Console.WriteLine("Сховище вистав порожнє. Пошук неможливий.");
                return;
            }

            double minPrice = ReadDouble("Введіть нижню межу ціни квитка (грн): ", 0, 100000);
            double maxPrice = ReadDouble("Введіть верхню межу ціни квитка (грн): ", 0, 100000);

            if (minPrice > maxPrice)
            {
                Console.WriteLine($"Помилка: нижня межа ({minPrice:F2} грн) не може бути більшою за верхню ({maxPrice:F2} грн).");
                return;
            }

            int matches = 0;
            bool headerPrinted = false;

            for (int i = 0; i < perfCount; i++)
            {
                if (perfTicketPrices[i] >= minPrice && perfTicketPrices[i] <= maxPrice)
                {
                    if (!headerPrinted)
                    {
                        PrintPerformanceTableHeader();
                        headerPrinted = true;
                    }
                    PrintPerformanceRow(i);
                    matches++;
                }
            }

            if (matches == 0)
            {
                Console.WriteLine($"Вистав із ціною квитка в діапазоні від {minPrice:F2} до {maxPrice:F2} грн не знайдено.");
                return;
            }

            Console.WriteLine(new string('-', 134));
            Console.WriteLine($"Знайдено вистав у діапазоні [{minPrice:F2} .. {maxPrice:F2}] грн: {matches}.");
        }

        static void EditPerformance()
        {
            if (perfCount == 0)
            {
                Console.WriteLine("Сховище вистав порожнє. Редагувати нічого.");
                return;
            }

            int id = ReadInt("Введіть номер вистави для редагування: ", 1, int.MaxValue);
            int index = FindIndexByPerfId(id);

            if (index == -1)
            {
                Console.WriteLine($"Виставу №{id} не знайдено.");
                return;
            }

            Console.WriteLine($"\nРедагування вистави №{perfIds[index]} (порожній рядок + Enter залишає поточне значення):");

            string newTitle = ReadOptionalText($"Назва вистави [{perfTitles[index]}]: ", perfTitles[index]);
            int newGenreId = SelectActiveGenreId(perfGenreIds[index]);
            string newDirector = ReadOptionalText($"ПІБ режисера [{perfDirectors[index]}]: ", perfDirectors[index]);
            DateTime newDate = ReadOptionalDateTime($"Дата й час [{perfDates[index]:dd.MM.yyyy HH:mm}]: ", perfDates[index]);
            int newDuration = ReadOptionalInt($"Тривалість у хв [{perfDurations[index]}]: ", 30, 360, perfDurations[index]);
            double newPrice = ReadOptionalDouble($"Ціна квитка (грн) [{perfTicketPrices[index]:F2}]: ", 50, 10000, perfTicketPrices[index]);
            int newSold = ReadOptionalInt($"Продано квитків [{perfTicketsSold[index]}]: ", 0, 2000, perfTicketsSold[index]);

            perfTitles[index] = newTitle;
            perfGenreIds[index] = newGenreId;
            perfDirectors[index] = newDirector;
            perfDates[index] = newDate;
            perfDurations[index] = newDuration;
            perfTicketPrices[index] = newPrice;
            perfTicketsSold[index] = newSold;

            Console.WriteLine($"Виставу №{perfIds[index]} успішно оновлено.");
        }

        static void DeletePerformance()
        {
            if (perfCount == 0)
            {
                Console.WriteLine("Сховище вистав порожнє. Видаляти нічого.");
                return;
            }

            int id = ReadInt("Введіть номер вистави для видалення: ", 1, int.MaxValue);
            int index = FindIndexByPerfId(id);

            if (index == -1)
            {
                Console.WriteLine($"Виставу №{id} не знайдено.");
                return;
            }

            Console.Write($"Видалити виставу №{perfIds[index]} «{perfTitles[index]}»? (так/ні): ");
            string confirm = Console.ReadLine();
            if (confirm == null || confirm.Trim().ToLower() != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            for (int i = index; i < perfCount - 1; i++)
            {
                perfIds[i] = perfIds[i + 1];
                perfTitles[i] = perfTitles[i + 1];
                perfGenreIds[i] = perfGenreIds[i + 1];
                perfDirectors[i] = perfDirectors[i + 1];
                perfDates[i] = perfDates[i + 1];
                perfDurations[i] = perfDurations[i + 1];
                perfTicketPrices[i] = perfTicketPrices[i + 1];
                perfTicketsSold[i] = perfTicketsSold[i + 1];
            }

            perfCount--;
            Console.WriteLine($"Виставу №{id} видалено. Залишилось вистав: {perfCount}.");
        }

        static void CalculatePerformanceSummary(
            out int totalCount,
            out double totalBoxOffice,
            out double maxPrice,
            out int maxPricePerfId,
            out string maxPricePerfTitle,
            out double minPrice,
            out int minPricePerfId,
            out string minPricePerfTitle,
            out double averagePrice,
            out double highestBoxOffice,
            out int highestBoxOfficePerfId,
            out string highestBoxOfficePerfTitle)
        {
            totalCount = perfCount;
            totalBoxOffice = 0;
            averagePrice = 0;

            if (perfCount == 0)
            {
                maxPrice = 0;
                maxPricePerfId = -1;
                maxPricePerfTitle = string.Empty;
                minPrice = 0;
                minPricePerfId = -1;
                minPricePerfTitle = string.Empty;
                highestBoxOffice = 0;
                highestBoxOfficePerfId = -1;
                highestBoxOfficePerfTitle = string.Empty;
                return;
            }

            double priceSum = perfTicketPrices[0];
            double firstBoxOffice = perfTicketPrices[0] * perfTicketsSold[0];

            totalBoxOffice = firstBoxOffice;
            maxPrice = perfTicketPrices[0];
            maxPricePerfId = perfIds[0];
            maxPricePerfTitle = perfTitles[0];

            minPrice = perfTicketPrices[0];
            minPricePerfId = perfIds[0];
            minPricePerfTitle = perfTitles[0];

            highestBoxOffice = firstBoxOffice;
            highestBoxOfficePerfId = perfIds[0];
            highestBoxOfficePerfTitle = perfTitles[0];

            for (int i = 1; i < perfCount; i++)
            {
                double currentPrice = perfTicketPrices[i];
                double currentBoxOffice = currentPrice * perfTicketsSold[i];

                priceSum += currentPrice;
                totalBoxOffice += currentBoxOffice;

                if (currentPrice > maxPrice)
                {
                    maxPrice = currentPrice;
                    maxPricePerfId = perfIds[i];
                    maxPricePerfTitle = perfTitles[i];
                }

                if (currentPrice < minPrice)
                {
                    minPrice = currentPrice;
                    minPricePerfId = perfIds[i];
                    minPricePerfTitle = perfTitles[i];
                }

                if (currentBoxOffice > highestBoxOffice)
                {
                    highestBoxOffice = currentBoxOffice;
                    highestBoxOfficePerfId = perfIds[i];
                    highestBoxOfficePerfTitle = perfTitles[i];
                }
            }

            averagePrice = priceSum / perfCount;
        }

        static void ShowPerformanceSummary()
        {
            if (perfCount == 0)
            {
                Console.WriteLine("Сховище вистав порожнє. Немає даних для підрахунку підсумків.");
                return;
            }

            CalculatePerformanceSummary(
                out int totalCount,
                out double totalBoxOffice,
                out double maxPrice,
                out int maxPricePerfId,
                out string maxPricePerfTitle,
                out double minPrice,
                out int minPricePerfId,
                out string minPricePerfTitle,
                out double averagePrice,
                out double highestBoxOffice,
                out int highestBoxOfficePerfId,
                out string highestBoxOfficePerfTitle);

            Console.WriteLine("=== Підсумки за виставами (один прохід) ===");
            Console.WriteLine($"Кількість вистав:               {totalCount}");
            Console.WriteLine($"Загальна каса всіх вистав:      {totalBoxOffice:F2} грн");
            Console.WriteLine($"Найкасовіша вистава (тема):     «{highestBoxOfficePerfTitle}» (№{highestBoxOfficePerfId}) — {highestBoxOffice:F2} грн");
            Console.WriteLine($"Найбільша ціна квитка:          {maxPrice:F2} грн (вистава №{maxPricePerfId} «{maxPricePerfTitle}»)");
            Console.WriteLine($"Найменша ціна квитка:           {minPrice:F2} грн (вистава №{minPricePerfId} «{minPricePerfTitle}»)");
            Console.WriteLine($"Середня ціна квитка:            {averagePrice:F2} грн");
        }

        static void PrintPerformanceTableHeader()
        {
            Console.WriteLine($"{"№",4} | {"Назва вистави",-22} | {"Жанр",-14} | {"Режисер",-18} | {"Дата й час",-16} | {"Хв",4} | {"Ціна",8} | {"Продано",7} | {"Каса (грн)",11}");
            Console.WriteLine(new string('-', 134));
        }

        static void PrintPerformanceRow(int index)
        {
            double boxOffice = perfTicketPrices[index] * perfTicketsSold[index];
            string genreLabel = GetGenreName(perfGenreIds[index]);
            if (genreLabel.Length > 14)
            {
                genreLabel = genreLabel.Substring(0, 14);
            }

            Console.WriteLine($"{perfIds[index],4} | {perfTitles[index],-22} | {genreLabel,-14} | {perfDirectors[index],-18} | {perfDates[index]:dd.MM.yyyy HH:mm} | {perfDurations[index],4} | {perfTicketPrices[index],8:F2} | {perfTicketsSold[index],7} | {boxOffice,11:F2}");
        }

        static void AddPerformance()
        {
            if (perfCount == Capacity)
            {
                Console.WriteLine("Сховище вистав заповнене. Додавання неможливе.");
                return;
            }

            if (CountActiveGenres() == 0)
            {
                Console.WriteLine("Неможливо додати виставу: у довіднику немає активних жанрів.");
                return;
            }

            string title = ReadText("Назва вистави: ");
            int genreId = SelectActiveGenreId(null);
            if (genreId < 0)
            {
                return;
            }

            string director = ReadText("ПІБ режисера: ");
            DateTime date = ReadDateTime("Дата та час показу (дд.мм.рррр гг:хх): ");
            int duration = ReadInt("Тривалість у хвилинах (від 30 до 360): ", 30, 360);
            double ticketPrice = ReadDouble("Ціна квитка (від 50 до 10000 грн): ", 50, 10000);
            int ticketsSold = ReadInt("Продано квитків (від 0 до 2000): ", 0, 2000);

            perfIds[perfCount] = nextPerfId;
            perfTitles[perfCount] = title;
            perfGenreIds[perfCount] = genreId;
            perfDirectors[perfCount] = director;
            perfDates[perfCount] = date;
            perfDurations[perfCount] = duration;
            perfTicketPrices[perfCount] = ticketPrice;
            perfTicketsSold[perfCount] = ticketsSold;

            perfCount++;
            nextPerfId++;

            Console.WriteLine($"Виставу №{perfIds[perfCount - 1]} «{title}» (жанр: {GetGenreName(genreId)}) успішно додано!");
        }

        static void ShowPerformancesTable()
        {
            if (perfCount == 0)
            {
                Console.WriteLine("Записів про вистави поки немає.");
                return;
            }

            PrintPerformanceTableHeader();

            for (int i = 0; i < perfCount; i++)
            {
                PrintPerformanceRow(i);
            }

            Console.WriteLine(new string('-', 134));
            Console.WriteLine($"Записів: {perfCount}.");

            double maxRevenue = CalculateMaxBoxOffice(perfTicketPrices, perfTicketsSold, perfCount);
            Console.WriteLine($"Максимальна каса однієї вистави (найкасовіша): {maxRevenue:F2} грн.");
        }

        static double CalculateMaxBoxOffice(double[] prices, int[] sold, int count)
        {
            if (count == 0)
            {
                return 0;
            }

            double maxRevenue = prices[0] * sold[0];
            for (int i = 1; i < count; i++)
            {
                double currentRevenue = prices[i] * sold[i];
                if (currentRevenue > maxRevenue)
                {
                    maxRevenue = currentRevenue;
                }
            }
            return maxRevenue;
        }

        static void SeedPerformances()
        {
            string[] sampleTitles = { "Лісова пісня", "Кайдашева сім'я", "Наталка Полтавка", "За двома зайцями", "Тіні забутих предків", "Енеїда" };
            int[] sampleGenres = { 1, 2, 3, 2, 1, 2 };
            string[] sampleDirectors = { "І. Уривський", "О. Білоус", "А. Солов'яненко", "Р. Віктюк", "С. Данченко", "Б. Струтинський" };
            DateTime[] sampleDates = {
                new DateTime(2026, 11, 20, 18, 30, 0),
                new DateTime(2026, 11, 21, 19, 00, 0),
                new DateTime(2026, 11, 22, 17, 00, 0),
                new DateTime(2026, 11, 24, 18, 30, 0),
                new DateTime(2026, 11, 25, 19, 00, 0),
                new DateTime(2026, 11, 27, 18, 00, 0)
            };
            int[] sampleDurations = { 135, 150, 140, 125, 160, 145 };
            double[] samplePrices = { 450.0, 350.0, 500.0, 400.0, 550.0, 380.0 };
            int[] sampleSold = { 320, 410, 280, 450, 390, 310 };

            int added = 0;
            for (int i = 0; i < sampleTitles.Length; i++)
            {
                if (perfCount == Capacity)
                {
                    Console.WriteLine("Сховище заповнилося під час автозаповнення.");
                    break;
                }

                perfIds[perfCount] = nextPerfId;
                perfTitles[perfCount] = sampleTitles[i];
                perfGenreIds[perfCount] = sampleGenres[i];
                perfDirectors[perfCount] = sampleDirectors[i];
                perfDates[perfCount] = sampleDates[i];
                perfDurations[perfCount] = sampleDurations[i];
                perfTicketPrices[perfCount] = samplePrices[i];
                perfTicketsSold[perfCount] = sampleSold[i];

                perfCount++;
                nextPerfId++;
                added++;
            }

            Console.WriteLine($"Додано {added} тестових вистав.");
        }

        static string ReadOptionalText(string prompt, string currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (string.IsNullOrEmpty(input))
                {
                    return currentValue;
                }
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Помилка: рядок не може складатися лише з пробілів.");
            }
        }

        static int ReadOptionalInt(string prompt, int min, int max, int currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    return currentValue;
                }
                if (!int.TryParse(input.Trim(), out int value))
                {
                    Console.WriteLine("Помилка: введено не ціле число. Спробуйте ще раз.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static double ReadOptionalDouble(string prompt, double min, double max, double currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    return currentValue;
                }
                if (!double.TryParse(input.Trim(), out double value))
                {
                    Console.WriteLine("Помилка: введено не число. Спробуйте ще раз.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }

        static DateTime ReadOptionalDateTime(string prompt, DateTime currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    return currentValue;
                }
                if (DateTime.TryParseExact(input.Trim(), "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                {
                    return result;
                }
                Console.WriteLine("Помилка: введіть дату та час у форматі дд.мм.рррр гг:хх (наприклад, 25.11.2026 18:30).");
            }
        }

        static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Помилка: рядок не може бути порожнім.");
            }
        }

        static DateTime ReadDateTime(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                {
                    return result;
                }
                Console.WriteLine("Помилка: введіть дату та час у форматі дд.мм.рррр гг:хх (наприклад, 25.11.2026 18:30).");
            }
        }

        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Помилка: масив заповнений, місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
        }

        static void FillPricesFromInput(double[] values, ref int count, int itemsToAdd, int capacity)
        {
            for (int i = 0; i < itemsToAdd; i++)
            {
                if (count >= capacity)
                {
                    Console.WriteLine("Досягнуто максимальної місткості масиву.");
                    break;
                }

                double price = ReadDouble($"Введіть ціну квитка #{count + 1}: ", 10, 10000);
                AddValue(values, ref count, price, capacity);
            }
        }

        static void PrintPricesTable(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Список цін квитків порожній.");
                return;
            }

            Console.WriteLine($"{"№",5} | {"Ціна квитка (грн)",18}");
            Console.WriteLine(new string('-', 26));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,5} | {values[i],18:F2}");
            }
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: некоректний номер елемента для видалення.");
                return;
            }

            double removedValue = values[index];

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            values[count - 1] = 0;
            count--;
            Console.WriteLine($"Запис №{index + 1} ({removedValue:F2} грн) видалено. Залишилось записів: {count}");
        }

        static void CalculateStatistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }
            average = count > 0 ? sum / count : 0;
        }

        static void FindMaxPrice(double[] values, int count, out double maxValue, out int maxIndex)
        {
            if (count <= 0)
            {
                maxValue = 0;
                maxIndex = -1;
                return;
            }

            maxValue = values[0];
            maxIndex = 0;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxIndex = i;
                }
            }
        }

        static void ShowStatistics(double[] values, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Немає даних для розрахунку статистики (масив порожній).");
                return;
            }

            CalculateStatistics(values, count, out double totalSum, out double avgPrice);
            FindMaxPrice(values, count, out double maxPrice, out int maxIdx);

            Console.WriteLine("=== Статистика вартості квитків ===");
            Console.WriteLine($"Кількість квитків:   {count}");
            Console.WriteLine($"Загальна сума:       {totalSum:F2} грн");
            Console.WriteLine($"Середня ціна:        {avgPrice:F2} грн");
            Console.WriteLine($"Найдорожчий квиток:  {maxPrice:F2} грн (запис №{maxIdx + 1})");
        }

        static void RunExperiment()
        {
            Console.WriteLine("=== Дослід: передавання значимого (int) та посилального (int[]) типів ===\n");

            int ticketQuota = 50;
            Console.WriteLine($"[int] До виклику методу:    ticketQuota = {ticketQuota}");
            TryChangeIntByValue(ticketQuota);
            Console.WriteLine($"[int] Після виклику методу: ticketQuota = {ticketQuota} (не змінилося, бо передалася копія)\n");

            int[] sectorSeats = { 50, 70, 90 };
            Console.WriteLine($"[int[]] До виклику методу:    sectorSeats[0] = {sectorSeats[0]}");
            ChangeArrayElement(sectorSeats);
            Console.WriteLine($"[int[]] Після виклику методу: sectorSeats[0] = {sectorSeats[0]} (змінилося, бо передалося посилання на масив)");
        }

        static void TryChangeIntByValue(int value)
        {
            value += 100;
        }

        static void ChangeArrayElement(int[] array)
        {
            array[0] += 100;
        }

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

        static double CalculateTicketPrice(double basePrice, double coefficient)
        {
            return basePrice * coefficient;
        }

        static void HandleTabulation()
        {
            double from = ReadDouble("Введіть початковий коефіцієнт (від 0,5 до 5,0): ", 0.5, 5.0);
            double to = ReadDouble($"Введіть кінцевий коефіцієнт (від {from:F2} до 10,0): ", from, 10.0);
            double step = ReadDouble("Введіть крок зміни коефіцієнта (від 0,05 до 2,0): ", 0.05, 2.0);

            Console.WriteLine();
            ShowTicketCostTable(from, to, step);
        }

        static void ShowTicketCostTable(double from, double to, double step)
        {
            if (step <= 0 || from > to)
            {
                Console.WriteLine("Некоректні межі або крок для табулювання.");
                return;
            }

            double basePrice = 250.0;
            Console.WriteLine($"Табулювання вартості квитка (базова ціна: {basePrice:F2} грн)");
            Console.WriteLine($"{"Коефіцієнт",12} | {"Ціна квитка",14} | {"Збір (5%)",12}");
            Console.WriteLine(new string('-', 44));

            for (double coef = from; coef <= to + 1e-9; coef += step)
            {
                double finalPrice = CalculateTicketPrice(basePrice, coef);
                double serviceFee = finalPrice * 0.05;
                Console.WriteLine($"{coef,12:F2} | {finalPrice,14:F2} | {serviceFee,12:F2}");
            }
        }

        static void ShowSalesTable()
        {
            int rows = ReadInt("Введіть кількість секторів залу (від 1 до 20): ", 1, 20);
            int cols = ReadInt("Введіть кількість днів показу (від 1 до 14): ", 1, 14);

            Console.WriteLine("\nКількість проданих квитків за секторами (рядки) та днями показу (стовпці):\n");

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            Console.Write($"{"Сектор \\ День",-15}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{$"День {col}",9}");
            }
            Console.WriteLine($"{"Разом",10}");
            Console.WriteLine(new string('-', 15 + cols * 9 + 10));

            for (int row = 1; row <= rows; row++)
            {
                int rowTotal = 0;
                Console.Write($"{$"Сектор {row}",-15}");

                for (int col = 1; col <= cols; col++)
                {
                    int ticketsSold = (row * 5) + (col * 3);
                    rowTotal += ticketsSold;
                    colTotals[col - 1] += ticketsSold;

                    Console.Write($"{ticketsSold,9}");
                }

                grandTotal += rowTotal;
                Console.WriteLine($"{rowTotal,10}");
            }

            Console.WriteLine(new string('-', 15 + cols * 9 + 10));
            Console.Write($"{"Всього за день",-15}");
            for (int col = 0; col < cols; col++)
            {
                Console.Write($"{colTotals[col],9}");
            }
            Console.WriteLine($"{grandTotal,10}");
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (!double.TryParse(Console.ReadLine(), out double value))
                {
                    Console.WriteLine("Помилка: введено не число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (!int.TryParse(Console.ReadLine(), out int value))
                {
                    Console.WriteLine("Помилка: введено не ціле число. Спробуйте ще раз.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }
    }
}