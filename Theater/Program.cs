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

            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = NormalizeWhitespace(Console.ReadLine());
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

                    case "9":
                        ShowGenresTable();
                        Pause();
                        break;

                    case "10":
                        AddGenre();
                        Pause();
                        break;

                    case "11":
                        ToggleGenreActive(false);
                        Pause();
                        break;

                    case "12":
                        ToggleGenreActive(true);
                        Pause();
                        break;

                    case "13":
                        ShowGenreMonthSummaryTable();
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

        static string NormalizeWhitespace(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            string normalized = input.Trim();
            while (normalized.Contains("  "))
            {
                normalized = normalized.Replace("  ", " ");
            }

            return normalized;
        }

        static bool IsMeaningfulText(string value, int minLength, bool allowDigits)
        {
            string clean = NormalizeWhitespace(value);
            if (clean.Length < minLength)
            {
                return false;
            }

            int significantChars = 0;
            for (int i = 0; i < clean.Length; i++)
            {
                char c = clean[i];
                bool isLetter = char.IsLetter(c);
                bool isDigit = allowDigits && char.IsDigit(c);
                bool isAllowedPunctuation = c == ' ' || c == '-' || c == '\'' || c == '’' || c == '.';

                if (!isLetter && !isDigit && !isAllowedPunctuation)
                {
                    return false;
                }

                if (isLetter || isDigit)
                {
                    significantChars++;
                }
            }

            return significantChars >= minLength;
        }

        static bool IsValidNameOrTitle(string value, int minLetters = 2)
        {
            string clean = NormalizeWhitespace(value);
            if (clean.Length < minLetters)
            {
                return false;
            }

            int letterCount = 0;
            for (int i = 0; i < clean.Length; i++)
            {
                char c = clean[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (c != ' ' && c != '-' && c != '\'' && c != '’' && c != '.')
                {
                    return false;
                }
            }

            return letterCount >= minLetters;
        }

        static bool ContainsNormalizedIgnoreCase(string source, string query)
        {
            string cleanSource = NormalizeWhitespace(source);
            string cleanQuery = NormalizeWhitespace(query);

            if (cleanQuery.Length == 0)
            {
                return false;
            }

            return cleanSource.IndexOf(cleanQuery, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static string TruncateWithEllipsis(string text, int maxWidth)
        {
            string safe = NormalizeWhitespace(text);
            if (maxWidth <= 0)
            {
                return string.Empty;
            }

            if (safe.Length <= maxWidth)
            {
                return safe;
            }

            if (maxWidth == 1)
            {
                return "…";
            }

            return safe.Substring(0, maxWidth - 1) + "…";
        }

        static string FitCell(string text, int width, bool alignRight = false)
        {
            string fitted = TruncateWithEllipsis(text, width);
            return alignRight ? fitted.PadLeft(width) : fitted.PadRight(width);
        }

        static void ShowMenu()
        {
            Console.WriteLine("=== Театр ===");
            Console.WriteLine("1  — показати всі вистави");
            Console.WriteLine("2  — додати виставу");
            Console.WriteLine("3  — знайти вистави за частиною назви");
            Console.WriteLine("4  — знайти вистави за діапазоном ціни квитка");
            Console.WriteLine("5  — змінити виставу за номером");
            Console.WriteLine("6  — видалити виставу за номером");
            Console.WriteLine("7  — підсумки за виставами (один прохід)");
            Console.WriteLine("8  — заповнити тестовими даними (6 вистав)");
            Console.WriteLine("9  — показати довідник жанрів");
            Console.WriteLine("10 — додати жанр до довідника");
            Console.WriteLine("11 — вимкнути жанр (деактивувати)");
            Console.WriteLine("12 — увімкнути жанр (активувати)");
            Console.WriteLine("13 — зведена таблиця (жанри × місяці та підсумки)");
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

            const int genreColWidth = 18;
            const int monthColWidth = 7;
            const int totalColWidth = 10;

            Console.Write(FitCell("Жанр", genreColWidth));
            for (int j = 0; j < cols; j++)
            {
                Console.Write(FitCell(MonthShortNames[j], monthColWidth, alignRight: true));
            }
            Console.WriteLine(FitCell("Разом", totalColWidth, alignRight: true));

            int lineWidth = genreColWidth + cols * monthColWidth + totalColWidth;
            Console.WriteLine(new string('-', lineWidth));

            for (int i = 0; i < rows; i++)
            {
                double rowTotal = 0;
                string rawLabel = genreActive[i] ? genreNames[i] : $"{genreNames[i]}*";
                Console.Write(FitCell(rawLabel, genreColWidth));

                for (int j = 0; j < cols; j++)
                {
                    double cell = grid[i, j];
                    rowTotal += cell;
                    colTotals[j] += cell;

                    if (mode == 0)
                    {
                        Console.Write(FitCell(((int)Math.Round(cell)).ToString(), monthColWidth, alignRight: true));
                    }
                    else
                    {
                        Console.Write(FitCell(cell.ToString("F0"), monthColWidth, alignRight: true));
                    }
                }

                sumOfRowTotals += rowTotal;
                if (mode == 0)
                {
                    Console.WriteLine(FitCell(((int)Math.Round(rowTotal)).ToString(), totalColWidth, alignRight: true));
                }
                else
                {
                    Console.WriteLine(FitCell(rowTotal.ToString("F2"), totalColWidth, alignRight: true));
                }
            }

            Console.WriteLine(new string('-', lineWidth));
            Console.Write(FitCell("Разом за міс.", genreColWidth));

            for (int j = 0; j < cols; j++)
            {
                sumOfColTotals += colTotals[j];
                if (mode == 0)
                {
                    Console.Write(FitCell(((int)Math.Round(colTotals[j])).ToString(), monthColWidth, alignRight: true));
                }
                else
                {
                    Console.Write(FitCell(colTotals[j].ToString("F0"), monthColWidth, alignRight: true));
                }
            }

            if (mode == 0)
            {
                Console.WriteLine(FitCell(((int)Math.Round(sumOfRowTotals)).ToString(), totalColWidth, alignRight: true));
            }
            else
            {
                Console.WriteLine(FitCell(sumOfRowTotals.ToString("F2"), totalColWidth, alignRight: true));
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
                genreNames[genreCount] = NormalizeWhitespace(initialGenres[i]);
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
            string cleanCandidate = NormalizeWhitespace(candidateName);
            for (int i = 0; i < genreCount; i++)
            {
                if (string.Equals(NormalizeWhitespace(genreNames[i]), cleanCandidate, StringComparison.OrdinalIgnoreCase))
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
                    string trimmed = NormalizeWhitespace(Console.ReadLine());
                    if (trimmed.Length == 0)
                    {
                        return optionalCurrentGenreId.Value;
                    }

                    if (!int.TryParse(trimmed, out int parsedId))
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

            Console.WriteLine($"{FitCell("Код", 5, alignRight: true)} | {FitCell("Назва жанру", 24)} | {FitCell("Статус", 12)}");
            Console.WriteLine(new string('-', 47));

            for (int i = 0; i < genreCount; i++)
            {
                string status = genreActive[i] ? "Активний" : "Вимкнений";
                Console.WriteLine($"{FitCell(genreIds[i].ToString(), 5, alignRight: true)} | {FitCell(genreNames[i], 24)} | {FitCell(status, 12)}");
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

            string name = ReadMeaningfulText("Введіть назву нового жанру: ", minLength: 2, allowDigits: false);
            if (!IsValidNameOrTitle(name, minLetters: 2))
            {
                Console.WriteLine("Помилка: назва жанру має містити щонайменше 2 літери та не містити цифр або спецсимволів.");
                return;
            }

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

            string query = ReadMeaningfulText("Введіть фрагмент назви вистави для пошуку: ", minLength: 1, allowDigits: true);
            int matches = 0;
            bool headerPrinted = false;

            for (int i = 0; i < perfCount; i++)
            {
                if (ContainsNormalizedIgnoreCase(perfTitles[i], query))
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

            string newTitle = ReadOptionalMeaningfulText($"Назва вистави [{perfTitles[index]}]: ", perfTitles[index], minLength: 2, allowDigits: true);
            int newGenreId = SelectActiveGenreId(perfGenreIds[index]);
            string newDirector = ReadOptionalMeaningfulText($"ПІБ режисера [{perfDirectors[index]}]: ", perfDirectors[index], minLength: 2, allowDigits: false);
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
            string confirm = NormalizeWhitespace(Console.ReadLine());
            if (!string.Equals(confirm, "так", StringComparison.OrdinalIgnoreCase))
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
            Console.WriteLine(
                $"{FitCell("№", 4, alignRight: true)} | " +
                $"{FitCell("Назва вистави", 22)} | " +
                $"{FitCell("Жанр", 14)} | " +
                $"{FitCell("Режисер", 18)} | " +
                $"{FitCell("Дата й час", 16)} | " +
                $"{FitCell("Хв", 4, alignRight: true)} | " +
                $"{FitCell("Ціна", 8, alignRight: true)} | " +
                $"{FitCell("Продано", 7, alignRight: true)} | " +
                $"{FitCell("Каса (грн)", 11, alignRight: true)}");
            Console.WriteLine(new string('-', 134));
        }

        static void PrintPerformanceRow(int index)
        {
            double boxOffice = perfTicketPrices[index] * perfTicketsSold[index];
            string genreLabel = GetGenreName(perfGenreIds[index]);
            string formattedDate = perfDates[index].ToString("dd.MM.yyyy HH:mm");

            Console.WriteLine(
                $"{FitCell(perfIds[index].ToString(), 4, alignRight: true)} | " +
                $"{FitCell(perfTitles[index], 22)} | " +
                $"{FitCell(genreLabel, 14)} | " +
                $"{FitCell(perfDirectors[index], 18)} | " +
                $"{FitCell(formattedDate, 16)} | " +
                $"{FitCell(perfDurations[index].ToString(), 4, alignRight: true)} | " +
                $"{FitCell(perfTicketPrices[index].ToString("F2"), 8, alignRight: true)} | " +
                $"{FitCell(perfTicketsSold[index].ToString(), 7, alignRight: true)} | " +
                $"{FitCell(boxOffice.ToString("F2"), 11, alignRight: true)}");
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

            string title = ReadMeaningfulText("Назва вистави: ", minLength: 2, allowDigits: true);
            int genreId = SelectActiveGenreId(null);
            if (genreId < 0)
            {
                return;
            }

            string director = ReadMeaningfulText("ПІБ режисера: ", minLength: 2, allowDigits: false);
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
                perfTitles[perfCount] = NormalizeWhitespace(sampleTitles[i]);
                perfGenreIds[perfCount] = sampleGenres[i];
                perfDirectors[perfCount] = NormalizeWhitespace(sampleDirectors[i]);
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

        static string ReadOptionalMeaningfulText(string prompt, string currentValue, int minLength, bool allowDigits)
        {
            while (true)
            {
                Console.Write(prompt);
                string normalized = NormalizeWhitespace(Console.ReadLine());
                if (normalized.Length == 0)
                {
                    return NormalizeWhitespace(currentValue);
                }

                if (IsMeaningfulText(normalized, minLength, allowDigits))
                {
                    return normalized;
                }

                Console.WriteLine($"Помилка: введіть змістовний текст (мінімум {minLength} значущі символи, без зайвих спецсимволів).");
            }
        }

        static int ReadOptionalInt(string prompt, int min, int max, int currentValue)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = NormalizeWhitespace(Console.ReadLine());
                if (input.Length == 0)
                {
                    return currentValue;
                }
                if (!int.TryParse(input, out int value))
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
                string input = NormalizeWhitespace(Console.ReadLine());
                if (input.Length == 0)
                {
                    return currentValue;
                }
                if (!double.TryParse(input, out double value))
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
                string input = NormalizeWhitespace(Console.ReadLine());
                if (input.Length == 0)
                {
                    return currentValue;
                }
                if (DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                {
                    return result;
                }
                Console.WriteLine("Помилка: введіть дату та час у форматі дд.мм.рррр гг:хх (наприклад, 25.11.2026 18:30).");
            }
        }

        static string ReadMeaningfulText(string prompt, int minLength, bool allowDigits)
        {
            while (true)
            {
                Console.Write(prompt);
                string normalized = NormalizeWhitespace(Console.ReadLine());
                if (IsMeaningfulText(normalized, minLength, allowDigits))
                {
                    return normalized;
                }
                Console.WriteLine($"Помилка: введіть змістовний рядок (мінімум {minLength} значущі символи, без порожніх або випадкових символів).");
            }
        }

        static DateTime ReadDateTime(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = NormalizeWhitespace(Console.ReadLine());
                if (DateTime.TryParseExact(input, "dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime result))
                {
                    return result;
                }
                Console.WriteLine("Помилка: введіть дату та час у форматі дд.мм.рррр гг:хх (наприклад, 25.11.2026 18:30).");
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = NormalizeWhitespace(Console.ReadLine());
                if (!double.TryParse(input, out double value))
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
                string input = NormalizeWhitespace(Console.ReadLine());
                if (!int.TryParse(input, out int value))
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