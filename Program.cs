using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Write("Nhập Họ Tên:");
        string input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            Console.WriteLine("Lỗi! Chuỗi rỗng hoặc null!");
            return;
        }

        input = input.Trim();
        string[] parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < parts.Length; i++)
        {
            string word = parts[i].ToLower();
            parts[i] = char.ToUpper(word[0]) + word.Substring(1);
        }

        string result = string.Join(" ", parts);
        Console.WriteLine("Chuẩn hóa: " + result);
    }
}
