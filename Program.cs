//**************************************************************************
//* Практическая работа № 11                                               *
//* Выполнил: Складаный А.А., группа 2ИСПд                                 *
//* Задание:  Основные структуры языка : символы и строки                  *
//**************************************************************************
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace работа_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string answer;
            try
            {
                do
                {

                    Console.BackgroundColor = ConsoleColor.DarkGray;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.Clear();
                    Console.WriteLine("Доброго времени суток!" +
                        "\nВведите пожалуйста текст, а приложение скажет является ли он палиндромом." +
                        "\n\tПалиндром - читается ли набор символов слева направо также как и справа налево.");
                    string line = Console.ReadLine();
                    string text = line.ToLower().Replace(" ", ""); ;
                    bool answ = true;
                    if (String.IsNullOrWhiteSpace(line) == true)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write("Вы ничего не ввели.");
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.ReadKey();
                    }

                    else
                    {
                        for (int i = 0; i < text.Length; i++)
                        {
                            if (text[i] != text[text.Length - 1 - i])
                            {
                                answ = false;
                                break;
                            }
                        }
                        if (answ)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("Введеная строка является палиндромом.");
                            Console.ForegroundColor = ConsoleColor.Black;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.DarkRed;
                            Console.WriteLine("Введеная строка не является палиндромом.\n");
                            Console.ForegroundColor = ConsoleColor.Black;
                        }
                    }
                    Console.WriteLine("Хотите повторить определение строки?\n\n\t\t да/нет");
                    answer = Convert.ToString(Console.ReadLine());
                    Console.Clear();

                }
                while (answer == "да");
            }
            catch (FormatException fe)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(fe.Message);
                Console.ForegroundColor = ConsoleColor.DarkGray;
            }
            catch (OutOfMemoryException ofe)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ofe.Message);
                Console.ForegroundColor = ConsoleColor.DarkGray;
            }
            catch (Exception e)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(e.Message);
                Console.ForegroundColor = ConsoleColor.Black;
            }
        }
    }
}
