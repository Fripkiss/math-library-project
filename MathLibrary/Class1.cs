using System;

// Enhanced error handling and input validation added
namespace MathLibrary
{
    public class Calculator
    {
        public static double Add(double a, double b)
        {
            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        public static double Multiply(double a, double b)
        {
            return a * b;
        }

        public static double Divide(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException("Делитель не может быть равен нулю.");
            }
            return a / b;
        }

        public static bool IsPrime(int number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            var boundary = (int)Math.Floor(Math.Sqrt(number));

            for (int i = 3; i <= boundary; i += 2)
            {
                if (number % i == 0)
                    return false;
            }

            return true;
        }

        public static double Power(double number, double power)
        {
            return Math.Pow(number, power);
        }

        public static long Factorial(int n)
        {
            if (n < 0)
                throw new ArgumentException("Факториал определен только для неотрицательных чисел.");
            if (n == 0 || n == 1)
                return 1;

            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        public static bool SolveQuadratic(double a, double b, double c, out double? x1, out double? x2)
        {
            x1 = null;
            x2 = null;

            if (a == 0)
            {
                if (b != 0)
                {
                    x1 = -c / b;
                    return true;
                }
                return false;
            }

            double discriminant = b * b - 4 * a * c;

            if (discriminant < 0)
            {
                return false;
            }
            else if (discriminant == 0)
            {
                x1 = -b / (2 * a);
                x2 = x1;
                return true;
            }
            else
            {
                x1 = (-b + Math.Sqrt(discriminant)) / (2 * a);
                x2 = (-b - Math.Sqrt(discriminant)) / (2 * a);
                return true;
            }
        }

        /// <summary>
        /// Вычисляет площадь круга по радиусу
        /// </summary>
        public static double CircleArea(double radius)
        {
            if (radius <= 0)
                throw new ArgumentException("Радиус должен быть положительным числом");

            return Math.PI * radius * radius;
        }

        /// <summary>
        /// Конвертирует температуру из Цельсия в Фаренгейт
        /// </summary>
        public static double CelsiusToFahrenheit(double celsius)
        {
            return celsius * 9 / 5 + 32;
        }

        /// <summary>
        /// Конвертирует температуру из Фаренгейта в Цельсий
        /// </summary>
        public static double FahrenheitToCelsius(double fahrenheit)
        {
            return (fahrenheit - 32) * 5 / 9;
        }

        /// <summary>
        /// Вычисляет гипотенузу прямоугольного треугольника по катетам
        /// </summary>
        public static double Hypotenuse(double a, double b)
        {
            if (a <= 0 || b <= 0)
                throw new ArgumentException("Катеты должны быть положительными числами");

            return Math.Sqrt(a * a + b * b);
        }
    }
}

// Code refactoring and structure improvements completed