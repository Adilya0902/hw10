using System;

public class Complex
{
    public double Real { get; }
    public double Imag { get; }
    public Complex(double real, double imag) { Real = real; Imag = imag; }

    public static Complex operator +(Complex a, Complex b) => new Complex(a.Real + b.Real, a.Imag + b.Imag);
    public static Complex operator -(Complex a, Complex b) => new Complex(a.Real - b.Real, a.Imag - b.Imag);
    public static Complex operator *(Complex a, Complex b) => new Complex(a.Real * b.Real - a.Imag * b.Imag, a.Real * b.Imag + a.Imag * b.Real);

    public static bool operator ==(Complex a, Complex b) => Math.Abs(a.Real - b.Real) < 1e-9 && Math.Abs(a.Imag - b.Imag) < 1e-9;
    public static bool operator !=(Complex a, Complex b) => !(a == b);
    public override bool Equals(object obj) => obj is Complex c && this == c;
    public override int GetHashCode() => HashCode.Combine(Real, Imag);

    public override string ToString() => $"{Real} + {Imag}i";
}