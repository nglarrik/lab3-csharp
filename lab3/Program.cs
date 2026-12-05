using System;
using System.Diagnostics;

namespace ConsoleApplication44
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            bool exit = false;

            while (!exit)
            {
                ShowMenu();
                int menu = ReadInt("Выберите пункт:");
                exit = HandleMenu(menu);
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine("1. Отгадай ответ");
            Console.WriteLine("2. Об авторе");
            Console.WriteLine("3. Сортировка массива");
            Console.WriteLine("4. Выход");
        }

        static bool HandleMenu(int menu)
        {
            bool exit = false;
            switch (menu)
            {
                case 1:
                    Game();
                    break;
                case 2:
                    Author();
                    break;
                case 3:
                    Sorting();
                    break;
                case 4:
                    exit = Exit();
                    break;
                default:
                    Console.WriteLine("Ошибка, выберите пункт от 1 до 4");
                    break;
            }
            return exit;
        }

        static double ReadDouble(string text)
        {
            double x;
            Console.WriteLine(text);
            while (!double.TryParse(Console.ReadLine(), out x) || !double.IsFinite(x))
                Console.WriteLine("Ошибка, введите число");
            return x;
        }

        static int ReadInt(string text)
        {
            int x;
            Console.WriteLine(text);
            while (!int.TryParse(Console.ReadLine(), out x))
                Console.WriteLine("Ошибка, введите целое число");
            return x;
        }

        static double ReadA()
        {
            double a = ReadDouble("Введите a:");
            while (Math.Pow(Math.Sin(Math.PI / 2 + a), 2) < 1e-12)
            {
                Console.WriteLine("Ошибка, sin(π/2 + a) не должен быть равен 0");
                a = ReadDouble("Введите a:");
            }
            return a;
        }

        static double ReadB()
        {
            double b = ReadDouble("Введите b:");
            while (Math.Abs(b) < 1)
            {
                Console.WriteLine("Ошибка, нужно, чтобы |b| >= 1");
                b = ReadDouble("Введите b:");
            }
            return b;
        }

        static int ReadLength()
        {
            int n = ReadInt("Введите размер массива:");
            while (n <= 0)
            {
                Console.WriteLine("Ошибка, размер должен быть больше 0");
                n = ReadInt("Введите размер массива:");
            }
            return n;
        }

        static double F(double a, double b)
        {
            return (Math.Pow(Math.Cos(Math.PI), 7) + Math.Sqrt(Math.Log(Math.Pow(b, 4)))) / Math.Pow(Math.Sin(Math.PI / 2 + a), 2);
        }

        static void Game()
        {
            double a = ReadA();
            double b = ReadB();
            Guess(Math.Round(F(a, b), 2));
        }

        static void Guess(double correct)
        {
            int tries = 3;
            bool win = false;
            while (tries > 0 && !win)
            {
                double ans = ReadDouble("Введите ответ:");
                tries--;
                if (Math.Round(ans, 2) == correct)
                    win = true;
                else
                    Console.WriteLine("Неверно, осталось попыток: " + tries);
            }
            if (win)
                Console.WriteLine("Вы выиграли");
            else
                Console.WriteLine("Вы проиграли, правильный ответ: " + correct);
        }

        static void Author()
        {
            Console.WriteLine("Ларионов Владислав Эдуардович, группа 6101-090301D");
        }

        static bool Exit()
        {
            Console.WriteLine("Выйти? д/н");
            string? s = Console.ReadLine();
            while (s != "д" && s != "н")
            {
                Console.WriteLine("Ошибка, введите д или н");
                s = Console.ReadLine();
            }
            return s == "д";
        }

        static int[] CreateArray(int n)
        {
            Random rnd = new Random();
            int[] a = new int[n];
            for (int i = 0; i < n; i++)
                a[i] = rnd.Next(-100, 100);
            return a;
        }

        static int[] CopyArray(int[] a)
        {
            return (int[])a.Clone();
        }

        static void PrintArray(int[] a)
        {
            if (a.Length > 10)
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            else
            {
                foreach (int x in a)
                    Console.Write(x + " ");
                Console.WriteLine();
            }
        }

        static int[] BubbleSort(int[] a)
        {
            for (int i = 0; i < a.Length - 1; i++)
                for (int j = 0; j < a.Length - 1 - i; j++)
                    if (a[j] > a[j + 1])
                    {
                        int t = a[j];
                        a[j] = a[j + 1];
                        a[j + 1] = t;
                    }
            return a;
        }

        static void Sorting()
        {
            int[] original = CreateArray(ReadLength());
            int[] copy = CopyArray(original);

            Stopwatch sw = Stopwatch.StartNew();
            int[] sorted = BubbleSort(copy);
            sw.Stop();

            Console.WriteLine("Массив до сортировки:");
            PrintArray(original);
            Console.WriteLine("Массив после сортировки пузырьком:");
            PrintArray(sorted);
            Console.WriteLine("Время сортировки пузырьком: {0:F4} мс", sw.Elapsed.TotalMilliseconds);
        }
    }
}
