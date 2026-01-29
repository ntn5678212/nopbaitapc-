using System;
class program
{
    static void Main()
    {
        Console.WriteLine("NGo Thanh Nguyen-2415053122330");
        int n;
        int[] arr = null;
        Console.Write("nhap so phan tu n:");
        n=int.Parse(Console.ReadLine());
        if( n<=0 )
        {
            Console.WriteLine("so phan tu khong hop le");
            return;
        }
        arr=new int[n];
        for(int i=0;i<n;i++)
        {
            Console.Write($"arr[{i}] = ");
            arr[i] = int.Parse(Console.ReadLine());
        }

        if (arr == null)
        {
            Console.WriteLine("Mang chua duoc khoi tao");
        }
        else
        {
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                sum += arr[i];
            }
            Console.WriteLine("Tong cac phan tu = " + sum);
        }
    }
}