//Two Sum in C
using System;
using System.Runtime.InteropServices.Marshalling;

public class TwoSum
{
    public static void Main (string[] args)
    {
        //Take ArraySize
        Console.WriteLine("Enter ArraySize:");
        int? arraySize = int.TryParse(Console.ReadLine(), out int aSize) ? aSize : null;

        //Checking arraySize is not Nullable
        while (arraySize <= 0)
        {
            Console.WriteLine($"Array Size is{arraySize}");
            arraySize = int.TryParse(Console.ReadLine(), out int aSize1) ? aSize1 : null;
        }


        int arraySz = arraySize.Value;

        //array declaration
        int [] array = new int[arraySz];

        Console.WriteLine("Enter Array values:");

        //Populating array
        for (int i = 0; i < arraySz; i++)
        {
            Console.WriteLine($"Enter Array Value #{i+1}");
            array[i] = int.TryParse(Console.ReadLine(), out int a) ? a : 0;

        }

        Console.WriteLine("Your array elements is:");

        //Displaying Array
        for (int j = 0; j < arraySz; j++)
        {
            
            Console.Write(array[j]); //array input
            Console.Write(" "); //WhiteLine

        }

        

        
        
    }


    
}