using System;

public class ServiceReceipt
{
    // Immutable properties
    public int Id { get; }

    public string CustomerName { get; }

    public decimal ServicePrice { get; }

    public int Quantity { get; }

    public decimal DiscountPercentage { get; }

    public decimal TaxPercentage { get; }

    public DateTime CreatedAt { get; } = DateTime.UtcNow;


    // Computed properties
    public decimal Subtotal =>
        Math.Round(ServicePrice * Quantity, 2,
            MidpointRounding.AwayFromZero);

    public decimal DiscountAmount =>
        Math.Round(Subtotal * (DiscountPercentage / 100m), 2,
            MidpointRounding.AwayFromZero);

    public decimal TaxableAmount =>
        Subtotal - DiscountAmount;

    public decimal TaxAmount =>
        Math.Round(TaxableAmount * (TaxPercentage / 100m), 2,
            MidpointRounding.AwayFromZero);

    public decimal Total =>
        TaxableAmount + TaxAmount;


    // Constructor
    public ServiceReceipt(
        int id,
        string customerName,
        decimal servicePrice,
        int quantity,
        decimal discountPercentage,
        decimal taxPercentage)
    {
        // ID validation
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(id),
                "Receipt ID must be greater than zero."
            );
        }

        // Customer name validation
        if (string.IsNullOrWhiteSpace(customerName))
        {
            throw new ArgumentException(
                "Customer name cannot be empty.",
                nameof(customerName)
            );
        }

        // Service price validation
        if (servicePrice <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(servicePrice),
                "Service price must be greater than zero."
            );
        }

        // Quantity validation
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero."
            );
        }

        // Discount validation
        if (discountPercentage is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(discountPercentage),
                "Discount must be between 0 and 100."
            );
        }

        // Tax validation
        if (taxPercentage is < 0 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(taxPercentage),
                "Tax must be between 0 and 100."
            );
        }

        // Property initialization
        Id = id;
        CustomerName = customerName.Trim();
        ServicePrice = servicePrice;
        Quantity = quantity;
        DiscountPercentage = discountPercentage;
        TaxPercentage = taxPercentage;
    }
}