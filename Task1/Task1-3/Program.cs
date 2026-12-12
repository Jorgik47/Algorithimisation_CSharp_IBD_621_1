namespace Task1_3;

class Program
{


    static void Main(string[] args)
    {
        /// <summary>
        /// Константы ошибок
        /// </summary>
        const int errorDouble = 1;
        const int errorLessOnEquelZero = 2;
        const double g = 9.8;

        double height = GetHeight("Введите высоту падения: ", errorDouble, errorLessOnEquelZero);
        double time = GetResultTime(height, g);
    }

    /// <summary>
        /// Функция получения высоты с консоли
    /// </summary>
    private static double GetHeight(string message, int error, int lessOrEqualZero)
    {
        Console.Write(message);
        string? input = Console.ReadLine();

        if (!double.TryParse(input, out double result))
        {
            Console.WriteLine("Недопустимое значение высоты");
            Console.ReadLine();
            Environment.Exit(error);
        }

        if (result <= 0)
        {
            Console.WriteLine("Высота должна быть больше нуля");
            Console.ReadLine();
            Environment.Exit(lessOrEqualZero);
        }

        return result;
    }

    /// <summary>
        /// Функция получения времени
    /// </summary>

    private static double GetResultTime(double height, double g)
    {
        double time = Math.Sqrt(2 * height / g);
        Console.WriteLine($"Время падения равно {time} секунд");
        return time;
    }
}
