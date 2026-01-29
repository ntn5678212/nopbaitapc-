using System;

class Program
{
    static void Main()
    {
        int n;
        int[] arr = null;
        Console.WriteLine("Ngo Thanh Nguyen-2415053122330");
        Console.Write("Nhap so phan tu n: ");
        n = int.Parse(Console.ReadLine());

        if (n > 0)
        {
            arr = new int[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write($"arr[{i}] = ");
                arr[i] = int.Parse(Console.ReadLine());
            }
        }

        int count = 0;

        if (arr != null)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] % 2 == 0)
                {
                    count++;
                }
            }
        }

        Console.WriteLine("So phan tu chan = " + count);
    }
}
