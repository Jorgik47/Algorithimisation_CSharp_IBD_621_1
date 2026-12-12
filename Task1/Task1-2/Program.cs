namespace Task1_2;

// Задание 1-2
// Вычислить объем цилиндра с заданным радиусом основания и высотой(23)


class Program
{
    /// <summary>
    /// Основная функция
    /// </summary>
    static void Main(string[] args)
    {
        /// <summary>
        /// Константы ошибок
        /// </summary>
        const int errorDouble = 1;
        const int errorLessOrEqualZero = 2;

        /// <summary>
        /// Входные данные
        /// </summary>
        double radius = GetNumber("Введите радиус основания цилиндра: ", errorDouble, errorLessOrEqualZero);
        double height = GetNumber("Введите высоту цилиндра: ", errorDouble, errorLessOrEqualZero);

        /// <summary>
        /// Вычисление объема цилиндра
        /// </summary>
        double volume = GetVolume(radius, height);
    }

    /// <summary>
    /// Функция получения числа из консоли
    /// </summary>
    private static double GetNumber(string message, int error, int lessOrEqualZero)
    {
        Console.Write(message);

        string? input = Console.ReadLine();

        if (!double.TryParse(input, out double result))
        {
            Console.WriteLine("Недопустимое значение");
            Console.ReadLine();
            Environment.Exit(error);
        }

        if (result <= 0)
        {
            Console.WriteLine("Значение должно быть больше нуля");
            Console.ReadLine();
            Environment.Exit(lessOrEqualZero);
        }

        return result;
    }

    /// <summary>
    /// Функция расчета объема
    /// </summary>
    private static double GetVolume(double radius, double height)
    {
        double volume = Math.PI * Math.Pow(radius, 2) * height;

        Console.WriteLine($"Объем цилиндра равен {volume}");

        return volume;
    }
}
