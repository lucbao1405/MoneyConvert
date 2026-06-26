using System;

namespace MoneyConvert
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Nhap so tien can chuyen doi Usd sang Vnd: ");
            double usd = Convert.ToDouble(Console.ReadLine());
            double vnd = usd * 26000; // Example exchange rate
            Console.WriteLine($"{usd} USD bang {vnd} VND.");
        }
    }
}