using System;

namespace Bai3_4
{
    class Program
    {
        // =========================
        // BÀI 1: MÁY TÍNH
        // =========================
        static void Bai1()
        {
            Console.Clear();

            double a, b;
            char op;

            Console.WriteLine("===== BÀI 1: MÁY TÍNH =====");

            Console.Write("Nhập số thứ nhất a: ");
            a = double.Parse(Console.ReadLine());

            Console.Write("Nhập số thứ hai b: ");
            b = double.Parse(Console.ReadLine());

            Console.Write("Nhập phép toán (+, -, *, /, %): ");
            op = char.Parse(Console.ReadLine());

            try
            {
                double ketQua;

                switch (op)
                {
                    case '+':
                        ketQua = a + b;
                        Console.WriteLine($"Kết quả: {ketQua}");
                        break;

                    case '-':
                        ketQua = a - b;
                        Console.WriteLine($"Kết quả: {ketQua}");
                        break;

                    case '*':
                        ketQua = a * b;
                        Console.WriteLine($"Kết quả: {ketQua}");
                        break;

                    case '/':
                        if (b == 0)
                            throw new DivideByZeroException();

                        ketQua = a / b;
                        Console.WriteLine($"Kết quả: {ketQua}");
                        break;

                    case '%':
                        if (b == 0)
                            throw new DivideByZeroException();

                        ketQua = a % b;
                        Console.WriteLine($"Kết quả: {ketQua}");
                        break;

                    default:
                        Console.WriteLine("Lỗi: Phép toán không hợp lệ!");
                        break;
                }
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Lỗi: Không thể chia cho 0!");
            }

            Console.WriteLine("\nNhấn phím bất kỳ để quay lại Menu...");
            Console.ReadKey();
        }


        // =========================
        // BÀI 2: PHƯƠNG TRÌNH BẬC 2
        // =========================
        static void Bai2()
        {
            Console.Clear();

            double a, b, c;

            Console.WriteLine("===== BÀI 2: PHƯƠNG TRÌNH BẬC 2 =====");

            Console.Write("Nhập a: ");
            a = double.Parse(Console.ReadLine());

            Console.Write("Nhập b: ");
            b = double.Parse(Console.ReadLine());

            Console.Write("Nhập c: ");
            c = double.Parse(Console.ReadLine());

            // Trường hợp a = 0
            if (a == 0)
            {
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
                double delta = b * b - 4 * a * c;

                if (delta < 0)
                {
                    Console.WriteLine("Phương trình vô nghiệm.");
                }
                else if (delta == 0)
                {
                    double x = -b / (2 * a);
                    Console.WriteLine($"Phương trình có nghiệm kép x = {x:F2}");
                }
                else
                {
                    double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                    double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                    Console.WriteLine($"x1 = {x1:F2}");
                    Console.WriteLine($"x2 = {x2:F2}");
                }
            }

            Console.WriteLine("\nNhấn phím bất kỳ để quay lại Menu...");
            Console.ReadKey();
        }


        // =========================
        // BÀI 3: NGUYÊN TỐ, HOÀN HẢO, FIBONACCI
        // =========================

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


        static void Bai3()
        {
            Console.Clear();

            int N;

            Console.WriteLine("===== BÀI 3: NGUYÊN TỐ - HOÀN HẢO - FIBONACCI =====");

            Console.Write("Nhập N: ");
            N = int.Parse(Console.ReadLine());

            // Kiểm tra số nguyên tố
            if (IsPrime(N))
                Console.WriteLine($"{N} là Số nguyên tố.");
            else
                Console.WriteLine($"{N} KHÔNG là Số nguyên tố.");

            // Kiểm tra số hoàn hảo
            if (IsPerfectNumber(N))
                Console.WriteLine($"{N} là Số hoàn hảo.");
            else
                Console.WriteLine($"{N} KHÔNG là Số hoàn hảo.");

            // In Fibonacci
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

            Console.WriteLine("\nNhấn phím bất kỳ để quay lại Menu...");
            Console.ReadKey();
        }


        // =========================
        // MAIN - MENU
        // =========================
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            int luaChon;

            do
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("       MENU BÀI TẬP 3");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Chạy Bài tập 1 (Calculator)");
                Console.WriteLine("2. Chạy Bài tập 2 (Phương trình bậc 2)");
                Console.WriteLine("3. Chạy Bài tập 3 (Số nguyên tố & Fibonacci)");
                Console.WriteLine("0. Thoát chương trình");
                Console.WriteLine("==================================");

                Console.Write("Nhập lựa chọn: ");
                luaChon = int.Parse(Console.ReadLine());

                switch (luaChon)
                {
                    case 1:
                        Bai1();
                        break;

                    case 2:
                        Bai2();
                        break;

                    case 3:
                        Bai3();
                        break;

                    case 0:
                        Console.WriteLine("Đã thoát chương trình.");
                        break;

                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        Console.ReadKey();
                        break;
                }

            } while (luaChon != 0);
        }
    }
}