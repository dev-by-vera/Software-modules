//Задание 1
//Литерал - константа которая включена в саму программу
//Примеры: 
//double a = 5.5;
//string name = "Ivan"
//char a = 'd'

//Задание 2 
//char это тип данных который хранит один символ, записывается в одинарных ковычках. string тип данных который хранит строку, записывается в двойных ковычках

//Задание 3
//var - это ключевое слово которое позволяет программе самостоятельно определить тип данных. 
//var x; не компелируется потому что переменной х не присвоено значение, программа не сможет понять что это за тип данных
//var y = null; не компелируется потому что значение вне скобочек, нужны скобочки
//после var n = 5; нельзя написать n = "text"; потому, что переменной уже присвоено значение int, а потом вводится строковое значение

//Задание 4
//Метод Int.Parse используется для преобразования строкового представления числа в 32-битное целое число со знаком
//Convert.ToInt32() - это метод, который преобразует значение в целое число типа int.
//int.TryParse — это статический метод, который пытается преобразовать строку в целое число (int),
//возвращает true при успехе и false при неудаче, а результат записывает в переменную через параметр out
//при вводе abc в первых двух случаях будет ошибка, а в третьем - false

//a)  
string s = "A\tB\\C";
Console.WriteLine(s);
Console.WriteLine(s.Length);
// компилятор выведет результат переменной, учитывая табуляцию, а потом длину переменной

// b) 
string p = @"C:\temp\new";
Console.WriteLine(p);
Console.WriteLine(p.Length);
// компилятор выведет результат без табуляции т.к. знак @ говорит воспринимать как текст все символы, а потом длину переменной

// c) 
char c = 'A';
Console.WriteLine(c + 1);
Console.WriteLine((char)(c + 1));
// компилятор выведет сначала 66 (числовой код буквы А (65) +1), а потом выведет букву под кодом 66 но преобразуя обратно в символ (В)

// d) 
int a = 7;
int b = 2;
Console.WriteLine(a / b);
double d = a / b;
Console.WriteLine(d);
Console.WriteLine((double)a / b);
// компилятор выведет сначала деление без остатка. Потом мы так же сделали деление без остатка но преобразовали в double,
//но ответ будет таким же как в первом делении т.к. дробную часть уже не вернуть. В третьем случае получится уже дробная часть - деление с остатком

//Escape-последовательности:
Console.WriteLine("Имя:\tОлег\nПуть: \"C:\\Users\\Admin\"\n\u00A9 2026");

//Методы
//4.1.
static class MyMath
{
    public static int Square(int x)
    {
        return x * x;
    }

    public static int Max(int a, int b)
    {
        if (a > b)
        {
            return a;
        }
        else
        {
            return b;
        }
    }

    public static bool IsEven(int n)
    {
        if (n % 2 == 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public static void PrintLine(string text)
    {
        Console.WriteLine("-----");
        Console.WriteLine(text);
        Console.WriteLine("-----");
    }
}
class Program
{
    static void Main()
    {
        int result = MyMath.Square(5);
        Console.WriteLine(result);

        int result2 = MyMath.Max(10, 20);
        Console.WriteLine(result2);

        bool result3 = MyMath.IsEven(7);
        Console.WriteLine(result3);

        MyMath.PrintLine("Привет");
    }
}

//4.2. 
class Lamp
{
    bool IsOn = false;

    public void TurnOn()
    {
        IsOn = true;
    }

    public void TurnOff()
    {
        IsOn = false;
    }

    public string Status()
    {
        if (IsOn == true)
        {
            return "Включена";
        }
        else
        {
            return "Выключена";
        }
    }
}
class Program
{
    static void Main()
    {
        Lamp lamp1 = new Lamp();

        lamp1.TurnOn();
        Console.WriteLine(lamp1.Status());

        lamp1.TurnOff();
        Console.WriteLine(lamp1.Status());
    }
}

//Массивы и методы массивов
//5.1
int[] nums = { 5, 3, 9, 1, 7 };

Console.WriteLine(nums.Length);
Console.WriteLine(nums.First());
Console.WriteLine(nums.Last());

int sum = 0;
int min = nums[0];
int max = nums[0];

for (int i = 0; i < nums.Length; i++)
{
    sum += nums[i];

    if (nums[i] < min)
        min = nums[i];

    if (nums[i] > max)
        max = nums[i];
}

Console.WriteLine(sum);
Console.WriteLine(min);
Console.WriteLine(max);

//5.2
int[] nums = { 5, 3, 9, 1, 7 };

Array.Sort(nums);
Console.WriteLine(string.Join(" ", nums));

Array.Reverse(nums);
Console.WriteLine(string.Join(" ", nums));

Console.WriteLine(Array.IndexOf(nums, 9));

int[] dst = new int[5];
Array.Copy(nums, dst, 5);
Console.WriteLine(string.Join(" ", dst));

Array.Resize(ref nums, 8);
Console.WriteLine(string.Join(" ", nums));

Array.Clear(nums, 0, 2);
Console.WriteLine(string.Join(" ", nums));

//5.3
//Console.WriteLine(nums[nums.Length]); -  будет ошибка, т.к. по длине массива 5 символов, но программа когда будет пытаться получить
//5-тый индекс уйдет в ошибку т.к. счет будет с 0 (1ый элемент), и дойдет только до 4того (0,1,2,3,4)

//5.4 
int[] nums = { 5, 3, 9, 1, 7 };
int[] b = nums; 
b[0] = 100;
// nums[0] равен 100, потому что int[] b = nums; не создает новый массив, и в итоге обе переменные ссылаются на один и тот же массив
// независимую копию можно создать через Array.Copy() или ToArray(), или скопировать через цикл for
