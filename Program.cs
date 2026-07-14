// Assignment 2.3.2
// Design a tip calculator : enter the bill total, tip % and display grand total after adding tip.
// Use the format specifiers to display currency, % symbol.

// Set up a loop to enable additional calculations or end program

bool keepGoing = true;

while (keepGoing)

// Ask for user input on bill and tip percentage
// Convert user input to double
{
    Console.WriteLine("Please enter bill total:");
    double billTotal = Convert.ToDouble(Console.ReadLine());

    Console.WriteLine("Please enter tip percentage:");
    double tipPercentage = Convert.ToDouble(Console.ReadLine());

    // Create new variables and assign them values from user input

    // Converts user input into a decimal

    double tipRate = tipPercentage / 100;

    // Multiplies bill by tipRate

    double tipAmount = billTotal * tipRate;

    // Adds up original bill and tip to display grand total
    double grandTotal = billTotal + tipAmount;

    // Display results back to user using format specifiers for currency and percentage

    Console.WriteLine($"Bill total: {billTotal:C}");
    Console.WriteLine($"Tip percentage: {tipRate:P}");
    Console.WriteLine($"Tip amount: {tipAmount:C}");
    Console.WriteLine($"Grand total: {grandTotal:C}");

    // Ask user for another calculation to complete or end the loop

    Console.Write("Would you like another calculation? (Y/N): ");
    string answer = Console.ReadLine();

    if (answer == "N" || answer == "n")

    {
        keepGoing = false;
    }
}

