
using System;

class Program
{
    static void Main()
    {
        // 1.1 - First C# application
        Console.WriteLine("================================");
        Console.WriteLine("       CAFE CHECKOUT");
        Console.WriteLine("================================");
        Console.WriteLine("Welcome to our Cafe!");

        // 1.2 - Menu and prices
        string[] itemNames = { "Tea", "Coffee", "Sandwich" };
        string[] itemCodes = { "T", "C", "S" };

        decimal[] prices = { 30m, 50m, 80m };

        Console.WriteLine("\nMENU");
        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine(itemCodes[i] + " - " +
                itemNames[i] + " : Rs. " + prices[i]);
        }

        // 1.3 - Customer name and arrays
        Console.Write("\nEnter customer name: ");
        string customerName = Console.ReadLine() ?? "";

        customerName = customerName.Trim();

        Console.WriteLine("\nHello, " + customerName + "!");

        // 1.4 - Value type and reference type
        Console.WriteLine("\n--- Value and Reference Types ---");

        int quantity = 2;
        int copiedQuantity = quantity;

        copiedQuantity = 5;

        Console.WriteLine("Original quantity: " + quantity);
        Console.WriteLine("Copied quantity: " + copiedQuantity);

        decimal[] copiedPrices = prices;

        decimal originalTeaPrice = prices[0];

        copiedPrices[0] = 35m;

        Console.WriteLine("Original tea price after changing copy: "
            + prices[0]);

        // Restore original price
        prices[0] = originalTeaPrice;

        Console.WriteLine("Restored tea price: " + prices[0]);

        // Array to store ordered quantities
        int[] orderQuantities = new int[itemNames.Length];

        // 1.7 - Build the order using do-while
        string continueOrder = "Y";

        do
        {
            Console.Write("\nEnter item code (T/C/S): ");
            string itemCode = Console.ReadLine() ?? "";

            itemCode = itemCode.Trim().ToUpper();

            // 1.5 - Choose an item using switch
            int selectedIndex = -1;
            decimal selectedPrice = 0m;
            bool isValid = true;

            switch (itemCode)
            {
                case "T":
                    selectedIndex = 0;
                    selectedPrice = prices[0];
                    break;

                case "C":
                    selectedIndex = 1;
                    selectedPrice = prices[1];
                    break;

                case "S":
                    selectedIndex = 2;
                    selectedPrice = prices[2];
                    break;

                default:
                    isValid = false;
                    break;
            }

            if (!isValid)
            {
                Console.WriteLine("Invalid item code! Please try again.");
                continue;
            }

            // 1.6 - Quantity validation and conversion
            int enteredQuantity = 0;
            bool validQuantity = false;

            while (!validQuantity)
            {
                Console.Write("Enter quantity (1 to 10): ");

                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out enteredQuantity)
                    && enteredQuantity >= 1
                    && enteredQuantity <= 10)
                {
                    validQuantity = true;
                }
                else
                {
                    Console.WriteLine(
                        "Invalid quantity! Enter a number from 1 to 10.");
                }
            }

            // Multiply quantity by price
            decimal itemTotal = selectedPrice * enteredQuantity;

            // Store quantity in the array
            orderQuantities[selectedIndex] += enteredQuantity;

            Console.WriteLine("Added: " + itemNames[selectedIndex]);
            Console.WriteLine("Item total: Rs. " + itemTotal);

            Console.Write("\nDo you want to add another item? (Y/N): ");
            continueOrder = (Console.ReadLine() ?? "").Trim().ToUpper();

        } while (continueOrder == "Y");

        // 1.6 - Explicit conversion
        decimal exampleValue = 2.9m;
        int convertedValue = (int)exampleValue;

        Console.WriteLine("\nExample of explicit conversion: "
            + convertedValue);

        // 1.7 - Calculate total using foreach
       int totalUnits = 0;
decimal subtotal = 0m;
int index = 0;

foreach (int orderedQuantity in orderQuantities)
{
    totalUnits += orderedQuantity;
    subtotal += orderedQuantity * prices[index];
    index++;
}

        // 1.8 - Apply discount only once
        decimal discount = 0m;

        if (subtotal >= 200m)
        {
            discount = subtotal * 0.10m;
        }

        decimal finalAmount = subtotal - discount;

        // Print final receipt
        Console.WriteLine("\n================================");
        Console.WriteLine("          CAFE RECEIPT");
        Console.WriteLine("================================");

        Console.WriteLine("Customer: " + customerName);

        Console.WriteLine("--------------------------------");

        for (int i = 0; i < itemNames.Length; i++)
        {
            if (orderQuantities[i] > 0)
            {
                decimal itemAmount =
                    orderQuantities[i] * prices[i];

                Console.WriteLine(
                    itemNames[i] + " x " + orderQuantities[i]
                    + " = Rs. " + itemAmount);
            }
        }

        Console.WriteLine("--------------------------------");
        Console.WriteLine("Total items: " + totalUnits);
        Console.WriteLine("Subtotal: Rs. " + subtotal);
        Console.WriteLine("Discount: Rs. " + discount);
        Console.WriteLine("--------------------------------");
        Console.WriteLine("Final Amount: Rs. " + finalAmount);
        Console.WriteLine("================================");
        Console.WriteLine("       Thank you! Visit Again.");
        Console.WriteLine("================================");
    }
}
