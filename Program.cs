using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var firstGroup = DemoData.CreateFirstGroup();
var secondGroup = DemoData.CreateSecondGroup();

while (true)
{
    PrintMenu(firstGroup);
    var choice = Read("Ваш вибір: ");

    switch (choice)
    {
        case "1":
            Console.WriteLine(firstGroup.GetInfo());
            break;
        case "19":
            CompareStudents(firstGroup);
            break;
        case "20":
            var merged = firstGroup + secondGroup;
            Console.WriteLine(merged.GetInfo());
            break;
        case "21":
            DemoVector();
            break;
        case "22":
            DemoGradePoint();
            break;
        case "23":
            Console.WriteLine(firstGroup.BestStudent()?.GetInfo() ?? "Студентів немає.");
            break;
        case "24":
            DemoAllOperators(firstGroup, secondGroup);
            break;
        case "25":
            DemoComplex();
            break;
        case "0":
            return;
        default:
            Console.WriteLine("У цій демонстраційній версії основні пункти попередніх практичних збережені як структура меню, а тема №4 винесена в пункти 19-25.");
            break;
    }

    Pause();
}

static void PrintMenu(StudentGroup group)
{
    Console.Clear();
    Console.WriteLine("Student Group Management System: оператори");
    Console.WriteLine($"Група: {group.Name}, студентів: {group.Count}");
    Console.WriteLine("1. Вивести студентів");
    Console.WriteLine("2-18. Пункти попередніх практичних");
    Console.WriteLine("19. Порівняти двох студентів");
    Console.WriteLine("20. Об'єднати дві групи");
    Console.WriteLine("21. Продемонструвати Vector");
    Console.WriteLine("22. Продемонструвати GradePoint");
    Console.WriteLine("23. Знайти найкращого студента");
    Console.WriteLine("24. Тестування перевантажених операторів");
    Console.WriteLine("25. Варіант 1: Complex");
    Console.WriteLine("0. Вийти");
}

static void CompareStudents(StudentGroup group)
{
    var first = group[Read("Залікова першого студента: ")];
    var second = group[Read("Залікова другого студента: ")];
    if (first is null || second is null)
    {
        Console.WriteLine("Студентів для порівняння не знайдено.");
        return;
    }

    Console.WriteLine($"{first.FullName} > {second.FullName}: {first > second}");
    Console.WriteLine($"{first.FullName} < {second.FullName}: {first < second}");
    Console.WriteLine($"{first.FullName} == {second.FullName}: {first == second}");
}

static void DemoVector()
{
    var a = new Vector(3, 4, 0);
    var b = new Vector(1, 2, 2);
    Console.WriteLine($"a = {a}");
    Console.WriteLine($"b = {b}");
    Console.WriteLine($"a + b = {a + b}");
    Console.WriteLine($"a - b = {a - b}");
    Console.WriteLine($"a * 2 = {a * 2}");
    Console.WriteLine($"++a = {++a}");
    Console.WriteLine($"Довжина a: {(double)a:F2}");
    Console.WriteLine($"a > b: {a > b}");
}

static void DemoGradePoint()
{
    GradePoint grade = 7.5;
    Console.WriteLine($"grade = {grade}");
    grade++;
    Console.WriteLine($"++grade = {grade}");
    Console.WriteLine($"grade + 1.2 = {grade + 1.2}");
    Console.WriteLine(grade ? "Оцінка висока" : "Оцінка звичайна");
    double numeric = grade;
    Console.WriteLine($"double = {numeric:F2}");
}

static void DemoAllOperators(StudentGroup firstGroup, StudentGroup secondGroup)
{
    var first = firstGroup.Students[0];
    var second = firstGroup.Students[1];
    var team = first + second;
    Console.WriteLine(team.GetInfo());
    Console.WriteLine($"first >= second: {first >= second}");
    Console.WriteLine($"first != second: {first != second}");
    Console.WriteLine($"firstGroup + secondGroup: {(firstGroup + secondGroup).Count} студентів");
}

static void DemoComplex()
{
    var a = new ComplexNumber(4, 3);
    var b = new ComplexNumber(2, -1);
    Console.WriteLine($"a = {a}");
    Console.WriteLine($"b = {b}");
    Console.WriteLine($"a + b = {a + b}");
    Console.WriteLine($"a - b = {a - b}");
    Console.WriteLine($"a * b = {a * b}");
    Console.WriteLine($"a / b = {a / b}");
    Console.WriteLine($"a == b: {a == b}");
}

static string Read(string prompt)
{
    Console.Write(prompt);
    return Console.ReadLine()?.Trim() ?? string.Empty;
}

static void Pause()
{
    Console.WriteLine();
    Console.Write("Enter...");
    Console.ReadLine();
}

