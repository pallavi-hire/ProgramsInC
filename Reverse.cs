using System;

class Reverse
{
    //static void Main()
    //{
    //    string str, reverse = "";

    //    Console.Write("Enter a string: ");
    //    str = Console.ReadLine();

    //    for (int i = str.Length - 1; i >= 0; i--)
    //    {
    //        reverse = reverse + str[i];
    //    }

    //    Console.WriteLine("Reversed string: " + reverse);
    //}

    static void Main()
    {
        int n, rev = 0, rem;

        Console.Write("Enter a number: ");
        n = int.Parse(Console.ReadLine());

        while (n != 0)
        {
            rem = n % 10;
            rev = rev * 10 + rem;
            n = n / 10;
        }

        Console.WriteLine("Reversed number = " + rev);
    }
}


/*
 using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter a string: ");
        string str = Console.ReadLine();

        char[] ch = str.ToCharArray();
        Array.Reverse(ch);

        Console.WriteLine("Reversed string: " + new string(ch));
    }
}

 
 */