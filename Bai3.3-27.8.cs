using System;

namespace Bai3_3
{
    class Program
    {
        // Hàm kiểm tra số nguyên tố
        static bool IsPrime(int n)
        {
            if (n < 2)
                return false;

            for (int i = 2; i <= Math.Sqrt(n); i++)
            {
                if (n % i == 0)
                    return false;
            }

            return true;
        }

        // Hàm kiểm tra số hoàn hảo
        static bool IsPerfectNumber(int n)
        {
            if (n <= 1)
                return false;

            int sum = 1;

            for (int i = 2; i <= n / 2; i++)
            {
                if (n % i == 0)
                {
                    sum += i;
                }
            }

            return sum == n;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int N;

            // Nhập N
            Console.Write("Nhập N: ");
            N = int.Parse(Console.ReadLine());

            // Kiểm tra N có phải số nguyên tố không
            if (IsPrime(N))
                Console.WriteLine($"{N} là Số nguyên tố.");
            else
                Console.WriteLine($"{N} KHÔNG là Số nguyên tố.");

            // Kiểm tra N có phải số hoàn hảo không
            if (IsPerfectNumber(N))
                Console.WriteLine($"{N} là Số hoàn hảo.");
            else
                Console.WriteLine($"{N} KHÔNG là Số hoàn hảo.");

            // In N số Fibonacci đầu tiên
            Console.Write($"Dãy Fibonacci {N} số: ");

            int a = 0;
            int b = 1;

            for (int i = 0; i < N; i++)
            {
                Console.Write(a);

                if (i < N - 1)
                    Console.Write(", ");

                int temp = a + b;
                a = b;
                b = temp;
            }

            Console.WriteLine();

            Console.WriteLine("\nNhấn phím bất kỳ để kết thúc...");
            Console.ReadKey();
        }
    }
}