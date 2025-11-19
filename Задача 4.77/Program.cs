
Console.Write("Введите первое число белой фигуры: ");
double a = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите второе число белой фигуры: ");
double b = Convert.ToDouble(Console.ReadLine());

Console.Write("Введите первое число чёрной фигуры: ");
double c = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите второе число чёрной фигуры: ");
double d = Convert.ToDouble(Console.ReadLine());

Console.Write("Введите первое число целевого поля: ");
double e = Convert.ToDouble(Console.ReadLine());
Console.Write("Введите второе число целевого поля: ");
double f = Convert.ToDouble(Console.ReadLine());

double t;
t = Math.Abs(c - e);
double c2;
c2 = Math.Abs(d - f);
double c22;
c22 = b + 1;
double c222 = b - 1;
double c6;
c6 = t % 10;
double c9 = Math.Round(c6, 0);

if ((a == c || b == f) & (c == e || d == f))
{
    Console.WriteLine($"Ладья и ладья.");
}
else
{
    Console.WriteLine($"!НЕПРАВИЛЬНО!");
}

if ((a == e || b == f) & (c == e || d == f || t == c2))
{
    Console.WriteLine($"Ладья и ферзь.");
}
else
{
    Console.WriteLine($"!НЕПРАВИЛЬНО!");
}

Console.WriteLine($"\n Извините, я устал.");