//using System;
//using System.Text;
//class Class2
//{
//    static void Main()
//    {
//        Console.OutputEncoding = Encoding.UTF8;
//        Console.Write("Nhập Chuỗi:");
//        string input = Console.ReadLine();
//        if( input == null)
//        {
//            Console.Write(0);
//            return;
//        }
//        int count = 0;
//        bool inword = false;
//        foreach (char c in input)
//        {
//            if (c != ' ' && !inword)
//            {
//                count++;
//                inword = true;
//            }
//            else if(c == ' ')
//            {
//                inword = false;
//            }
//        }
//        Console.WriteLine("Số Từ:" + count);
//    }
//}
