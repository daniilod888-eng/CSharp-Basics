using System.Globalization;

//  1
Console.Write("Enter a number (1-100): ");
int num1 = int.Parse(Console.ReadLine()!);

if (num1 < 1 || num1 > 100)
{
    Console.WriteLine("Error: number must be between 1 and 100!");
}
else if (num1 % 3 == 0 && num1 % 5 == 0)
{
    Console.WriteLine("Fizz Buzz");
}
else if (num1 % 3 == 0)
{
    Console.WriteLine("Fizz");
}
else if (num1 % 5 == 0)
{
    Console.WriteLine("Buzz");
}
else
{
    Console.WriteLine(num1);
}

//  2
Console.Write("Enter value: ");
double value2 = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
Console.Write("Enter percent: ");
double percent2 = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);

double result2 = (value2 * percent2) / 100;
Console.WriteLine("Result: " + result2);

//  3
Console.Write("Enter 1st digit: ");
int d1 = int.Parse(Console.ReadLine()!);
Console.Write("Enter 2nd digit: ");
int d2 = int.Parse(Console.ReadLine()!);
Console.Write("Enter 3rd digit: ");
int d3 = int.Parse(Console.ReadLine()!);
Console.Write("Enter 4th digit: ");
int d4 = int.Parse(Console.ReadLine()!);

int result3 = d1 * 1000 + d2 * 100 + d3 * 10 + d4;
Console.WriteLine("Result number: " + result3);

//  4
Console.Write("Enter a 6-digit number: ");
int num4 = int.Parse(Console.ReadLine()!);

if (num4 < 100000 || num4 > 999999)
{
    Console.WriteLine("Error: number must be 6-digit!");
}
else
{
    Console.Write("Enter 1st position (1-6): ");
    int pos1 = int.Parse(Console.ReadLine()!);
    Console.Write("Enter 2nd position (1-6): ");
    int pos2 = int.Parse(Console.ReadLine()!);

    if (pos1 < 1 || pos1 > 6 || pos2 < 1 || pos2 > 6)
    {
        Console.WriteLine("Error: positions must be between 1 and 6!");
    }
    else
    {
        char[] digits4 = num4.ToString().ToCharArray();
        (digits4[pos1 - 1], digits4[pos2 - 1]) = (digits4[pos2 - 1], digits4[pos1 - 1]);
        int result4 = int.Parse(new string(digits4));
        Console.WriteLine("Result number: " + result4);
    }
}

//  5
Console.Write("Enter date (dd.MM.yyyy): ");
string inputDate = Console.ReadLine()!;

if (DateTime.TryParseExact(inputDate, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date5))
{
    string season = date5.Month switch
    {
        12 or 1 or 2 => "Winter",
        3 or 4 or 5 => "Spring",
        6 or 7 or 8 => "Summer",
        _ => "Autumn"
    };

    string dayOfWeek = date5.DayOfWeek.ToString();
    Console.WriteLine($"{season} {dayOfWeek}");
}
else
{
    Console.WriteLine("Error: invalid date format!");
}

// 6
Console.Write("Enter temperature: ");
double temp6 = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
Console.Write("Choose conversion (1 - Fahrenheit to Celsius, 2 - Celsius to Fahrenheit): ");
int choice6 = int.Parse(Console.ReadLine()!);

if (choice6 == 1)
{
    double celsius = (temp6 - 32) * 5 / 9;
    Console.WriteLine("Celsius: " + celsius);
}
else if (choice6 == 2)
{
    double fahrenheit = (temp6 * 9 / 5) + 32;
    Console.WriteLine("Fahrenheit: " + fahrenheit);
}
else
{
    Console.WriteLine("Error: invalid choice!");
}

//  7
Console.Write("Enter start of range: ");
int start7 = int.Parse(Console.ReadLine()!);
Console.Write("Enter end of range: ");
int end7 = int.Parse(Console.ReadLine()!);

if (start7 > end7)
{
    (start7, end7) = (end7, start7);
}

for (int i = start7; i <= end7; i++)
{
    if (i % 2 == 0)
    {
        Console.Write(i + " ");
    }
}
Console.WriteLine();

// 8
Console.Write("Enter a number: ");
int num8 = int.Parse(Console.ReadLine()!);

if (num8 < 0)
{
    Console.WriteLine("Not an Armstrong number");
}
else
{
    string s8 = num8.ToString();
    int power = s8.Length;
    long sum8 = 0;

    foreach (char ch in s8)
    {
        int digit = ch - '0';
        long term = 1;
        for (int p = 0; p < power; p++)
        {
            term *= digit;
        }
        sum8 += term;
    }

    if (sum8 == num8)
    {
        Console.WriteLine("Armstrong number");
    }
    else
    {
        Console.WriteLine("Not an Armstrong number");
    }
}

// 9
Console.Write("Enter a number: ");
int num9 = int.Parse(Console.ReadLine()!);

if (num9 <= 1)
{
    Console.WriteLine("Not a perfect number");
}
else
{
    int sum9 = 0;
    for (int i = 1; i <= num9 / 2; i++)
    {
        if (num9 % i == 0)
        {
            sum9 += i;
        }
    }

    if (sum9 == num9)
    {
        Console.WriteLine("Perfect number");
    }
    else
    {
        Console.WriteLine("Not a perfect number");
    }
}