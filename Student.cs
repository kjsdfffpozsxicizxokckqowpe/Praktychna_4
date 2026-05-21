using System.Text;

sealed class Student : IEquatable<Student>
{
    public Student(string fullName, string recordBookNumber, double averageGrade, int courseProgress, List<GradePoint> grades)
    {
        FullName = fullName;
        RecordBookNumber = recordBookNumber;
        AverageGrade = Math.Clamp(Math.Round(averageGrade, 2), 0, 10);
        CourseProgress = Math.Clamp(courseProgress, 0, 100);
        Grades = grades;
    }

    public string FullName { get; }
    public string RecordBookNumber { get; }
    public double AverageGrade { get; }
    public int CourseProgress { get; }
    public List<GradePoint> Grades { get; }

    public static bool operator >(Student left, Student right)
    {
        return left.Score > right.Score;
    }

    public static bool operator <(Student left, Student right)
    {
        return left.Score < right.Score;
    }

    public static bool operator >=(Student left, Student right)
    {
        return left.Score >= right.Score;
    }

    public static bool operator <=(Student left, Student right)
    {
        return left.Score <= right.Score;
    }

    public static bool operator ==(Student? left, Student? right)
    {
        return EqualityComparer<Student>.Default.Equals(left, right);
    }

    public static bool operator !=(Student? left, Student? right)
    {
        return !(left == right);
    }

    public static Student operator +(Student left, Student right)
    {
        var grades = left.Grades.Concat(right.Grades).ToList();
        return new Student(
            $"{left.FullName} + {right.FullName}",
            $"{left.RecordBookNumber[..4]}{right.RecordBookNumber[..4]}",
            (left.AverageGrade + right.AverageGrade) / 2,
            (left.CourseProgress + right.CourseProgress) / 2,
            grades);
    }

    public string GetInfo()
    {
        var builder = new StringBuilder();
        builder.AppendLine($"{RecordBookNumber} | {FullName}");
        builder.AppendLine($"Середній бал: {AverageGrade:F2}");
        builder.AppendLine($"Прогрес: {CourseProgress}%");
        builder.AppendLine($"GradePoint: {string.Join(", ", Grades)}");
        return builder.ToString();
    }

    public bool Equals(Student? other)
    {
        return other is not null && RecordBookNumber == other.RecordBookNumber;
    }

    public override bool Equals(object? obj)
    {
        return Equals(obj as Student);
    }

    public override int GetHashCode()
    {
        return RecordBookNumber.GetHashCode();
    }

    private double Score => AverageGrade * 10 + CourseProgress;
}

