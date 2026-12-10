using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Theater
{
    internal class Program
    {
        const int UserCapacity = 50;
        static int[] userIds = new int[UserCapacity];
        static string[] userLogins = new string[UserCapacity];
        static int[] userPasswordHashes = new int[UserCapacity];
        static string[] userRoles = new string[UserCapacity];
        static bool[] userActive = new bool[UserCapacity];
        static int userCount = 0;
        static int nextUserId = 1;

        static int currentUserIndex = -1;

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

        const string UsersFileName = "theater_users.txt";
        const string GenresFileName = "theater_genres.txt";
        const string PerformancesFileName = "theater_performances.txt";

        const string CsvSeparator = ";";
        const string CsvFileName = "performances.csv";

        static readonly string[] MonthShortNames =
        {
            "Січ", "Лют", "Бер", "Кві", "Тра", "Чер",
            "Лип", "Сер", "Вер", "Жов", "Лис", "Гру"
        };

        static double AnalyzePriceLoop(double[] prices, int count, out double maxPrice, out int maxIndex)
        {
            double sum = 0.0;
            maxPrice = 0.0;
            maxIndex = -1;

            if (count <= 0 || prices == null)
            {
                return 0.0;
            }

            maxPrice = prices[0];
            maxIndex = 0;

            for (int i = 0; i < count; i++)
            {
                double currentPrice = prices[i];
                sum += currentPrice;

                if (currentPrice > maxPrice)
                {
                    maxPrice = currentPrice;
                    maxIndex = i;
                }
            }

            return sum / count;
        }

        static string Escape(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            string escapedQuotes = value.Replace("\"", "\"\"");
            bool needsQuotes = escapedQuotes.Contains(CsvSeparator) ||
                               escapedQuotes.Contains("\"") ||
                               escapedQuotes.Contains("\n") ||
                               escapedQuotes.Contains("\r");

            if (!needsQuotes)
            {
                return escapedQuotes;
            }

            return "\"" + escapedQuotes + "\"";
        }

        static bool TryParseCsvLine(string line, string separator, out string[] fields)
        {
            fields = Array.Empty<string>();
            if (line == null)
            {
                return false;
            }

            string[] temp = new string[16];
            int count = 0;
            StringBuilder current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (inQuotes)
                {
                    if (c == '"')
                    {
                        if (i + 1 < line.Length && line[i + 1] == '"')
                        {
                            current.Append('"');
                            i++;
                        }
                        else
                        {
                            inQuotes = false;
                        }
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
                else
                {
                    if (c == '"')
                    {
                        inQuotes = true;
                    }
                    else if (i + separator.Length <= line.Length &&
                             line.Substring(i, separator.Length) == separator)
                    {
                        if (count >= temp.Length)
                        {
                            return false;
                        }
                        temp[count++] = current.ToString();
                        current.Clear();
                        i += separator.Length - 1;
                    }
                    else
                    {
                        current.Append(c);
                    }
                }
            }

            if (inQuotes)
            {
                return false;
            }

            if (count >= temp.Length)
            {
                return false;
            }

            temp[count++] = current.ToString();

            fields = new string[count];
            for (int i = 0; i < count; i++)
            {
                fields[i] = temp[i];
            }

            return true;
        }

        static void ExportCsv()
        {
            if (perfCount == 0)
            {
                Console.WriteLine("Увага: сховище вистав порожнє. Буде створено CSV лише із заголовком (0 записів даних).");
            }

            string path = PathTo(CsvFileName);
            string[] lines = new string[perfCount + 1];

            lines[0] = string.Join(
                CsvSeparator,
                "Номер",
                "Назва",
                "КодЖанру",
                "Режисер",
                "ДатаЧас",
                "Тривалість",
                "Ціна",
                "Продано");

            for (int i = 0; i < perfCount; i++)
            {
                lines[i + 1] = string.Join(
                    CsvSeparator,
                    perfIds[i].ToString(CultureInfo.InvariantCulture),
                    Escape(perfTitles[i]),
                    perfGenreIds[i].ToString(CultureInfo.InvariantCulture),
                    Escape(perfDirectors[i]),
                    perfDates[i].ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
                    perfDurations[i].ToString(CultureInfo.InvariantCulture),
                    perfTicketPrices[i].ToString("F2", CultureInfo.InvariantCulture),
                    perfTicketsSold[i].ToString(CultureInfo.InvariantCulture));
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Експорт у CSV завершено. Вивантажено записів: {perfCount}");
                Console.WriteLine($"Файл: {path}");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Немає прав на запис у файл «{path}».");
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Директорію для файлу «{path}» не знайдено.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося записати CSV-файл: {ex.Message}");
                Console.WriteLine("Можливо, файл зараз відкритий в Excel або іншій програмі.");
            }
        }

        static void ImportCsv()
        {
            string path = PathTo(CsvFileName);

            Console.WriteLine("Оберіть режим імпорту:");
            Console.WriteLine("  1 — Додати прочитані записи до наявних вистав");
            Console.WriteLine("  2 — Замінити всі наявні вистави записами з CSV");
            int mode = ReadInt("Ваш вибір (1 або 2): ", 1, 2);

            string[] lines;
            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"CSV-файл «{path}» не знайдено.");
                return;
            }
            catch (DirectoryNotFoundException)
            {
                Console.WriteLine($"Директорію для CSV-файлу «{path}» не знайдено.");
                return;
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine($"Немає прав на читання файлу «{path}».");
                return;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося прочитати CSV-файл: {ex.Message}");
                Console.WriteLine("Можливо, файл зараз відкритий в іншій програмі.");
                return;
            }

            if (lines.Length == 0)
            {
                Console.WriteLine("CSV-файл порожній (0 рядків). Імпорт не виконано.");
                return;
            }

            int[] backupIds = new int[Capacity];
            string[] backupTitles = new string[Capacity];
            int[] backupGenreIds = new int[Capacity];
            string[] backupDirectors = new string[Capacity];
            DateTime[] backupDates = new DateTime[Capacity];
            int[] backupDurations = new int[Capacity];
            double[] backupPrices = new double[Capacity];
            int[] backupSold = new int[Capacity];
            int backupCount = perfCount;
            int backupNextId = nextPerfId;

            if (mode == 2)
            {
                for (int i = 0; i < perfCount; i++)
                {
                    backupIds[i] = perfIds[i];
                    backupTitles[i] = perfTitles[i];
                    backupGenreIds[i] = perfGenreIds[i];
                    backupDirectors[i] = perfDirectors[i];
                    backupDates[i] = perfDates[i];
                    backupDurations[i] = perfDurations[i];
                    backupPrices[i] = perfTicketPrices[i];
                    backupSold[i] = perfTicketsSold[i];
                }

                perfCount = 0;
                nextPerfId = 1;
            }

            string[] rejectedDetails = new string[lines.Length + 1];
            int rejectedCount = 0;
            int acceptedCount = 0;
            int overflowLeftCount = 0;
            int readRowsCount = 0;

            int maxId = 0;
            for (int i = 0; i < perfCount; i++)
            {
                if (perfIds[i] > maxId)
                {
                    maxId = perfIds[i];
                }
            }

            for (int i = 0; i < lines.Length; i++)
            {
                int lineNum = i + 1;
                string line = lines[i];

                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                if (readRowsCount == 0 && rejectedCount == 0)
                {
                    if (TryParseCsvLine(line, CsvSeparator, out string[] headerProbe) && headerProbe.Length > 0)
                    {
                        string firstCell = NormalizeWhitespace(headerProbe[0]);
                        if (!int.TryParse(firstCell, NumberStyles.Integer, CultureInfo.InvariantCulture, out _))
                        {
                            continue;
                        }
                    }
                }

                readRowsCount++;

                if (perfCount >= Capacity)
                {
                    overflowLeftCount++;
                    rejectedDetails[rejectedCount++] = $"рядок {lineNum}: перевищено місткість сховища ({Capacity})";
                    continue;
                }

                if (!TryParseCsvLine(line, CsvSeparator, out string[] parts))
                {
                    rejectedDetails[rejectedCount++] = $"рядок {lineNum}: некоректні лапки або структура CSV";
                    continue;
                }

                if (parts.Length != 8)
                {
                    rejectedDetails[rejectedCount++] = $"рядок {lineNum}: полів {parts.Length} замість 8";
                    continue;
                }

                string idText = NormalizeWhitespace(parts[0]);
                if (!int.TryParse(idText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
                {
                    rejectedDetails[rejectedCount++] = $"рядок {lineNum}: «{idText}» не є коректним номером";
                    continue;
                }

                string title = NormalizeWhitespace(parts[1]);
                if (!IsMeaningfulText(title, minLength: 2, allowDigits: true))
                {
                    rejectedDetails[rejectedCount++] = $"рядок {lineNum}: некоректна назва вистави «{title}»";
                    continue;
                }

                string genreText = NormalizeWhitespace(parts[2]);
                if (!int.TryParse(genreText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int genreId) || genreId <= 0)
                {
                    rejectedDetails[rejectedCount++] = $"рядок {lineNum}: «{genreText}» не є коректним кодом жанру";
                    continue;
                }

                string director = NormalizeWhitespace(parts[3]);
                if (!IsMeaningfulText(director, minLength: 2, allowDigits: false))
                {
                    rejectedDetails[rejectedCount++] = $"рядок {lineNum}: некоректне ПІБ режисера «{director}»";
                    continue;
                }

                string dateText = NormalizeWhitespace(parts[4]);
                if (!DateTime.TryParseExact(
                    dateText,
                    "dd.MM.yyyy HH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime dateValue))
                {
                    rejectedDetails[rejectedCount++] = $"рядок {lineNum}: дата «{dateText}» не відповідає формату дд.мм.рррр гг:хх або не існує";
                    continue;
                }

                string durationText = NormalizeWhitespace(parts[5]);
                if (!int.TryParse(durationText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int duration) || duration < 30 || duration > 360)
                {
                    rejectedDetails[rejectedCount++] = $"рядок {lineNum}: тривалість «{durationText}» поза діапазоном [30..360]";
                    continue;
                }

                string priceText = NormalizeWhitespace(parts[6]);
                if (!double.TryParse(priceText, NumberStyles.Float, CultureInfo.InvariantCulture, out double price) || double.IsNaN(price) || double.IsInfinity(price) || price < 50 || price > 10000)
                {
                    rejectedDetails[rejectedCount++] = $"рядок {lineNum}: ціна «{priceText}» некоректна або поза діапазоном [50..10000]";
                    continue;
                }

                string soldText = NormalizeWhitespace(parts[7]);
                if (!int.TryParse(soldText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int sold) || sold < 0 || sold > 2000)
                {
                    rejectedDetails[rejectedCount++] = $"рядок {lineNum}: кількість квитків «{soldText}» поза діапазоном [0..2000]";
                    continue;
                }

                int finalId = id;
                if (mode == 1 && FindIndexByPerfId(finalId) >= 0)
                {
                    finalId = maxId + 1;
                }

                perfIds[perfCount] = finalId;
                perfTitles[perfCount] = title;
                perfGenreIds[perfCount] = genreId;
                perfDirectors[perfCount] = director;
                perfDates[perfCount] = dateValue;
                perfDurations[perfCount] = duration;
                perfTicketPrices[perfCount] = price;
                perfTicketsSold[perfCount] = sold;

                perfCount++;
                acceptedCount++;

                if (finalId > maxId)
                {
                    maxId = finalId;
                }
            }

            if (mode == 2 && acceptedCount == 0 && readRowsCount > 0)
            {
                for (int i = 0; i < backupCount; i++)
                {
                    perfIds[i] = backupIds[i];
                    perfTitles[i] = backupTitles[i];
                    perfGenreIds[i] = backupGenreIds[i];
                    perfDirectors[i] = backupDirectors[i];
                    perfDates[i] = backupDates[i];
                    perfDurations[i] = backupDurations[i];
                    perfTicketPrices[i] = backupPrices[i];
                    perfTicketsSold[i] = backupSold[i];
                }
                perfCount = backupCount;
                nextPerfId = backupNextId;
            }
            else
            {
                nextPerfId = maxId + 1;
            }

            Console.WriteLine();
            Console.WriteLine("=== Звіт про імпорт CSV ===");
            Console.WriteLine($"Прочитано рядків даних: {readRowsCount}");
            Console.WriteLine($"Прийнято:               {acceptedCount}");
            Console.WriteLine($"Відкинуто:              {rejectedCount}");

            if (overflowLeftCount > 0)
            {
                Console.WriteLine($"Увага: сховище вміщує максимум {Capacity} записів. Завантажено доступне; лишилося поза межами сховища рядків: {overflowLeftCount}.");
            }

            if (rejectedCount > 0)
            {
                Console.WriteLine("Перелік відкинутих рядків:");
                for (int i = 0; i < rejectedCount; i++)
                {
                    Console.WriteLine($"  - {rejectedDetails[i]}");
                }
            }
        }

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static string SanitizeField(string value)
        {
            string clean = NormalizeWhitespace(value);
            return clean.Replace(';', ',').Replace("\r", " ").Replace("\n", " ");
        }

        static string UserRecordToLine(int i)
        {
            return userIds[i] + ";" +
                   SanitizeField(userLogins[i]) + ";" +
                   userPasswordHashes[i] + ";" +
                   SanitizeField(userRoles[i]) + ";" +
                   (userActive[i] ? "1" : "0");
        }

        static string GenreRecordToLine(int i)
        {
            return genreIds[i] + ";" +
                   SanitizeField(genreNames[i]) + ";" +
                   (genreActive[i] ? "1" : "0");
        }

        static string PerformanceRecordToLine(int i)
        {
            return perfIds[i] + ";" +
                   SanitizeField(perfTitles[i]) + ";" +
                   perfGenreIds[i] + ";" +
                   SanitizeField(perfDirectors[i]) + ";" +
                   perfDates[i].ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture) + ";" +
                   perfDurations[i] + ";" +
                   perfTicketPrices[i].ToString(CultureInfo.InvariantCulture) + ";" +
                   perfTicketsSold[i];
        }

        static void SaveAllToFiles(bool verbose = true)
        {
            string usersPath = PathTo(UsersFileName);
            string genresPath = PathTo(GenresFileName);
            string perfsPath = PathTo(PerformancesFileName);

            string[] userLines = new string[userCount];
            for (int i = 0; i < userCount; i++)
            {
                userLines[i] = UserRecordToLine(i);
            }

            string[] genreLines = new string[genreCount];
            for (int i = 0; i < genreCount; i++)
            {
                genreLines[i] = GenreRecordToLine(i);
            }

            string[] perfLines = new string[perfCount];
            for (int i = 0; i < perfCount; i++)
            {
                perfLines[i] = PerformanceRecordToLine(i);
            }

            File.WriteAllLines(usersPath, userLines, Encoding.UTF8);
            File.WriteAllLines(genresPath, genreLines, Encoding.UTF8);
            File.WriteAllLines(perfsPath, perfLines, Encoding.UTF8);

            if (verbose)
            {
                Console.WriteLine("Дані успішно збережено у файли (UTF-8):");
                Console.WriteLine($"  Користувачі ({userCount}): {usersPath}");
                Console.WriteLine($"  Жанри ({genreCount}):       {genresPath}");
                Console.WriteLine($"  Вистави ({perfCount}):     {perfsPath}");
            }
        }

        static void LoadUsersFromFile(out bool foundFile, out int loadedCount, out int skippedLines)
        {
            string path = PathTo(UsersFileName);
            loadedCount = 0;
            skippedLines = 0;
            userCount = 0;
            nextUserId = 1;

            if (!File.Exists(path))
            {
                foundFile = false;
                return;
            }

            foundFile = true;
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                if (userCount >= UserCapacity)
                {
                    skippedLines++;
                    continue;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 5)
                {
                    skippedLines++;
                    continue;
                }

                if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
                {
                    skippedLines++;
                    continue;
                }

                string login = NormalizeWhitespace(parts[1]);
                if (login.Length < 3)
                {
                    skippedLines++;
                    continue;
                }

                if (!int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int hash))
                {
                    skippedLines++;
                    continue;
                }

                string role = NormalizeWhitespace(parts[3]).ToLowerInvariant();
                if (role != "admin" && role != "user")
                {
                    skippedLines++;
                    continue;
                }

                string activeRaw = NormalizeWhitespace(parts[4]).ToLowerInvariant();
                bool active;
                if (activeRaw == "1" || activeRaw == "true")
                {
                    active = true;
                }
                else if (activeRaw == "0" || activeRaw == "false")
                {
                    active = false;
                }
                else
                {
                    skippedLines++;
                    continue;
                }

                userIds[userCount] = id;
                userLogins[userCount] = login;
                userPasswordHashes[userCount] = hash;
                userRoles[userCount] = role;
                userActive[userCount] = active;
                userCount++;
                loadedCount++;

                if (id > maxId)
                {
                    maxId = id;
                }
            }

            nextUserId = maxId + 1;
        }

        static void LoadGenresFromFile(out bool foundFile, out int loadedCount, out int skippedLines)
        {
            string path = PathTo(GenresFileName);
            loadedCount = 0;
            skippedLines = 0;
            genreCount = 0;
            nextGenreId = 1;

            if (!File.Exists(path))
            {
                foundFile = false;
                return;
            }

            foundFile = true;
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                if (genreCount >= GenreCapacity)
                {
                    skippedLines++;
                    continue;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3)
                {
                    skippedLines++;
                    continue;
                }

                if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
                {
                    skippedLines++;
                    continue;
                }

                string name = NormalizeWhitespace(parts[1]);
                if (!IsValidNameOrTitle(name, minLetters: 2))
                {
                    skippedLines++;
                    continue;
                }

                string activeRaw = NormalizeWhitespace(parts[2]).ToLowerInvariant();
                bool active;
                if (activeRaw == "1" || activeRaw == "true")
                {
                    active = true;
                }
                else if (activeRaw == "0" || activeRaw == "false")
                {
                    active = false;
                }
                else
                {
                    skippedLines++;
                    continue;
                }

                genreIds[genreCount] = id;
                genreNames[genreCount] = name;
                genreActive[genreCount] = active;
                genreCount++;
                loadedCount++;

                if (id > maxId)
                {
                    maxId = id;
                }
            }

            nextGenreId = maxId + 1;
        }

        static void LoadPerformancesFromFile(out bool foundFile, out int loadedCount, out int skippedLines)
        {
            string path = PathTo(PerformancesFileName);
            loadedCount = 0;
            skippedLines = 0;
            perfCount = 0;
            nextPerfId = 1;

            if (!File.Exists(path))
            {
                foundFile = false;
                return;
            }

            foundFile = true;
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            int maxId = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                if (perfCount >= Capacity)
                {
                    skippedLines++;
                    continue;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 8)
                {
                    skippedLines++;
                    continue;
                }

                if (!int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
                {
                    skippedLines++;
                    continue;
                }

                string title = NormalizeWhitespace(parts[1]);
                if (!IsMeaningfulText(title, minLength: 2, allowDigits: true))
                {
                    skippedLines++;
                    continue;
                }

                if (!int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int genreId) || genreId <= 0)
                {
                    skippedLines++;
                    continue;
                }

                string director = NormalizeWhitespace(parts[3]);
                if (!IsMeaningfulText(director, minLength: 2, allowDigits: false))
                {
                    skippedLines++;
                    continue;
                }

                if (!DateTime.TryParseExact(
                    NormalizeWhitespace(parts[4]),
                    "dd.MM.yyyy HH:mm",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime dt))
                {
                    skippedLines++;
                    continue;
                }

                if (!int.TryParse(parts[5], NumberStyles.Integer, CultureInfo.InvariantCulture, out int duration) || duration < 30 || duration > 360)
                {
                    skippedLines++;
                    continue;
                }

                if (!double.TryParse(parts[6], NumberStyles.Float, CultureInfo.InvariantCulture, out double price) || double.IsNaN(price) || double.IsInfinity(price) || price < 50 || price > 10000)
                {
                    skippedLines++;
                    continue;
                }

                if (!int.TryParse(parts[7], NumberStyles.Integer, CultureInfo.InvariantCulture, out int sold) || sold < 0 || sold > 2000)
                {
                    skippedLines++;
                    continue;
                }

                perfIds[perfCount] = id;
                perfTitles[perfCount] = title;
                perfGenreIds[perfCount] = genreId;
                perfDirectors[perfCount] = director;
                perfDates[perfCount] = dt;
                perfDurations[perfCount] = duration;
                perfTicketPrices[perfCount] = price;
                perfTicketsSold[perfCount] = sold;
                perfCount++;
                loadedCount++;

                if (id > maxId)
                {
                    maxId = id;
                }
            }

            nextPerfId = maxId + 1;
        }

        static void RebindCurrentUserAfterReload()
        {
            if (currentUserIndex >= 0 && currentUserIndex < userCount)
            {
                return;
            }

            currentUserIndex = -1;
        }

        static void LoadAllFromFiles(bool verbose = true)
        {
            LoadUsersFromFile(out bool foundUsers, out int uLoaded, out int uSkipped);
            if (!foundUsers)
            {
                SeedDefaultUsers();
                if (verbose)
                {
                    Console.WriteLine($"Файл «{UsersFileName}» не знайдено ({PathTo(UsersFileName)}) — завантажено стандартних користувачів.");
                }
            }
            else if (verbose)
            {
                Console.WriteLine($"Користувачі: завантажено {uLoaded}, пропущено битих рядків: {uSkipped}, наступний ID: {nextUserId} ({PathTo(UsersFileName)})");
            }

            LoadGenresFromFile(out bool foundGenres, out int gLoaded, out int gSkipped);
            if (!foundGenres)
            {
                SeedDefaultGenres();
                if (verbose)
                {
                    Console.WriteLine($"Файл «{GenresFileName}» не знайдено ({PathTo(GenresFileName)}) — завантажено стандартний довідник жанрів.");
                }
            }
            else if (verbose)
            {
                Console.WriteLine($"Жанри:       завантажено {gLoaded}, пропущено битих рядків: {gSkipped}, наступний ID: {nextGenreId} ({PathTo(GenresFileName)})");
            }

            LoadPerformancesFromFile(out bool foundPerfs, out int pLoaded, out int pSkipped);
            if (!foundPerfs)
            {
                if (verbose)
                {
                    Console.WriteLine($"Файл «{PerformancesFileName}» ще не створено ({PathTo(PerformancesFileName)}) — сховище вистав порожнє.");
                }
            }
            else if (verbose)
            {
                Console.WriteLine($"Вистави:     завантажено {pLoaded}, пропущено битих рядків: {pSkipped}, наступний ID: {nextPerfId} ({PathTo(PerformancesFileName)})");
            }

            RebindCurrentUserAfterReload();
        }

        static bool IsAdmin()
        {
            return currentUserIndex >= 0 &&
                   currentUserIndex < userCount &&
                   string.Equals(userRoles[currentUserIndex], "admin", StringComparison.OrdinalIgnoreCase);
        }

        static bool EnsureAdminAccess(string actionName)
        {
            if (IsAdmin())
            {
                return true;
            }

            Console.WriteLine($"Доступ заборонено: дія «{actionName}» доступна лише користувачу з роллю «admin».");
            return false;
        }

        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        static void SeedDefaultUsers()
        {
            if (userCount < UserCapacity)
            {
                userIds[userCount] = nextUserId++;
                userLogins[userCount] = "admin";
                userPasswordHashes[userCount] = PasswordHash("admin123");
                userRoles[userCount] = "admin";
                userActive[userCount] = true;
                userCount++;
            }

            if (userCount < UserCapacity)
            {
                userIds[userCount] = nextUserId++;
                userLogins[userCount] = "viewer";
                userPasswordHashes[userCount] = PasswordHash("viewer123");
                userRoles[userCount] = "user";
                userActive[userCount] = true;
                userCount++;
            }
        }

        static int FindUserIndexByLogin(string login)
        {
            string clean = NormalizeWhitespace(login);
            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(NormalizeWhitespace(userLogins[i]), clean, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }
            return -1;
        }

        static bool RegisterNewUser()
        {
            if (userCount >= UserCapacity)
            {
                Console.WriteLine("Досягнуто ліміт користувачів у масиві.");
                return false;
            }

            string login = ReadMeaningfulText("Придумайте логін (мінімум 3 символи): ", minLength: 3, allowDigits: true);
            if (FindUserIndexByLogin(login) >= 0)
            {
                Console.WriteLine($"Користувач із логіном «{login}» уже існує.");
                return false;
            }

            string password;
            while (true)
            {
                Console.Write("Придумайте пароль (мінімум 4 символи): ");
                password = Console.ReadLine() ?? string.Empty;
                if (password.Length >= 4)
                {
                    break;
                }
                Console.WriteLine("Помилка: пароль має містити щонайменше 4 символи.");
            }

            userIds[userCount] = nextUserId++;
            userLogins[userCount] = login;
            userPasswordHashes[userCount] = PasswordHash(password);
            userRoles[userCount] = "user";
            userActive[userCount] = true;

            currentUserIndex = userCount;
            userCount++;

            Console.WriteLine($"Реєстрацію завершено! Ви увійшли як «{userLogins[currentUserIndex]}» (роль: {userRoles[currentUserIndex]}).");
            return true;
        }

        static bool LoginExistingUser()
        {
            if (userCount == 0)
            {
                Console.WriteLine("У системі ще немає користувачів.");
                return false;
            }

            Console.Write("Введіть логін: ");
            string login = NormalizeWhitespace(Console.ReadLine());
            Console.Write("Введіть пароль: ");
            string password = Console.ReadLine() ?? string.Empty;

            int idx = FindUserIndexByLogin(login);
            if (idx < 0 || !userActive[idx])
            {
                Console.WriteLine("Помилка входу: невірний логін або акаунт вимкнено.");
                return false;
            }

            int inputHash = PasswordHash(password);
            if (userPasswordHashes[idx] != inputHash)
            {
                Console.WriteLine("Помилка входу: невірний пароль.");
                return false;
            }

            currentUserIndex = idx;
            Console.WriteLine($"Вхід успішний! Вітаємо, {userLogins[currentUserIndex]} (роль: {userRoles[currentUserIndex]}).");
            return true;
        }

        static bool AuthenticateUser()
        {
            currentUserIndex = -1;
            while (true)
            {
                Console.WriteLine("=== Вхід у застосунок «Театр» ===");
                Console.WriteLine("1 — Увійти");
                Console.WriteLine("2 — Зареєструватися");
                Console.WriteLine("0 — Вихід із програми");
                Console.Write("Оберіть дію: ");

                string choice = NormalizeWhitespace(Console.ReadLine());
                Console.WriteLine();

                if (choice == "1")
                {
                    if (LoginExistingUser())
                    {
                        return true;
                    }
                    Pause();
                }
                else if (choice == "2")
                {
                    if (RegisterNewUser())
                    {
                        return true;
                    }
                    Pause();
                }
                else if (choice == "0")
                {
                    return false;
                }
                else
                {
                    Console.WriteLine("Некоректний вибір. Спробуйте ще раз.");
                    Pause();
                }
            }
        }

        static void ShowEncodingResearch()
        {
            Console.WriteLine("=== Дослідження кодів символів та обсягу тексту (ASCII, Unicode, UTF-8) ===\n");

            string sampleLatin = "Hello";
            string sampleCyrillic = "Привіт";

            Console.WriteLine($"Приклад латиниці: «{sampleLatin}» -> Length = {sampleLatin.Length}, UTF-8 байтів = {Encoding.UTF8.GetByteCount(sampleLatin)}");
            Console.WriteLine($"Приклад кирилиці: «{sampleCyrillic}» -> Length = {sampleCyrillic.Length}, UTF-8 байтів = {Encoding.UTF8.GetByteCount(sampleCyrillic)}");
            Console.WriteLine();

            Console.Write("Введіть текст для аналізу кодових позицій та байтів UTF-8: ");
            string input = Console.ReadLine() ?? string.Empty;
            if (input.Length == 0)
            {
                Console.WriteLine("Введено порожній рядок.");
                return;
            }

            int charCount = input.Length;
            int utf8Bytes = Encoding.UTF8.GetByteCount(input);

            Console.WriteLine($"\nКількість символів (Length): {charCount}");
            Console.WriteLine($"Обсяг у UTF-8 (GetByteCount): {utf8Bytes} байтів\n");

            Console.WriteLine($"{FitCell("№", 4, alignRight: true)} | {FitCell("Символ", 8)} | {FitCell("Unicode", 9, alignRight: true)} | {FitCell("Байтів", 7, alignRight: true)} | {FitCell("Таблиця / Діапазон", 24)}");
            Console.WriteLine(new string('-', 72));

            for (int i = 0; i < input.Length; i++)
            {
                char ch = input[i];
                int code = (int)ch;
                int bytesForChar = Encoding.UTF8.GetByteCount(new char[] { ch });
                string standardLabel;

                if (code <= 127)
                {
                    standardLabel = "ASCII (0..127)";
                }
                else if (code <= 2047)
                {
                    standardLabel = "Кирилиця/Євр. (128..2047)";
                }
                else
                {
                    standardLabel = "Unicode 3+ байт";
                }

                string displayChar = char.IsControl(ch) ? "[кер.]" : ch.ToString();
                Console.WriteLine($"{FitCell((i + 1).ToString(), 4, alignRight: true)} | {FitCell(displayChar, 8)} | {FitCell(code.ToString(), 9, alignRight: true)} | {FitCell(bytesForChar.ToString(), 7, alignRight: true)} | {FitCell(standardLabel, 24)}");
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("=== Автозавантаження даних при старті застосунку «Театр» ===");
            LoadAllFromFiles(verbose: true);
            Pause();

            double[] ticketPrices = new double[Capacity];
            int count = 0;

            bool programRunning = true;

            while (programRunning)
            {
                if (!AuthenticateUser())
                {
                    programRunning = false;
                    break;
                }

                bool sessionRunning = true;
                while (sessionRunning)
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
                            if (EnsureAdminAccess("додавання вистави"))
                            {
                                AddPerformance();
                            }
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
                            if (EnsureAdminAccess("редагування вистави"))
                            {
                                EditPerformance();
                            }
                            Pause();
                            break;

                        case "6":
                            if (EnsureAdminAccess("видалення вистави"))
                            {
                                DeletePerformance();
                            }
                            Pause();
                            break;

                        case "7":
                            if (EnsureAdminAccess("збереження даних у файл"))
                            {
                                SaveAllToFiles(verbose: true);
                            }
                            Pause();
                            break;

                        case "8":
                            if (EnsureAdminAccess("завантаження даних із файлу"))
                            {
                                LoadAllFromFiles(verbose: true);
                                if (currentUserIndex < 0)
                                {
                                    Console.WriteLine("Увага: після перезавантаження даних виконайте повторний вхід в акаунт.");
                                    sessionRunning = false;
                                }
                            }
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
                            if (EnsureAdminAccess("додавання ціни квитка"))
                            {
                                double newPrice = ReadDouble("Введіть вартість квитка (від 10 до 10000 грн): ", 10, 10000);
                                int countBefore = count;
                                AddValue(ticketPrices, ref count, newPrice, Capacity);
                                if (count > countBefore)
                                {
                                    Console.WriteLine($"Успішно додано! Поточна кількість записів у Main: {count}");
                                }
                            }
                            Pause();
                            break;

                        case "13":
                            PrintPricesTable(ticketPrices, count);
                            Pause();
                            break;

                        case "14":
                            if (EnsureAdminAccess("видалення запису ціни"))
                            {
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
                            }
                            Pause();
                            break;

                        case "15":
                            ShowStatistics(ticketPrices, count);
                            Pause();
                            break;

                        case "16":
                            if (EnsureAdminAccess("масового введення цін"))
                            {
                                if (count >= Capacity)
                                {
                                    Console.WriteLine("Масив цін уже заповнений.");
                                }
                                else
                                {
                                    int itemsToAdd = ReadInt($"Скільки цін квитків ви хочете ввести (від 1 до {Capacity - count})? ", 1, Capacity - count);
                                    Console.WriteLine($"[До виклику методу] Лічильник count у Main = {count}");
                                    FillPricesFromInput(ticketPrices, ref count, itemsToAdd, Capacity);
                                    Console.WriteLine($"[Після виклику методу] Лічильник count у Main = {count}");
                                }
                            }
                            Pause();
                            break;

                        case "17":
                            RunExperiment();
                            Pause();
                            break;

                        case "18":
                            ShowGenresTable();
                            Pause();
                            break;

                        case "19":
                            if (EnsureAdminAccess("додавання жанру"))
                            {
                                AddGenre();
                            }
                            Pause();
                            break;

                        case "20":
                            if (EnsureAdminAccess("вимкнення жанру"))
                            {
                                ToggleGenreActive(false);
                            }
                            Pause();
                            break;

                        case "21":
                            if (EnsureAdminAccess("увімкнення жанру"))
                            {
                                ToggleGenreActive(true);
                            }
                            Pause();
                            break;

                        case "22":
                            ShowGenreMonthSummaryTable();
                            Pause();
                            break;

                        case "23":
                            ShowEncodingResearch();
                            Pause();
                            break;

                        case "24":
                            ShowPerformanceSummary();
                            Pause();
                            break;

                        case "25":
                            if (EnsureAdminAccess("заповнення тестовими даними"))
                            {
                                SeedPerformances();
                            }
                            Pause();
                            break;

                        case "26":
                            if (EnsureAdminAccess("експорту вистав у CSV"))
                            {
                                ExportCsv();
                            }
                            Pause();
                            break;

                        case "27":
                            if (EnsureAdminAccess("імпорту вистав із CSV"))
                            {
                                ImportCsv();
                            }
                            Pause();
                            break;

                        case "99":
                            Console.WriteLine("Вихід з акаунта...");
                            sessionRunning = false;
                            Console.Clear();
                            break;

                        case "0":
                            sessionRunning = false;
                            programRunning = false;
                            break;

                        default:
                            Console.WriteLine("Немає такого пункту меню. Спробуйте ще раз.");
                            Pause();
                            break;
                    }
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

        static bool TryParseFlexibleDouble(string raw, out double value)
        {
            string cleaned = NormalizeWhitespace(raw);
            if (cleaned.Length == 0)
            {
                value = 0;
                return false;
            }

            if (double.TryParse(cleaned, NumberStyles.Float, CultureInfo.CurrentCulture, out value) && !double.IsNaN(value) && !double.IsInfinity(value))
            {
                return true;
            }

            string swapped = cleaned.Replace(',', '.');
            if (double.TryParse(swapped, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && !double.IsNaN(value) && !double.IsInfinity(value))
            {
                return true;
            }

            value = 0;
            return false;
        }

        static void ShowMenu()
        {
            string activeLogin = currentUserIndex >= 0 ? userLogins[currentUserIndex] : "гість";
            string activeRole = currentUserIndex >= 0 ? userRoles[currentUserIndex] : "none";
            bool admin = IsAdmin();

            Console.WriteLine($"=== Театр | Користувач: {activeLogin} (роль: {activeRole}) ===");
            Console.WriteLine("--- Головна сутність: Вистави ---");
            Console.WriteLine("1  — показати всі вистави");
            if (admin)
            {
                Console.WriteLine("2  — додати виставу [admin]");
            }
            Console.WriteLine("3  — знайти вистави за частиною назви");
            Console.WriteLine("4  — знайти вистави за діапазоном ціни квитка");
            if (admin)
            {
                Console.WriteLine("5  — змінити виставу за номером [admin]");
                Console.WriteLine("6  — видалити виставу за номером [admin]");
            }
            Console.WriteLine("--- Робота з текстовими файлами ---");
            if (admin)
            {
                Console.WriteLine("7  — зберегти у файл [admin]");
                Console.WriteLine("8  — завантажити з файлу [admin]");
            }
            Console.WriteLine("--- Експорт та імпорт CSV ---");
            if (admin)
            {
                Console.WriteLine("26 — експортувати вистави у CSV [admin]");
                Console.WriteLine("27 — імпортувати вистави з CSV (зі звітом) [admin]");
            }
            Console.WriteLine("--- Аналітика та заповнення вистав ---");
            Console.WriteLine("24 — підсумки за виставами (один прохід)");
            if (admin)
            {
                Console.WriteLine("25 — заповнити тестовими даними (6 вистав) [admin]");
            }
            Console.WriteLine("--- Довідник «Жанр» та зведена таблиця ---");
            Console.WriteLine("18 — показати довідник жанрів");
            if (admin)
            {
                Console.WriteLine("19 — додати жанр до довідника [admin]");
                Console.WriteLine("20 — вимкнути жанр (деактивувати) [admin]");
                Console.WriteLine("21 — увімкнути жанр (активувати) [admin]");
            }
            Console.WriteLine("22 — зведена таблиця (жанри × місяці та підсумки)");
            Console.WriteLine("--- Додаткові модулі та розрахунки ---");
            Console.WriteLine("9  — довідка про програму та сутність");
            Console.WriteLine("10 — таблиця вартості квитків (табулювання)");
            Console.WriteLine("11 — таблиця продажів квитків за секторами та днями");
            if (admin)
            {
                Console.WriteLine("12 — додати вартість квитка (масив цін) [admin]");
            }
            Console.WriteLine("13 — показати таблицю введених цін");
            if (admin)
            {
                Console.WriteLine("14 — видалити запис ціни за номером [admin]");
            }
            Console.WriteLine("15 — показати статистику цін");
            if (admin)
            {
                Console.WriteLine("16 — заповнити декілька цін підряд [admin]");
            }
            Console.WriteLine("17 — дослід: значимий тип vs посилальний тип");
            Console.WriteLine("23 — дослідження кодів символів та UTF-8");
            Console.WriteLine("99 — змінити користувача (вихід з акаунта)");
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

            int lastIdx = perfCount - 1;
            perfIds[lastIdx] = 0;
            perfTitles[lastIdx] = string.Empty;
            perfGenreIds[lastIdx] = 0;
            perfDirectors[lastIdx] = string.Empty;
            perfDates[lastIdx] = DateTime.MinValue;
            perfDurations[lastIdx] = 0;
            perfTicketPrices[lastIdx] = 0;
            perfTicketsSold[lastIdx] = 0;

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

            if (perfCount <= 0)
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

            averagePrice = perfCount > 0 ? priceSum / perfCount : 0;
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
            if (perfCount >= Capacity)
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
            if (count <= 0)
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
                if (perfCount >= Capacity)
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
                string raw = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(raw))
                {
                    return currentValue;
                }
                if (!TryParseFlexibleDouble(raw, out double value))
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

            Console.WriteLine($"{FitCell("№", 5, alignRight: true)} | {FitCell("Ціна квитка (грн)", 18, alignRight: true)}");
            Console.WriteLine(new string('-', 26));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{FitCell((i + 1).ToString(), 5, alignRight: true)} | {FitCell(values[i].ToString("F2"), 18, alignRight: true)}");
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

            double avgPrice = AnalyzePriceLoop(values, count, out double maxPrice, out int maxIdx);
            CalculateStatistics(values, count, out double totalSum, out _);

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
            Console.WriteLine($"Ліміти сховищ (масиви фіксованої довжини): Вистави = {Capacity}, Жанри = {GenreCapacity}, Користувачі = {UserCapacity}.");
            Console.WriteLine("\nТретя сутність «Користувач» (паралельні масиви фіксованої довжини):");
            Console.WriteLine("- int код, string логін, int хеш_пароля, string роль (admin/user), bool активний");
            Console.WriteLine("- Пароль зберігається у вигляді числового відбитка (hash = hash * 31 + (int)c).");
            Console.WriteLine("- Латиниця в UTF-8 займає 1 байт на символ, кирилиця — 2 байти (Length != GetByteCount).");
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
            Console.WriteLine($"{FitCell("Коефіцієнт", 12, alignRight: true)} | {FitCell("Ціна квитка", 14, alignRight: true)} | {FitCell("Збір (5%)", 12, alignRight: true)}");
            Console.WriteLine(new string('-', 44));

            for (double coef = from; coef <= to + 1e-9; coef += step)
            {
                double finalPrice = CalculateTicketPrice(basePrice, coef);
                double serviceFee = finalPrice * 0.05;
                Console.WriteLine($"{FitCell(coef.ToString("F2"), 12, alignRight: true)} | {FitCell(finalPrice.ToString("F2"), 14, alignRight: true)} | {FitCell(serviceFee.ToString("F2"), 12, alignRight: true)}");
            }
        }

        static void ShowSalesTable()
        {
            int rows = ReadInt("Введіть кількість секторів залу (від 1 до 20): ", 1, 20);
            int cols = ReadInt("Введіть кількість днів показу (від 1 до 14): ", 1, 14);

            Console.WriteLine("\nКількість проданих квитків за секторами (рядки) та днями показу (стовпці):\n");

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            const int sectorColWidth = 15;
            const int dayColWidth = 9;
            const int totalColWidth = 10;

            Console.Write(FitCell("Сектор \\ День", sectorColWidth));
            for (int col = 1; col <= cols; col++)
            {
                Console.Write(FitCell($"День {col}", dayColWidth, alignRight: true));
            }
            Console.WriteLine(FitCell("Разом", totalColWidth, alignRight: true));
            Console.WriteLine(new string('-', sectorColWidth + cols * dayColWidth + totalColWidth));

            for (int row = 1; row <= rows; row++)
            {
                int rowTotal = 0;
                Console.Write(FitCell($"Сектор {row}", sectorColWidth));

                for (int col = 1; col <= cols; col++)
                {
                    int ticketsSold = (row * 5) + (col * 3);
                    rowTotal += ticketsSold;
                    colTotals[col - 1] += ticketsSold;

                    Console.Write(FitCell(ticketsSold.ToString(), dayColWidth, alignRight: true));
                }

                grandTotal += rowTotal;
                Console.WriteLine(FitCell(rowTotal.ToString(), totalColWidth, alignRight: true));
            }

            Console.WriteLine(new string('-', sectorColWidth + cols * dayColWidth + totalColWidth));
            Console.Write(FitCell("Всього за день", sectorColWidth));
            for (int col = 0; col < cols; col++)
            {
                Console.Write(FitCell(colTotals[col].ToString(), dayColWidth, alignRight: true));
            }
            Console.WriteLine(FitCell(grandTotal.ToString(), totalColWidth, alignRight: true));
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = Console.ReadLine();
                if (!TryParseFlexibleDouble(raw, out double value))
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