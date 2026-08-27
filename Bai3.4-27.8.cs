using System;

namespace BaiTap3_2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            double a, b, c;

            // Nhập 3 hệ số
            Console.Write("Nhập a: ");
            a = double.Parse(Console.ReadLine());

            Console.Write("Nhập b: ");
            b = double.Parse(Console.ReadLine());

            Console.Write("Nhập c: ");
            c = double.Parse(Console.ReadLine());

            // Trường hợp a = 0
            if (a == 0)
            {
                // Phương trình trở thành bx + c = 0
                if (b == 0)
                {
                    if (c == 0)
                    {
                        Console.WriteLine("Phương trình có vô số nghiệm.");
                    }
                    else
                    {
                        Console.WriteLine("Phương trình vô nghiệm.");
                    }
                }
                else
                {
                    double x = -c / b;
                    Console.WriteLine($"Phương trình có nghiệm x = {x:F2}");
                }
            }
            else
            {
                // Tính delta
                double delta = b * b - 4 * a * c;

                Console.WriteLine($"Delta = {delta}");

                if (delta < 0)
                {
                    // Delta < 0
                    Console.WriteLine("Phương trình vô nghiệm.");
                }
                else if (delta == 0)
                {
                    // Delta = 0
                    double x = -b / (2 * a);
                    Console.WriteLine($"Phương trình có nghiệm kép x = {x:F2}");
                }
                else
                {
                    // Delta > 0
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                    Console.WriteLine($"Phương trình có 2 nghiệm:");
                    Console.WriteLine($"x1 = {x1:F2}");
                    Console.WriteLine($"x2 = {x2:F2}");
                }
            }

            Console.WriteLine("\nNhấn phím bất kỳ để kết thúc...");
            Console.ReadKey();
        }
    }
}