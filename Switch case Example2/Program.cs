using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Switch_case_Example2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter Day number");
            int day = int.Parse(Console.ReadLine());
            Console.WriteLine("==============================");
            Console.WriteLine("Switch case example started");
            switch (day)//base on your value switch case will excute
            {
                case 1:
                    Console.WriteLine("Monday");
                    break;
                case 2:
                    Console.WriteLine("Tuesday");
                    break;
                case 3:
                    Console.WriteLine("Wednesday");
                    break;
                case 4:
                    Console.WriteLine("Thursday");
                    break;
                case 5:
                    Console.WriteLine("Friday");
                    break;
                case 6:
                    Console.WriteLine("Saturday");
                    break;//break is used to exist purpose used.
                case 7:
                    Console.WriteLine("Sunday");
                    break;
            }
            Console.WriteLine("Switch case example ended");
            Console.ReadLine();
        }
    }
}
