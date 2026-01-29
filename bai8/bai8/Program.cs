using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ngo Thanh Nguyen-2415053122330");
        Console.Write("Nhap cau: ");
        string s = Console.ReadLine();

        if (s == null)
            return;

        string[] arr = s.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (arr.Length == 0)
            return;

        string longest = arr[0];

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i].Length > longest.Length)
            {
                longest = arr[i];
            }
        }

        Console.WriteLine("Tu dai nhat: " + longest);
    }
}

