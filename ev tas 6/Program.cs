
using System;

namespace CalculatorProject
{
    public interface ICalculation
    {
        double Calculate(double num1, double num2, string operation);
    }

    public class Calculation : ICalculation
    {
        public double Calculate(double num1, double num2, string operation)
        {
            switch (operation)
            {
                case "+": return num1 + num2;
                case "-": return num1 - num2;
                case "*": return num1 * num2;
                case "/":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Xəta: Sıfıra bölmək olmaz!");
                        return 0;
                    }
                    return num1 / num2;
                default:
                    Console.WriteLine("Xəta: Yanlış operator!");
                    return 0;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ICalculation calc = new Calculation();

            Console.WriteLine("--- Kalkulyator ---");

            try
            {
                Console.Write("Birinci ədəd: ");
                double n1 = Convert.ToDouble(Console.ReadLine());

                Console.Write("Əməliyyat (+, -, *, /): ");
                string op = Console.ReadLine() ?? "";

                Console.Write("İkinci ədəd: ");
                double n2 = Convert.ToDouble(Console.ReadLine());

                double result = calc.Calculate(n1, n2, op);
                Console.WriteLine($"\nNəticə: {result}");
            }
            catch (Exception)
            {
                Console.WriteLine("Xəta: Düzgün rəqəm daxil edin!");
            }

            Console.WriteLine("\nÇıxmaq üçün bir düyməyə basın...");
            Console.ReadKey();
        }
    }
}