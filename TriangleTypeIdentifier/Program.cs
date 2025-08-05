Console.WriteLine("Triangle Type Identifier");
Console.WriteLine("----------------------");

while (true)
{
    double[] sides = new double[3];
    
    for (int i = 0; i < 3; i++)
    {
        while (true)
        {
            Console.Write($"Enter length of side {i + 1} (or -1 to exit): ");
            string? input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
                continue;

            if (!double.TryParse(input, out double side))
            {
                Console.WriteLine("Please enter a valid number.");
                continue;
            }

            if (side == -1)
                return;

            if (side <= 0)
            {
                Console.WriteLine("Side length must be greater than 0.");
                continue;
            }

            sides[i] = side;
            break;
        }
    }

    // Check if the sides can form a triangle
    if (sides[0] + sides[1] <= sides[2] || 
        sides[1] + sides[2] <= sides[0] || 
        sides[0] + sides[2] <= sides[1])
    {
        Console.WriteLine("These sides cannot form a triangle!");
        Console.WriteLine();
        continue;
    }

    string triangleType;
    if (sides[0] == sides[1] && sides[1] == sides[2])
    {
        triangleType = "Equilateral";
    }
    else if (sides[0] == sides[1] || sides[1] == sides[2] || sides[0] == sides[2])
    {
        triangleType = "Isosceles";
    }
    else
    {
        triangleType = "Scalene";
    }

    Console.WriteLine($"This is a {triangleType} Triangle");
    Console.WriteLine();
}
