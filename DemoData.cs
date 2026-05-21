using System.Text;

static class DemoData
{
    public static StudentGroup CreateFirstGroup()
    {
        var group = new StudentGroup("КН-21");
        group.AddStudent(new Student("Куцевич Андрій Сергійович", "12345678", 9.4, 86, [9, 10, 9]));
        group.AddStudent(new Student("Петренко Іван Олегович", "87654321", 7.2, 64, [7, 8, 6]));
        return group;
    }

    public static StudentGroup CreateSecondGroup()
    {
        var group = new StudentGroup("КН-22");
        group.AddStudent(new Student("Шевченко Марія Ігорівна", "11223344", 8.8, 91, [9, 9, 8]));
        return group;
    }
}

