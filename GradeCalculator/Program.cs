Console.WriteLine("Grade Calculator");
Console.WriteLine("-----------------");

while (true)
{
    Console.Write("Enter a numerical grade (0-100), or -1 to exit: ");
    string? input = Console.ReadLine();

    if (string.IsNullOrEmpty(input))
        continue;

    if (!int.TryParse(input, out int grade))
    {
        Console.WriteLine("Please enter a valid number.");
        continue;
    }

    if (grade == -1)
        break;

    if (grade < 0 || grade > 100)
    {
        Console.WriteLine("Please enter a grade between 0 and 100.");
        continue;
    }

    string letterGrade = grade switch
    {
        >= 90 => "A",
        >= 80 => "B",
        >= 70 => "C",
        >= 60 => "D",
        _ => "F"
    };

    Console.WriteLine($"Letter Grade: {letterGrade}");
    Console.WriteLine();
}
