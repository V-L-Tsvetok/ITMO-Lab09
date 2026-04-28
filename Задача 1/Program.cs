using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задача_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Вас приветствует калькулятор!");
            int x = 0;
            int y = 0;
            try
            {
                Console.Write("Введите целое число x = ");
                x = Convert.ToInt32(Console.ReadLine());
                Console.Write("Введите целое число y = ");
                y = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Вырианты операций:");
                Console.WriteLine("1 - сложение");
                Console.WriteLine("2 - вычитание");
                Console.WriteLine("3 - произведение");
                Console.WriteLine("4 - частное");
                Console.Write("Выберите код операции: ");
                int cod = Convert.ToInt32(Console.ReadLine());
                double otvet = 0;
                if (1<= cod && cod <= 4)
                {
                    switch (cod)
                    {
                        case 1:
                            otvet = x + y;
                            Console.WriteLine("Итого: {0:.00}", otvet);
                            break;
                        case 2:
                            otvet = x - y;
                            Console.WriteLine("Итого: {0:.00}", otvet);
                            break;
                        case 3:
                            otvet = x * y;
                            Console.WriteLine("Итого: {0:.00}", otvet);
                            break;
                        case 4:
                            if (y != 0)
                            {
                                otvet = 1.0 * x / y;
                                Console.WriteLine("Итого: {0:.00}", otvet);
                            }
                            else
                            {
                                try
                                {
                                    otvet = x / y;
                                    Console.WriteLine("Итого: {0:.00}", otvet);
                                }
                                catch (DivideByZeroException ex)
                                {
                                    Console.WriteLine(ex.Message);
                                }
                            }
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка. Введите код операции от 1 до 4");
                }
            }
            catch (FormatException ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.ReadKey();
        }
    }
}
