using System;
using System.Globalization;

//Receipt Class
public class Receipt1
{
    
    public string CustomerName
    {
        get; set;
    }

    public decimal ServicePrice
    {
        get; set;
    }

    public decimal Quantity
    {
        get; set;
    }

    public decimal DiscountPercentage
    {
        get; set;
    }

    public decimal TaxPercentage
    {
        get; set;
    }

    //Class Object Constructor
    public Receipt1(string cName, decimal sPrice, decimal qty, decimal discount, decimal tax)
    {
        CustomerName = cName;
        ServicePrice = sPrice;
        Quantity = qty;
        DiscountPercentage = discount;
        TaxPercentage = tax;
    }
    
    //SubTotal Method
    public decimal CalculateSubtotal()
    {
        return ServicePrice*Quantity;
    }

    //DiscountAmount Method
    public decimal CalculateDiscountAmount()
    {
        return CalculateSubtotal()*(DiscountPercentage/100);
    }

    //Tax Amount Percentage
    public decimal CalculateTaxAmount()
    {
        return (CalculateSubtotal() - CalculateDiscountAmount())*(TaxPercentage/100);
    }

    //Total Calculation Method
    public decimal CalculateTotal()
    { 
        return (CalculateSubtotal() - CalculateDiscountAmount() + CalculateTaxAmount());
    }

    public void Print()
    {
        Console.WriteLine("\nReceipt Total: ");
        Console.WriteLine($"Customer: {CustomerName}");
        Console.WriteLine($"SubTotal: {CalculateSubtotal():C2}");
        Console.WriteLine($"Discount: {CalculateDiscountAmount():C2}");
        Console.WriteLine($"Tax: {CalculateTaxAmount():C2}");
        Console.WriteLine($"Total: {CalculateTotal():C2}");
    }
}

public class ProgramCode
{
    
    public static void Main(string[] args)
    {
        //Importing US sign
        CultureInfo.CurrentCulture = new CultureInfo("en-US");

        Console.WriteLine("Receipt Information:");

        Console.Write("Customer Name: ");
        string customer = (Console.ReadLine() ?? "").Trim();

        //String Validation
        while (string.IsNullOrWhiteSpace(customer))
        {
            Console.Write("Enter a valid customer name: ");

            customer = (Console.ReadLine() ?? "").Trim();
        }

        Console.Write("Service Price: $");
        decimal servicePrice;

        while (!decimal.TryParse(Console.ReadLine(), out servicePrice) || servicePrice <= 0)
        {
            Console.Write("Enter a valid price: *Value Must be Greater than 0*");
        }

        Console.Write("Quantity: ");
        decimal quantity;

        while (!decimal.TryParse(Console.ReadLine(), out quantity) || quantity <= 0)
        {
            Console.WriteLine("Enter a valid quantity: *Value must be greater than 0* ");
        }


        Console.Write("Discount: (%) ");
        decimal discount;

        while(!decimal.TryParse(Console.ReadLine(), out discount) || discount < 0)
        {
            Console.WriteLine("Enter a valid discount amount: (%) *Discount Value cant be negative*");
        }

        Console.Write("Tax: (%) ");
        decimal tax;

        while(!decimal.TryParse(Console.ReadLine(), out tax) || tax < 0)
        {
            Console.WriteLine("Enter a valid tax amount: (%) *Tax Value cant be negative*");
        }

        //Create object instance with values.
        Receipt1 storeReceipt = new Receipt1(customer, servicePrice, quantity, discount, tax);

        storeReceipt.Print(); //Print Receipt



    }
}