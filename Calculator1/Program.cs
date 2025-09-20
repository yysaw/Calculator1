using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calc
{
    class Program
    {
        static void Main(string[] args)
        {
        double fv, tv;
            string WW;

            Console.WriteLine("Введите первое числовое значение: ");
            fv = Double.Parse(Console.ReadLine());
            Console.WriteLine("Введите второе числовое значение: ");
            tv = Double.Parse(Console.ReadLine());
            Console.WriteLine("Выбирите тип операции: ( I + I - I * I / I");
            WW = Console.ReadLine();

            switch (WW)
            {
                case "+":
                    Console.WriteLine(fv+tv);
                    break;
                case "-":
                    Console.WriteLine(fv-tv);
                    break;
                case "*":
                    Console.WriteLine(fv*tv);
                    break;
                case "/":
                    if (fv == 0)
                        Console.WriteLine(0);
                    else if (tv == 0)
                        Console.WriteLine("Ошибка!");
                    else
                        Console.WriteLine(fv / tv);
                        break;
                    
                    

                        default:
                    Console.WriteLine("Неизвестная операция!");
                    break;



            }







        }
    }
}


