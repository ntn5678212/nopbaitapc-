using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ngo Thanh Nguyen-2415053122330");
        string[] arr = { "Nguyen", null, "Thanh", "", "IT", " " };

        int count = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            if (!string.IsNullOrEmpty(arr[i]))
            {
                count++;
            }
        }

        Console.WriteLine("So chuoi khac null va khac rong = " + count);
    }
}