using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Ngo Thanh Nguyen-2415053122330 ");
        Console.Write("Nhap ho ten: ");
        string hoTen = Console.ReadLine();

        string[] arr = null;

        if (hoTen != null)
        {
            arr = hoTen.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        }

        if (arr != null)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.WriteLine(arr[i]);
            }
        }
    }
}
