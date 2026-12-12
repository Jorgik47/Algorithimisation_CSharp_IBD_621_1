namespace Task2_1;


/// <summary>
/// Определяет действие
/// </summary>
enum ActionType
{
    /// <summary>
    /// По умолчанию
    /// </summary>
    None = 0,

    /// <summary>
    /// Периметр
    /// </summary>
    Perimetr,
    /// <summary>
    /// Радиус
    /// </summary>
    Radius
}

/// <summary>
/// Главная программа
/// </summary>
internal class Program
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
        const int errorInt = 2;
        const int errorEnum = 3;
        const int errorLessOrEqualZero = 4;
        const int errorNotFigura = 5;


        /// <summary>
        /// Входные данные
        /// </summary>
        double side = GetSide("Введите сторону многоугольника: ", errorInt, errorLessOrEqualZero);
        int quantity = GetQuantity("Введите количество сторон: ", errorDouble, errorNotFigura);

            ActionType action = GetAtion("Что вы хотите посчитать? Perimetr или  Radius", errorEnum);
            
            switch (action)
            {
                case ActionType.Perimetr:
                    {
                        double perimetr = GetPerimetr(side, quantity);
                        break;
                    }
                case ActionType.Radius:
                    {
                        double radius = GetRadius(side, quantity);
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Недопустимое значение");
                        break;
                    }
            }
            
        }


        /// <summary>
        /// Функция расчета радиуса вписанной окружности
        /// </summary>
        private static double GetRadius(double side, int quantity)
        {
            double radius = side / (2*Math.Tan(ConvertToRadian(180.0 / quantity)));
            Console.WriteLine($"Радиус вписанной окружности равен {radius}");
            return radius;
        }

        /// <summary>
        /// Функция преобразования градусов в радианы
        /// </summary>
        private static double ConvertToRadian(double degree)
        {
            return degree * Math.PI / 180 ;
        }

        /// <summary>
        /// Функция расчета периметра
        /// </summary>

        private static double GetPerimetr(double side, int quantity)
        {
            double perimetr = side * quantity;
            Console.WriteLine($"Периметр многоугольника равен {perimetr}");
            return perimetr;
           
        }

        /// <summary>
        /// Функция отладки ошибок в случае непрвильного ввода
        /// </summary>

        private static ActionType GetAtion(string message, int error)
        {
            Console.Write(message);
            string? input = Console.ReadLine();
             if (!Enum.TryParse(input, ignoreCase:true, out ActionType result))
            {
                Console.WriteLine("Недопустимое значения действия");
                Console.ReadLine();
                Environment.Exit(error);
            }
            return result;
        }

        /// <summary>
        /// Функция для получения количества сторон 
        /// </summary>

        private static int GetQuantity(string message, int error, int errorFigura)
        {
            Console.Write(message);
            string? input = Console.ReadLine();
             if (!int.TryParse(input, out int result))
            {
                Console.WriteLine("Недопустимое значение количества сторон");
                Console.ReadLine();
                Environment.Exit(error);
            }

            if (result <= 2)
            {
                Console.WriteLine("Количество сторон должно быть больше двух");
                Console.ReadLine();
                Environment.Exit(error);
            }
           
            return result;
        }


        /// <summary>
        /// Функция получения числа из консоли
        /// </summary>

        private static double GetSide(string message, int error, int lessOrEqualZero)
        {
            Console.Write(message);
            string? input = Console.ReadLine();
            if (!double.TryParse(input, out double result))
            {
                Console.WriteLine("Недопустимое значение стороны");
                Console.ReadLine();
                Environment.Exit(error);
            }
            
            if (result <= 0)
            {
                Console.WriteLine("Сторона должна быть больше нуля");
                Console.ReadLine();
                Environment.Exit(error);
            }

            return result;
        }
}
