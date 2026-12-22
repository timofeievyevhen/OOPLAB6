using System;

namespace lab6blok2
{
    internal class Program
    {
        static string Input(string input)
        {
            Console.Write(input);
            string? line = Console.ReadLine();
            if (line == null)
            {
                Environment.Exit(0);
            }
            return line.Trim();
        }

        static int ReadInt(string prompt) => int.Parse(Input(prompt));
        static double ReadDouble(string prompt) => double.Parse(Input(prompt));

        static string[] InputSides(string prompt, int count)
        {
            string[] parts = Input(prompt).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != count)
            {
                throw new FormatException("Невірна кількість введених даних");
            }
            return parts;
        }
        static bool IsInputError(Exception e)
        {
            return e is GeometryException || e is MatrixIndexException || e is FormatException || e is OverflowException;
        }

        static void ShowError(Exception e)
        {
            string message = e.Message;

            if (e is FormatException)
            {
                message = "Неправильний формат";
            }
            else if (e is OverflowException)
            {
                message = "Завелике число";
            }

            Console.WriteLine(message + ". Повторіть введення");
        }
        static void AutoFix(Exception e)
        {
            Console.WriteLine($"{e.Message}. Значення виправлено автоматично");
        }

        static TTriangle CreateTriangle(double a, double b, double c)
        {
            try
            {
                return new TTriangle(a, b, c);
            }
            catch (InvalidSizeException e) when (e.Value < 0)
            {
                AutoFix(e);
                return CreateTriangle(Math.Abs(a), Math.Abs(b), Math.Abs(c));
            }
        }

        static TETriangle CreateETriangle(double side)
        {
            try
            {
                return new TETriangle(side);
            }
            catch (InvalidSizeException e) when (e.Value < 0)
            {
                AutoFix(e);
                return new TETriangle(-side);
            }
        }

        static TEPiramid CreatePiramid(double side, double height)
        {
            try
            {
                return new TEPiramid(side, height);
            }
            catch (InvalidSizeException e) when (e.Value < 0)
            {
                AutoFix(e);
                return CreatePiramid(Math.Abs(side), Math.Abs(height));
            }
        }

        static Matrix CreateMatrix(int rows, int columns)
        {
            try
            {
                return new Matrix(rows, columns);
            }
            catch (MatrixSizeException e)
            {
                AutoFix(e);
                return new Matrix(Math.Max(1, Math.Abs(e.Rows)), Math.Max(1, Math.Abs(e.Columns)));
            }
        }

        static void SetSide(TTriangle triangle, string name, double value)
        {
            try
            {
                switch (name)
                {
                    case "A": 
                        triangle.setA(value); 
                        break;
                    case "B": 
                        triangle.setB(value); 
                        break;
                    case "C": 
                        triangle.setC(value); 
                        break;
                    default: 
                        throw new FormatException("Немає такої сторони");
                }
            }
            catch (InvalidSizeException e) when (e.Value < 0)
            {
                AutoFix(e);
                SetSide(triangle, name, -value);
            }
        }

        static TETriangle InputTETriangle()
        {
            while (true)
            {
                try
                {
                    double side = ReadDouble("Введіть сторону: ");
                    return CreateETriangle(side);
                }
                catch (Exception e) when (IsInputError(e))
                {
                    ShowError(e);
                }
            }
        }
        static TEPiramid InputTEPiramid()
        {
            while (true)
            {
                try
                {
                    double side = ReadDouble("Введіть сторону основи: ");
                    double height = ReadDouble("Введіть висоту: ");
                    return CreatePiramid(side, height);
                }
                catch (Exception e) when (IsInputError(e))
                {
                    ShowError(e);
                }
            }
        }

