using System;

public class Rational
{
    public int Numerator { get; }
    public int Denominator { get; }

    public Rational(int num, int den)
    {
        if (den == 0) throw new DivideByZeroException();
        if (den < 0) { num = -num; den = -den; }
        int g = GCD(Math.Abs(num), den);
        Numerator = num / g;
        Denominator = den / g;
    }

    private static int GCD(int a, int b) => b == 0 ? a : GCD(b, a % b);

    public static Rational operator +(Rational a, Rational b) => new Rational(a.Numerator * b.Denominator + b.Numerator * a.Denominator, a.Denominator * b.Denominator);
    public static Rational operator -(Rational a, Rational b) => new Rational(a.Numerator * b.Denominator - b.Numerator * a.Denominator, a.Denominator * b.Denominator);
    public static Rational operator *(Rational a, Rational b) => new Rational(a.Numerator * b.Numerator, a.Denominator * b.Denominator);
    public static Rational operator /(Rational a, Rational b) => new Rational(a.Numerator * b.Denominator, a.Denominator * b.Numerator);
    public static Rational operator %(Rational a, Rational b) => a - (a / b) * b; // пример

    public static Rational operator ++(Rational a) => new Rational(a.Numerator + a.Denominator, a.Denominator);
    public static Rational operator --(Rational a) => new Rational(a.Numerator - a.Denominator, a.Denominator);

    public static bool operator ==(Rational a, Rational b) => a.Numerator * b.Denominator == b.Numerator * a.Denominator;
    public static bool operator !=(Rational a, Rational b) => !(a == b);
    public static bool operator <(Rational a, Rational b) => a.Numerator * b.Denominator < b.Numerator * a.Denominator;
    public static bool operator >(Rational a, Rational b) => a.Numerator * b.Denominator > b.Numerator * a.Denominator;
    public static bool operator <=(Rational a, Rational b) => a < b || a == b;
    public static bool operator >=(Rational a, Rational b) => a > b || a == b;

    public static implicit operator double(Rational r) => (double)r.Numerator / r.Denominator;
    public static implicit operator float(Rational r) => (float)r.Numerator / r.Denominator;
    public static explicit operator int(Rational r) => r.Numerator / r.Denominator;

    public override string ToString() => $"{Numerator}/{Denominator}";
}