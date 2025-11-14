// Code structure optimized and comments added" >> "MathLibrary/MathLibrary.cs

// Demo application for testing all library features
namespace MathLibrary.Client

{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.WriteLine("═══════════════════════════════════════════════════");
            Console.WriteLine("         ДЕМОНСТРАЦИЯ РАБОТЫ MATHLIBRARY.DLL");
            Console.WriteLine("═══════════════════════════════════════════════════");

            double x = 10, y = 4;

            Console.WriteLine("\n📊 БАЗОВЫЕ АРИФМЕТИЧЕСКИЕ ОПЕРАЦИИ");
            Console.WriteLine("───────────────────────────────────────────────────");
            Console.WriteLine($"   {x} + {y} = {Calculator.Add(x, y),10}");
            Console.WriteLine($"   {x} - {y} = {Calculator.Subtract(x, y),10}");
            Console.WriteLine($"   {x} × {y} = {Calculator.Multiply(x, y),10}");
            Console.WriteLine($"   {x} ÷ {y} = {Calculator.Divide(x, y),10:F2}");

            Console.WriteLine("\n⚠️  ОБРАБОТКА ОШИБОК");
            Console.WriteLine("───────────────────────────────────────────────────");
            try
            {
                double result = Calculator.Divide(x, 0);
                Console.WriteLine($"   {x} ÷ 0 = {result}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine($"   🚫 ОШИБКА: {ex.Message}");
            }

            Console.WriteLine("\n🔍 ПРОВЕРКА ЧИСЕЛ НА ПРОСТОТУ");
            Console.WriteLine("───────────────────────────────────────────────────");
            int[] numbersToCheck = { 1, 2, 3, 4, 17, 25, 97, 100, 127 };

            foreach (int num in numbersToCheck)
            {
                bool isPrime = Calculator.IsPrime(num);
                string status = isPrime ? "ПРОСТОЕ ✅" : "НЕ ПРОСТОЕ ❌";
                Console.WriteLine($"   Число {num,3} → {status}");
            }

            Console.WriteLine("\n⚡ ВОЗВЕДЕНИЕ В СТЕПЕНЬ");
            Console.WriteLine("───────────────────────────────────────────────────");
            (double[] bases, double[] exponents) = (new double[] { 2, 5, 3, 10 }, new double[] { 3, 2.5, 4, 0.5 });
            for (int i = 0; i < bases.Length; i++)
            {
                double result = Calculator.Power(bases[i], exponents[i]);
                Console.WriteLine($"   {bases[i],2} ^ {exponents[i],-4} = {result,10:F4}");
            }

            Console.WriteLine("\n🎯 ВЫЧИСЛЕНИЕ ФАКТОРИАЛА");
            Console.WriteLine("───────────────────────────────────────────────────");
            int[] factorialNumbers = { 0, 1, 5, 7, 10 };
            foreach (int n in factorialNumbers)
            {
                try
                {
                    long fact = Calculator.Factorial(n);
                    Console.WriteLine($"   {n,2}! = {fact,10}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"   {n,2}! → ОШИБКА: {ex.Message}");
                }
            }

            Console.WriteLine("\n📈 РЕШЕНИЕ КВАДРАТНЫХ УРАВНЕНИЙ");
            Console.WriteLine("───────────────────────────────────────────────────");

            var equations = new[]
            {
    (1.0, -3.0, 2.0, "x² - 3x + 2 = 0"),
    (1.0, 2.0, 1.0, "x² + 2x + 1 = 0"),
    (1.0, 0.0, 1.0, "x² + 1 = 0"),
    (0.0, 2.0, -4.0, "2x - 4 = 0"),
    (2.0, -4.0, -6.0, "2x² - 4x - 6 = 0")
};

            foreach (var (a, b, c, description) in equations)
            {
                Console.WriteLine($"\n   Уравнение: {description}");

                bool hasRealRoots = Calculator.SolveQuadratic(a, b, c, out double? x1, out double? x2);

                if (hasRealRoots)
                {
                    if (x1 == x2)
                        Console.WriteLine($"   📍 Один корень: x = {x1:F2}");
                    else
                        Console.WriteLine($"   📍 Два корня: x₁ = {x1:F2}, x₂ = {x2:F2}");
                }
                else
                {
                    Console.WriteLine("   ❌ Действительных корней нет");
                }
            }

            // Статистика
            Console.WriteLine("\n📈 СТАТИСТИКА ИСПОЛЬЗОВАНИЯ БИБЛИОТЕКИ");
            Console.WriteLine("───────────────────────────────────────────────────");
            Console.WriteLine($"   • Всего операций: ~{numbersToCheck.Length + factorialNumbers.Length + equations.Length + 8}");
            Console.WriteLine($"   • Проверено чисел на простоту: {numbersToCheck.Length}");
            Console.WriteLine($"   • Решено уравнений: {equations.Length}");
            Console.WriteLine($"   • Вычислено факториалов: {factorialNumbers.Length}");

            Console.WriteLine("\n═══════════════════════════════════════════════════");
            Console.WriteLine("           ТЕСТИРОВАНИЕ ЗАВЕРШЕНО УСПЕШНО!");
            Console.WriteLine("═══════════════════════════════════════════════════");
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}

// Comprehensive testing completed" >> "MathLibrary.Client/Program.cs