        static void Main(string[] args)
        {
            bool flag1 = true;
            while (flag1)
            {
                Console.WriteLine("1 - TTriangle");
                Console.WriteLine("2 - Matrix");
                Console.WriteLine("3 - TETriangle");
                Console.WriteLine("4 - TEPiramid");
                Console.WriteLine("0 - Вихід");
                switch (Input("Виберіть номер завдання: "))
                {
                    case "1":
                        TTriangle triangle;

                        while (true)
                        {
                            try
                            {
                                string[] d = InputSides("Введіть сторони A, B, C через пробіл: ", 3);
                                triangle = CreateTriangle(double.Parse(d[0]), double.Parse(d[1]), double.Parse(d[2]));
                                break;
                            }
                            catch (Exception e) when (IsInputError(e))
                            {
                                ShowError(e);
                            }
                        }

                        bool flag2 = true;
                        while (flag2)
                        {
                            Console.WriteLine("\n1 - Сторони");
                            Console.WriteLine("2 - Змінити сторону");
                            Console.WriteLine("3 - Периметр");
                            Console.WriteLine("4 - Площа");
                            Console.WriteLine("0 - Назад");

                            switch (Input("Виберіть номер: "))
                            {
                                case "1":
                                    Console.WriteLine($"A = {triangle.getA()}, B = {triangle.getB()}, C = {triangle.getC()}");
                                    break;
                                case "2":
                                    while (true)
                                    {
                                        try
                                        {
                                            string name = Input("Оберіть сторону A, B або C: ").ToUpper();
                                            double value = ReadDouble("Змінити на: ");
                                            SetSide(triangle, name, value);
                                            break;
                                        }
                                        catch (Exception e) when (IsInputError(e))
                                        {
                                            ShowError(e);
                                        }
                                    }
                                    break;
                                case "3":
                                    Console.WriteLine($"Периметр: {triangle.getPerimeter()}");
                                    break;
                                case "4":
                                    Console.WriteLine($"Площа: {triangle.getArea()}");
                                    break;
                                case "0":
                                    flag2 = false;
                                    break;
                                default:
                                    Console.WriteLine("Некоректний вибір");
                                    break;
                            }
                        }
                        break;
                    case "2":
                        Matrix matrix;

                        while (true)
                        {
                            try
                            {
                                string[] d = InputSides("Введіть кількість рядків і стовпців через пробіл: ", 2);
                                matrix = CreateMatrix(int.Parse(d[0]), int.Parse(d[1]));
                                break;
                            }
                            catch (Exception e) when (IsInputError(e))
                            {
                                ShowError(e);
                            }
                        }
                        matrix.input();

                        bool flag3  = true;
                        while (flag3)
                        {
                            Console.WriteLine("\n1 - Вивести матрицю");
                            Console.WriteLine("2 - Задати елемент");
                            Console.WriteLine("3 - Мінімум");
                            Console.WriteLine("4 - Максимум");
                            Console.WriteLine("0 - Назад");
                            switch (Input("Виберіть номер: "))
                            {
                                case "1": 
                                    matrix.print(); 
                                    break;
                                case "2":
                                    while (true)
                                    {
                                        try
                                        {
                                            string[] i = InputSides("Введіть індекси елемента (з 0): ", 2);
                                            matrix[int.Parse(i[0]), int.Parse(i[1])] = ReadInt("Нове значення: ");
                                            break;
                                        }
                                        catch (Exception e) when (IsInputError(e))
                                        {
                                            ShowError(e);
                                        }
                                    }
                                    break;
                                case "3": 
                                    Console.WriteLine($"Мінімальний елемент: {matrix.getMin()}"); 
                                    break;
                                case "4": 
                                    Console.WriteLine($"Максимальний елемент: {matrix.getMax()}"); 
                                    break;
                                case "0":
                                    flag3 = false;
                                    break;
                                default: 
                                    Console.WriteLine("Некоректний вибір"); 
                                    break;
                            }
                        }
                        break;
                    case "3":
                        TETriangle t = InputTETriangle();

                        bool flag4 = true;
                        while (flag4)
                        {
                            Console.WriteLine("\n1 - Вивести");
                            Console.WriteLine("2 - Змінити сторону");
                            Console.WriteLine("3 - Площа");
                            Console.WriteLine("4 - Периметр");
                            Console.WriteLine("5 - Порівняти");
                            Console.WriteLine("6 - Множення");
                            Console.WriteLine("0 - Назад");
                            switch (Input("Виберіть номер: "))
                            {
                                case "1": 
                                    t.print(); 
                                    break;
                                case "2":
                                    while (true)
                                    {
                                        try
                                        {
                                            t.input();
                                            break;
                                        }
                                        catch (Exception e) when (IsInputError(e))
                                        {
                                            ShowError(e);
                                        }
                                    }
                                    break;
                                case "3": 
                                    Console.WriteLine($"Площа: {t.getArea()}"); 
                                    break;
                                case "4": 
                                    Console.WriteLine($"Периметр: {t.getPerimeter()}"); 
                                    break;
                                case "5":
                                    TETriangle other = InputTETriangle();
                                    Console.WriteLine(t.comparison(other) ? "Трикутники рівні" : "Трикутники не рівні");
                                    break;
                                case "6":
                                    while (true)
                                    {
                                        try
                                        {
                                            double k = ReadDouble("Введіть множник: ");
                                            try
                                            {
                                                (t * k).print();
                                            }
                                            catch (InvalidSizeException e) when (e.Value < 0)
                                            {
                                                AutoFix(e);
                                                (t * -k).print();
                                            }
                                            break; 
                                        }
                                        catch (Exception e) when (IsInputError(e))
                                        {
                                            ShowError(e);
                                        }
                                    }
                                    break;
                                case "0":
                                    flag4 = false;
                                    break;
                                default: 
                                    Console.WriteLine("Некоректний вибір"); 
                                    break;
                            }
                        }
                        break;
                    case "4":
                        TEPiramid p = InputTEPiramid();

                        bool flag5 = true;
                        while (flag5)
                        {
                            Console.WriteLine("\n1 - Вивести");
                            Console.WriteLine("2 - Змінити");
                            Console.WriteLine("3 - Площа");
                            Console.WriteLine("4 - Периметр");
                            Console.WriteLine("5 - Об’єм");
                            Console.WriteLine("6 - Порівняти");
                            Console.WriteLine("7 - Множення");
                            Console.WriteLine("0 - Назад");
                            switch (Input("Виберіть номер: "))
                            {
                                case "1": 
                                    p.print(); 
                                    break;
                                case "2":
                                    while (true)
                                    {
                                        try
                                        {
                                            p.input();
                                            break;
                                        }
                                        catch (Exception e) when (IsInputError(e))
                                        {
                                            ShowError(e);
                                        }
                                    }
                                    break;
                                case "3": 
                                    Console.WriteLine($"Площа: {p.getArea()}"); 
                                    break;
                                case "4": 
                                    Console.WriteLine($"Периметр: {p.getPerimeter()}"); 
                                    break;
                                case "5": 
                                    Console.WriteLine($"Об’єм: {p.getVolume()}"); 
                                    break;
                                case "6":
                                    Console.WriteLine(p.comparison(InputTEPiramid()) ? "Піраміди рівні" : "Піраміди не рівні");
                                    break;
                                case "7":
                                    while (true)
                                    {
                                        try
                                        {
                                            double k = ReadDouble("Введіть множник: ");
                                            try
                                            {
                                                (p * k).print();
                                            }
                                            catch (InvalidSizeException e) when (e.Value < 0)
                                            {
                                                AutoFix(e);
                                                (p * -k).print();
                                            }
                                            break;
                                        }
                                        catch (Exception e) when (IsInputError(e))
                                        {
                                            ShowError(e);
                                        }
                                    }
                                    break;
                                case "0":
                                    flag5 = false;
                                    break;
                                default: 
                                    Console.WriteLine("Некоректний вибір"); 
                                    break;
                            }
                        }
                        break;
                    case "0":
                        Console.WriteLine("Завершення роботи програми");
                        flag1 = false;
                        break;
                    default: 
                        Console.WriteLine("Некоректний вибір. Спробуйте ще раз"); 
                        break;
                }
            }
        }
    }
}
