using System.Text;

readonly struct Vector : IEquatable<Vector>
{
    public Vector(double x, double y, double z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public double X { get; }
    public double Y { get; }
    public double Z { get; }
    public double Length => Math.Sqrt(X * X + Y * Y + Z * Z);

    public static Vector operator +(Vector left, Vector right)
    {
        return new Vector(left.X + right.X, left.Y + right.Y, left.Z + right.Z);
    }

    public static Vector operator -(Vector left, Vector right)
    {
        return new Vector(left.X - right.X, left.Y - right.Y, left.Z - right.Z);
    }

    public static Vector operator *(Vector vector, double scalar)
    {
        return new Vector(vector.X * scalar, vector.Y * scalar, vector.Z * scalar);
    }

    public static Vector operator *(double scalar, Vector vector)
    {
        return vector * scalar;
    }

    public static bool operator ==(Vector left, Vector right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(Vector left, Vector right)
    {
        return !left.Equals(right);
    }

    public static bool operator >(Vector left, Vector right)
    {
        return left.Length > right.Length;
    }

    public static bool operator <(Vector left, Vector right)
    {
        return left.Length < right.Length;
    }

    public static Vector operator ++(Vector vector)
    {
        return new Vector(vector.X + 1, vector.Y + 1, vector.Z + 1);
    }

    public static Vector operator --(Vector vector)
    {
        return new Vector(vector.X - 1, vector.Y - 1, vector.Z - 1);
    }

    public static explicit operator double(Vector vector)
    {
        return vector.Length;
    }

    public bool Equals(Vector other)
    {
        return X.Equals(other.X) && Y.Equals(other.Y) && Z.Equals(other.Z);
    }

    public override bool Equals(object? obj)
    {
        return obj is Vector other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y, Z);
    }

    public override string ToString()
    {
        return $"({X:F2}; {Y:F2}; {Z:F2})";
    }
}

