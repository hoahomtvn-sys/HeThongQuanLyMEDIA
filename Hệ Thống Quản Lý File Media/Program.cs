using System;

namespace MediaManager
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("He Thong Quan Ly MEDIA");
                Console.WriteLine("1. Them file vao hang doi");
                Console.WriteLine("2. Xem danh sach hang doi");
                Console.WriteLine("3. Bat đau xu ly (Nen & Chuyen doi)");
                Console.WriteLine("4. Thoat chuong trinh");

                Console.Write("\nChon chuc nang (1-4): ");

                string input = Console.ReadLine();

                // Kiểm tra người nhập có đúng không
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("\n⚠ Vui long nhap so!");
                    Pause();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("\n[Them FILE Vao Hang Đoi]");
                        Pause();
                        break;

                    case 2:
                        Console.WriteLine("\n[Danh Sach Hang Đoi]");
                        Pause();
                        break;

                    case 3:
                        Console.WriteLine("\n[Bat Đau Xu Lu FILE]");
                        Pause();
                        break;

                    case 4:
                        Console.WriteLine("\nĐang thoat chuong trinh...");
                        return;

                    default:
                        Console.WriteLine("\n⚠ Chi duoc nhap tu 1 den 4!");
                        Pause();
                        break;
                }
            }
        }

        // Hàm tạm dừng màn hình
        static void Pause()
        {
            Console.WriteLine("\nNhan phim bat ky để tiep tuc...");
            Console.ReadKey();
        }
    }
}