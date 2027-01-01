using System;
using System.Globalization;

public class Receipt
{
    public static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = new CultureInfo("en-US");

        Console.WriteLine("Receipt Menu:");

        // Customer information
        Console.Write("Customer: ");

        string customer = (Console.ReadLine() ?? "").Trim();

        while (string.IsNullOrWhiteSpace(customer))
        {
            Console.Write("Enter a valid customer name: ");

            customer = (Console.ReadLine() ?? "").Trim();
        }

        // Service price
        Console.Write("Service Price: $");

        decimal servicePrice;

        while (!decimal.TryParse(
                   Console.ReadLine(), out servicePrice)
               || servicePrice <= 0)
        {
            Console.Write("Enter a valid price: $");
        }

        // Quantity
        Console.Write("Quantity: ");

        int quantity;

        while (!int.TryParse(
                   Console.ReadLine(), out quantity)
               || quantity <= 0)
        {
            Console.Write("Enter a positive quantity: ");
        }

        // Discount
        Console.Write("Discount (%): ");

        decimal discountPercentage;

        while (!decimal.TryParse(
                   Console.ReadLine(), out discountPercentage)
               || discountPercentage < 0
               || discountPercentage > 100)
        {
            Console.Write("Enter a discount between 0 and 100: ");
        }

        // Tax
        Console.Write("Tax (%): ");

        decimal taxPercentage;

        while (!decimal.TryParse(
                   Console.ReadLine(), out taxPercentage)
               || taxPercentage < 0
               || taxPercentage > 100)
        {
            Console.Write("Enter a tax between 0 and 100: ");
        }

        // Calculations
        decimal subtotal = CalculateSubtotal(
            servicePrice, quantity
        );

        decimal discountAmount = subtotal
            * (discountPercentage / 100m);

        decimal taxableAmount = subtotal - discountAmount;

        decimal taxAmount = taxableAmount
            * (taxPercentage / 100m);

        decimal total = CalculateTotal(
            subtotal, discountAmount, taxAmount
        );

        // Receipt
        Console.WriteLine("\nReceipt Total:");

        Console.WriteLine($"Customer: {customer}");
        Console.WriteLine($"Subtotal: {subtotal:C2}");
        Console.WriteLine($"Discount: {discountAmount:C2}");
        Console.WriteLine($"Tax: {taxAmount:C2}");
        Console.WriteLine($"Total: {total:C2}");
    }

    public static decimal CalculateSubtotal(
        decimal servicePrice,
        int quantity)
    {
        return servicePrice * quantity;
    }

    public static decimal CalculateTotal(
        decimal subtotal,
        decimal discountAmount,
        decimal taxAmount)
    {
        return subtotal - discountAmount + taxAmount;
    }
}