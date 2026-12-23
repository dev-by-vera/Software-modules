namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите номер операции");
            Console.WriteLine("1 - сумма чисел");
            Console.WriteLine("2 - разность чисел");
            Console.WriteLine("3 - деление чисел");
            Console.WriteLine("4 - умножение чисел");

            string n = Console.ReadLine();
            Console.WriteLine("Введите первое число");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите второе число");
            int b = Convert.ToInt32(Console.ReadLine());

            if (n == "1")
                Console.WriteLine(Calculator.Summa(a,b));
            if (n == "2")
                Console.WriteLine(Calculator.Raznost(a, b));
            if (n == "3")
                Console.WriteLine(Calculator.Delenie(a, b));
            if (n == "4")
                Console.WriteLine(Calculator.Ymnojenie(a, b));
        }
    }
}
static class Calculator
{
    public static int Summa(int a, int b)
    {
        return a + b;
    }
    public static int Raznost(int a, int b)
    {
        return a - b;
    }
    public static float Delenie(int a, int b)
    {
        return (float)a / b;
    }
    public static int Ymnojenie (int a, int b)
    {
        return a * b;
    }
}
