using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> history = new Stack<string>();
            Stack<string> forward=new Stack<string>();
            int input = 0;
            while (input!=4)
            {
                Console.WriteLine("\n=======================MENU=======================");

                Console.WriteLine("1.Visit a website\n2.Back\n3.Forward\n4.Exit\n");
                Console.Write("Option: ");
                input=int.Parse(Console.ReadLine());
                switch (input)
                {
                    case 1:
                        forward.Clear();
                        Console.Write("Website: ");
                        string website = Console.ReadLine();
                        history.Push(website);
                        Console.WriteLine($"Current website: {history.Peek()}");
                        break;
                    case 2:
                        if (history.Count>1)
                        {
                            forward.Push(history.Pop());
                            Console.WriteLine($"Current website: {history.Peek()}");
                        }
                        else if(history.Count==1)
                        {
                            Console.WriteLine("No previous website.");
                            Console.WriteLine($"Current website: {history.Peek()}");
                        }
                        else
                        {
                            Console.WriteLine("No websites.");
                        }
                            break;
                    case 3:
                        if (forward.Count>0)
                        {
                            history.Push(forward.Pop());
                            Console.WriteLine($"Current website: {history.Peek()}");
                        }
                        else
                        {
                            Console.WriteLine("No forward website.");
                        }
                            break;
                    case 4:
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }

        }
    }
}
