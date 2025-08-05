Console.WriteLine("Movie Ticket Price Calculator");
Console.WriteLine("---------------------------");

const decimal REGULAR_PRICE = 10.00M;
const decimal DISCOUNTED_PRICE = 7.00M;

while (true)
{
    Console.Write("Enter customer's age (or -1 to exit): ");
    string? input = Console.ReadLine();

    if (string.IsNullOrEmpty(input))
        continue;

    if (!int.TryParse(input, out int age))
    {
        Console.WriteLine("Please enter a valid age.");
        continue;
    }

    if (age == -1)
        break;

    if (age < 0)
    {
        Console.WriteLine("Please enter a valid age.");
        continue;
    }

    decimal ticketPrice = (age <= 12 || age >= 65) ? DISCOUNTED_PRICE : REGULAR_PRICE;
    
    Console.WriteLine($"Ticket Price: GHC {ticketPrice:F2}");
    Console.WriteLine();
}
