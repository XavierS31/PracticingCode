using System;
using System.Globalization;

public class Practice
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Matrix Size Column:");
        int? mRow = int.TryParse(Console.ReadLine(), out int col) ? col : null;
        int? mCol = int.TryParse(Console.ReadLine(), out int row) ? row : null;


        Console.WriteLine($"Our Matrix has {mRow} Rows and {mCol} Columns.");

        int numMat = ReadNullableInt("How many numbers of Matrix you want:");

        Console.WriteLine(numMat);
    }
}
