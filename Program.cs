using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("    Welcome to Coffee Shop");
        Console.WriteLine("========================================\n");

        string[] coffeeNames = { "Espresso", "Latte", "Cappuccino", "Americano", "Macchiato" };
        double[] prices = { 2.50, 3.50, 3.75, 2.75, 3.25 };
        int[] unitsSold = { 0, 0, 0, 0, 0 };

        Console.WriteLine("--- Menu ---");
        for (int i = 0; i < coffeeNames.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {coffeeNames[i]} - ${prices[i]:F2}");
        }

        Console.WriteLine("\n--- Orders ---\n");

        int numOrders = GetNumberOfOrders();

        for (int i = 0; i < numOrders; i++)
        {
            int coffeeChoice = GetCoffeeChoice(coffeeNames.Length);
            
            if (coffeeChoice > 0)
            {
                int coffeeIndex = coffeeChoice - 1;
                string coffeeName = coffeeNames[coffeeIndex];
                double price = prices[coffeeIndex];

                unitsSold[coffeeIndex]++;

                string receipt = GenerateReceipt(coffeeName, price, i + 1);
                Console.WriteLine(receipt);
            }
        }

        Console.WriteLine("\n--- Sales Report ---\n");

        double totalRevenue = 0;
        for (int i = 0; i < prices.Length; i++)
        {
            totalRevenue += prices[i] * unitsSold[i];
        }
        Console.WriteLine($"Total Revenue: ${totalRevenue:F2}");

        int maxSold = 0;
        string bestSeller = "";
        for (int i = 0; i < unitsSold.Length; i++)
        {
            if (unitsSold[i] > maxSold)
            {
                maxSold = unitsSold[i];
                bestSeller = coffeeNames[i];
            }
        }
        Console.WriteLine($"Best Seller: {bestSeller}");

        Console.WriteLine("\nSales Summary:");
        for (int i = 0; i < coffeeNames.Length; i++)
        {
            if (unitsSold[i] > 0)
            {
                Console.WriteLine($"  {coffeeNames[i]}: {unitsSold[i]} sold");
            }
        }

        Console.WriteLine("\n--- Performance Rating ---");
        string rating = GetPerformanceRating(totalRevenue);
        Console.WriteLine($"Today's Rating: {rating}");
    }

    static int GetNumberOfOrders()
    {
        while (true)
        {
            Console.Write("How many orders do you want to process? ");
            string input = Console.ReadLine();

            try
            {
                int numOrders = int.Parse(input);
                if (numOrders > 0)
                    return numOrders;
                else
                    Console.WriteLine("Please enter a number greater than 0.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid integer.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: The number is too large.");
            }
        }
    }

    static int GetCoffeeChoice(int menuSize)
    {
        while (true)
        {
            Console.Write("Select coffee (1-5): ");
            string input = Console.ReadLine();

            try
            {
                int choice = int.Parse(input);

                if (choice >= 1 && choice <= menuSize)
                    return choice;
                else
                    Console.WriteLine($"Error: Please enter a number between 1 and {menuSize}.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid input. Please enter a valid integer.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Error: The number entered is too large or too small.");
            }
        }
    }

    static string GenerateReceipt(string coffeeName, double price, int orderNumber)
    {
        string size = GetSize(orderNumber);
        return $"Order #{orderNumber}: {size} {coffeeName} - ${price:F2}";
    }

    static string GetSize(int orderNumber)
    {
        if (orderNumber % 3 == 1)
            return "Small";
        else if (orderNumber % 3 == 2)
            return "Medium";
        else
            return "Large";
    }

    static string GetPerformanceRating(double revenue)
    {
        if (revenue >= 50)
            return "Excellent";
        else if (revenue >= 40)
            return "Very Good";
        else if (revenue >= 30)
            return "Good";
        else if (revenue >= 20)
            return "Fair";
        else
            return "Needs Improvement";
    }
}


