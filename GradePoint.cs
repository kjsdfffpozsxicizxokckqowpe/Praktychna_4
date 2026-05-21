using System.Text;

readonly struct GradePoint : IEquatable<GradePoint>
{
    public GradePoint(double value)
    {
        Value = Math.Clamp(Math.Round(value, 2), 0, 10);
    }

    public double Value { get; }

    public static GradePoint operator +(GradePoint left, GradePoint right)
    {
        return new GradePoint(left.Value + right.Value);
    }

    public static GradePoint operator ++(GradePoint grade)
    {
        return new GradePoint(grade.Value + 1);
    }

    public static GradePoint operator --(GradePoint grade)
    {
        return new GradePoint(grade.Value - 1);
    }

    public static bool operator >(GradePoint left, GradePoint right)
    {
        return left.Value > right.Value;
    }

    public static bool operator <(GradePoint left, GradePoint right)
    {
        return left.Value < right.Value;
    }

    public static bool operator >=(GradePoint left, GradePoint right)
    {
        return left.Value >= right.Value;
    }

    public static bool operator <=(GradePoint left, GradePoint right)
    {
        return left.Value <= right.Value;
    }

    public static bool operator true(GradePoint grade)
    {
        return grade.Value >= 8;
    }

    public static bool operator false(GradePoint grade)
    {
        return grade.Value < 8;
    }

    public static implicit operator GradePoint(double value)
    {
        return new GradePoint(value);
    }

    public static implicit operator double(GradePoint grade)
    {
        return grade.Value;
    }

    public bool Equals(GradePoint other)
    {
        return Value.Equals(other.Value);
    }

    public override bool Equals(object? obj)
    {
        return obj is GradePoint other && Equals(other);
    }

    public override int GetHashCode()
    {
        return Value.GetHashCode();
    }

    public override string ToString()
    {
        return Value.ToString("F2");
    }
}

