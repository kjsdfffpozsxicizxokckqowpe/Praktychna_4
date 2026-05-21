using System.Text;

sealed class StudentGroup
{
    private readonly List<Student> _students = [];

    public StudentGroup(string name)
    {
        Name = name;
    }

    public string Name { get; }
    public IReadOnlyList<Student> Students => _students;
    public int Count => _students.Count;

    public Student? this[string recordBookNumber] => _students.FirstOrDefault(student => student.RecordBookNumber == recordBookNumber);

    public static StudentGroup operator +(StudentGroup left, StudentGroup right)
    {
        var group = new StudentGroup($"{left.Name}+{right.Name}");
        foreach (var student in left._students.Concat(right._students))
        {
            group.AddStudent(student);
        }

        return group;
    }

    public void AddStudent(Student student)
    {
        if (_students.All(item => item.RecordBookNumber != student.RecordBookNumber))
        {
            _students.Add(student);
        }
    }

    public Student? BestStudent()
    {
        return _students.OrderDescending().FirstOrDefault();
    }

    public StudentGroup MergeGroups(StudentGroup other)
    {
        return this + other;
    }

    public string GetInfo()
    {
        var builder = new StringBuilder();
        builder.AppendLine($"Група {Name}");
        foreach (var student in _students)
        {
            builder.AppendLine(student.GetInfo());
        }

        return builder.ToString();
    }
}

