using System;

Console.Write("Введите a для эллипса: ");
double a1 = double.Parse(Console.ReadLine());
Console.Write("Введите b для эллипса: ");
double b1 = double.Parse(Console.ReadLine());
Ellipse ellipse = new Ellipse(a1, b1);
Console.WriteLine(ellipse);

Console.Write("Введите a для гиперболы: ");
double a2 = double.Parse(Console.ReadLine());
Console.Write("Введите b для гиперболы: ");
double b2 = double.Parse(Console.ReadLine());
Hyperbola hyperbola = new Hyperbola(a2, b2);
Console.WriteLine(hyperbola);

interface Function
{
    double Calculate(double x);
    double GetValue(double x);
}

class Ellipse : Function
{
    private double a, b;

    public double A
    {
        get { return a; }
        set { if (value > 0) a = value; }
    }

    public double B
    {
        get { return b; }
        set { if (value > 0) b = value; }
    }

    public Ellipse(double a, double b)
    {
        this.a = a;
        this.b = b;
    }

    public double Calculate(double x)
    {
        if (Math.Abs(x) > a) return 0;
        return b * Math.Sqrt(1 - (x * x) / (a * a));
    }

    public double GetValue(double x)
    {
        return Calculate(x);
    }

    public override string ToString()
    {
        return $"Эллипс (a={a:F2}, b={b:F2}): y=f({A:F2}) = {Calculate(A):F2}";
    }
}

class Hyperbola : Function
{
    private double a, b;

    public double A
    {
        get { return a; }
        set { if (value > 0) a = value; }
    }

    public double B
    {
        get { return b; }
        set { if (value > 0) b = value; }
    }

    public Hyperbola(double a, double b)
    {
        this.a = a;
        this.b = b;
    }

    public double Calculate(double x)
    {
        return (b / a) * x;
    }

    public double GetValue(double x)
    {
        return Calculate(x);
    }

    public override string ToString()
    {
        return $"Гипербола (a={a:F2}, b={b:F2}): y=f({A:F2}) = {Calculate(A):F2}";
    }
}
