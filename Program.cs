Console.WriteLine("Conditions, Arrays, Lists and Loops Examples");

// Contitions
int number = 7;
if (number < 0)
{
    Console.WriteLine($"{number} is negative"); // interpolation   
}
else if (number == 0)
{
    Console.WriteLine("Number is 0");
}
else
{
    Console.WriteLine($"{number} is positive");
}

// Ternary operator
string parity = (number % 2 == 0) ? "even" : "odd";
Console.WriteLine($"{number} is {parity} (checked with ternary).");


// Switch statement
Console.WriteLine("Enter a Number: ");
Console.WriteLine("1-Add a Product:");
Console.WriteLine("2-Search a Product:");
Console.WriteLine("3-Delete a Product:");
Console.WriteLine("0-Quit");
Console.Write("Enter a Number: ");
string userInput = Console.ReadLine();
switch (userInput)
{
    case "1":
        //Console.WriteLine("You chose to add a product.");
        AddProduct();
        break;

    case "2":
        //Console.WriteLine("You chose to search a product.");
        SearchProduct();
        break;

    case "3":
        //Console.WriteLine("You chose to delete a product.");
        DeleteProduct();
        break;

    default:
        Console.WriteLine("Invalid choice.");
        break;
}

void AddProduct()
{
    Console.WriteLine("Adding a product...");
    // Code to add a product goes here
}

void SearchProduct()
{
    Console.WriteLine("Searching for a product...");
    // Code to search for a product goes here
}

void DeleteProduct()
{
    Console.WriteLine("Deleting a product...");
    // Code to delete a product goes here
}

