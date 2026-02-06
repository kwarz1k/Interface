Console.Write("Введите рубли:");
long rub1 = long.Parse(Console.ReadLine()!);
Console.Write("Введите копейки:");
int kop1 = int.Parse(Console.ReadLine()!);
IPair m1 = new Money(rub1, kop1);

Console.Write("Введите рубли:");
long rub2 = long.Parse(Console.ReadLine()!);
Console.Write("Введите копейки:");
int kop2 = int.Parse(Console.ReadLine()!);
IPair m2 = new Money(rub2, kop2);

m1.Add(m2);
m1.Sub(m2);
m1.Mul(m2);
m1.Div(m2);
m1.Equ(m2);

Console.WriteLine("Введите действительную часть: ");
double real1 = double.Parse(Console.ReadLine()!);
Console.WriteLine("Введите мнимую часть: ");
double mnim1 = double.Parse(Console.ReadLine()!);
IPair z1 = new Complex(real1, mnim1);

Console.WriteLine("Введите действительную часть: ");
double real2 = double.Parse(Console.ReadLine()!);
Console.WriteLine("Введите мнимую часть: ");
double mnim2 = double.Parse(Console.ReadLine()!);
IPair z2 = new Complex(real2, mnim2);

z1.Add(z2);
z1.Sub(z2);
z1.Mul(z2);
z1.Div(z2);
z1.Equ(z2);


interface IPair
{
    void Add(IPair pair);
    void Sub(IPair pair);
    void Mul(IPair pair);
    void Div(IPair pair);
    bool Equ(IPair pair);
}

class Complex : IPair
{
    private double real;
    private double mnim;

    public double Real
    {
        get { return real; }
    }
    public double Mnim
    {
        get { return mnim; }
    }
    public Complex(double real, double mnim)
    {
        this.real = real;
        this.mnim = mnim;
    }
    public void Add(IPair pair)
    {
        double real_res = real + (pair as Complex)!.real;
        double mnim_res = mnim + (pair as Complex)!.mnim;
        Console.WriteLine($"{real_res}+{mnim_res}i Сложение");
    }
    public void Sub(IPair subbik)
    {
        double real_res = real - (subbik as Complex)!.real;
        double mnim_res = mnim - (subbik as Complex)!.mnim;
        Console.WriteLine($"{real_res}+{mnim_res}i Вычитание");
    }
    public void Mul(IPair umnoz)
    {
        double c = (umnoz as Complex)!.real;
        double d = (umnoz as Complex)!.mnim;
        double reas_res = real * c - mnim * d;
        double mnim_res = real * d + mnim * c;
        Console.WriteLine($"{reas_res}+{mnim_res}i Умножение");
    }
    public void Div(IPair delen)
    {
        double c = (delen as Complex)!.real;
        double d = (delen as Complex)!.mnim;
        double real_res = (real * c + mnim * d) / (c * c + d * d);
        double mnim_res = (mnim * c - real * d) / (c * c + d * d);
        Console.WriteLine($"{real_res}+{mnim_res}i Умножение");
    }
    public bool Equ(IPair pair)
    {
        if ((real == (pair as Complex)!.real) && (mnim == (pair as Complex)!.mnim)) return true;
        return false;

    }
    public override string? ToString()
    {
        if (mnim == 0) return $"{real}";
        return $"{real}+{mnim}i";
    }
}
class Money : IPair
{
    private long rubles;
    private int kopeyka;
    public long Rubles
    {
        get { return rubles; }
        set { if (value > 0) rubles = value; }
    }
    public int Kopeyka
    {
        get { return kopeyka; }
        set { if (value > 0) kopeyka = value; }
    }
    public Money(long rubles, int kopeyka)
    {
        this.rubles = rubles;
        this.kopeyka = kopeyka;
    }
    public void Add(IPair pair)
    {
        long rub = this.rubles + (pair as Money)!.rubles;
        int kop = 0;
        if (this.kopeyka + (pair as Money)!.kopeyka >= 100)
        {
            rub++;
            kop = this.kopeyka + (pair as Money)!.kopeyka - 100;
        }
        else
        {
            kop = this.kopeyka + (pair as Money)!.kopeyka;
        }

        Console.WriteLine($"{rub} рублей {kop} копеек Сложение");
    }

    public void Sub(IPair subbik)
    {
        long rub = this.rubles - (subbik as Money)!.rubles;
        int kop = 0;
        if (this.kopeyka - (subbik as Money)!.kopeyka >= 100)
        {
            rub--;
            kop = this.kopeyka + (subbik as Money)!.kopeyka - 100;
        }
        else
        {
            kop = this.kopeyka - (subbik as Money)!.kopeyka;
        }
        Console.WriteLine($"{rub} рублей {kop} копеек Вычитание");
    }

    public void Mul(IPair umnoz)
    {
        long rub = this.rubles * (umnoz as Money)!.rubles;
        int kop = 0;
        if (this.kopeyka * (umnoz as Money)!.kopeyka >= 100)
        {
            rub--;
            kop = this.kopeyka * (umnoz as Money)!.kopeyka - 100;
        }
        else
        {
            kop = this.kopeyka * (umnoz as Money)!.kopeyka;
        }
        Console.WriteLine($"{rub} рублей {kop} копеек Умножение");
    }

    public void Div(IPair delen)
    {
        long rub = this.rubles / (delen as Money)!.rubles;
        int kop = 0;
        if (this.kopeyka / (delen as Money)!.kopeyka >= 100)
        {
            rub--;
            kop = this.kopeyka / (delen as Money)!.kopeyka - 100;
        }
        else
        {
            kop = this.kopeyka / (delen as Money)!.kopeyka;
        }
        Console.WriteLine($"{rub} рублей {kop} копеек Деление");
    }
    public bool Equ(IPair pair)
    {
        if ((this.rubles == (pair as Money)!.rubles) && (this.Kopeyka == (pair as Money)!.kopeyka)) return true;
        return false;
    }

    public override string? ToString()
    {
        return $"{rubles} рублей {kopeyka} копеек";
    }
}