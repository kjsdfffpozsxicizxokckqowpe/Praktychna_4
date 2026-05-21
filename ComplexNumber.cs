using System.Text;

readonly struct ComplexNumber : IEquatable<ComplexNumber>
{
    public ComplexNumber(double real, double imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    public double Real { get; }
    public double Imaginary { get; }

    public static ComplexNumber operator +(ComplexNumber left, ComplexNumber right)
    {
        return new ComplexNumber(left.Real + right.Real, left.Imaginary + right.Imaginary);
    }

    public static ComplexNumber operator -(ComplexNumber left, ComplexNumber right)
    {
        return new ComplexNumber(left.Real - right.Real, left.Imaginary - right.Imaginary);
    }

    public static ComplexNumber operator *(ComplexNumber left, ComplexNumber right)
    {
        return new ComplexNumber(
            left.Real * right.Real - left.Imaginary * right.Imaginary,
            left.Real * right.Imaginary + left.Imaginary * right.Real);
    }

    public static ComplexNumber operator /(ComplexNumber left, ComplexNumber right)
    {
        var denominator = right.Real * right.Real + right.Imaginary * right.Imaginary;
        if (denominator == 0)
        {
            return new ComplexNumber(0, 0);
        }

        return new ComplexNumber(
            (left.Real * right.Real + left.Imaginary * right.Imaginary) / denominator,
            (left.Imaginary * right.Real - left.Real * right.Imaginary) / denominator);
    }

    public static bool operator ==(ComplexNumber left, ComplexNumber right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(ComplexNumber left, ComplexNumber right)
    {
        return !left.Equals(right);
    }

    public bool Equals(ComplexNumber other)
    {
        return Real.Equals(other.Real) && Imaginary.Equals(other.Imaginary);
    }

    public override bool Equals(object? obj)
    {
        return obj is ComplexNumber other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Real, Imaginary);
    }

    public override string ToString()
    {
        var sign = Imaginary >= 0 ? "+" : "-";
        return $"{Real:F2} {sign} {Math.Abs(Imaginary):F2}i";
    }
}
