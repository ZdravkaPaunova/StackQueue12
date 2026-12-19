using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace zad8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<string> normalRequests = new Queue<string>();
            Stack<string> urgentRequests = new Stack<string>();
            int choice = 0;
            while (choice!=4)
            {
                Console.WriteLine("\n======================MENU======================\n1.Добавяне на обикновена заявка\n2.Добавяне на спешна заявка\n3.Обслужване нa заявка\n4.Изход\n");
                Console.Write("Опция: ");
                choice=int.Parse(Console.ReadLine());
                string request = "";
                switch (choice)
                {
                    case 1:
                        Console.Write("Заявка: ");
                        request=Console.ReadLine();
                        normalRequests.Enqueue(request);
                        Console.WriteLine($"Добавена към обикновените заявки следната заявка: {request}");
                        break;
                    case 2:
                        Console.Write("Заявка: ");
                        request=Console.ReadLine();
                        urgentRequests.Push(request);
                        Console.WriteLine($"Добавена към спешни заявки следната заявка: {request}");
                        break;
                    case 3:
                        if (urgentRequests.Count>0)
                        {
                            Console.WriteLine($"Обслужена спешна заявка: {urgentRequests.Pop()}");
                        }
                        else if(normalRequests.Count>0)
                        {
                            Console.WriteLine($"Обслужена обикновена заявка: {normalRequests.Dequeue()}");
                        }
                        else
                        {
                            Console.WriteLine("Няма заявки.");
                        }
                            break;
                    case 4:
                        return;
                    default:
                        Console.WriteLine("Няма такава опция.");
                        break;
                }
            }

        }
    }
}
