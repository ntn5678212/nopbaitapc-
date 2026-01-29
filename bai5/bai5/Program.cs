using System;

class Program
{
    static void Main()
    {
        int n;
        int[] arr = null;
        Console.WriteLine("NGo Thanh Nguyen-2415053122330");
        Console.Write("Nhap so phan tu n: ");
        n = int.Parse(Console.ReadLine());

        if (n <= 0)
        {
            Console.WriteLine("Khong xu ly");
            return;
        }

        arr = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"arr[{i}] = ");
            arr[i] = int.Parse(Console.ReadLine());
        }

        if (arr == null || arr.Length == 0)
        {
            Console.WriteLine("Khong xu ly");
        }
        else
        {
            int max = arr[0];

            for (int i = 1; i < arr.Length; i++)
            {
                if (arr[i] > max)
                {
                    max = arr[i];
                }
            }

            Console.WriteLine("Gia tri lon nhat trong mang = " + max);
        }
    }
}

