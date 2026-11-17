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
                        Console.WriteLine("Поки не зроблено.");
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

        static void ShowTicketCostTable()
        {
            double basePrice = 250.0; 
            double from = 1.0;       
            double to = 3.0;          
            double step = 0.25;     

            Console.WriteLine($"Табулювання вартості квитка (базова ціна: {basePrice:F2} грн)");
            Console.WriteLine($"{"Коефіцієнт",12} | {"Ціна квитка",14} | {"Збір (5%)",12}");
            Console.WriteLine(new string('-', 44));

            for (double coef = from; coef <= to + 1e-9; coef += step)
            {
                double finalPrice = basePrice * coef;
                double serviceFee = finalPrice * 0.05;
                Console.WriteLine($"{coef,12:F2} | {finalPrice,14:F2} | {serviceFee,12:F2}");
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