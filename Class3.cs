//using System;
//using System.Text;

//class Program
//{
//    static void Main()
//    {
//        Console.OutputEncoding = Encoding.UTF8;
//        Console.Write("Nhập chuỗi: ");
//        string input = Console.ReadLine();
//        if (input == null)
//        {
//            Console.WriteLine("Không đối xứng");
//            return;
//        }
//        string s = "";
//        foreach (char c in input)
//        {
//            if (c != ' ')
//                s += c;
//        }
//        bool isPalindrome = true;
//        for (int i = 0, j = s.Length - 1; i < j; i++, j--)
//        {
//            if (s[i] != s[j])
//            {
//                isPalindrome = false;
//                break;
//            }
//        }
//        Console.WriteLine(isPalindrome ? "Đối xứng" : "Không đối xứng");
//    }
//}
