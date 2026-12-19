using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StackQueue12nomer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Въведете математически израз: ");
            string izraz = Console.ReadLine();
            Stack<char> skobi = new Stack<char>();
            foreach (char c in izraz)
            {
                switch (c)
                {
                    case '(':
                        skobi.Push(c);
                        break;
                    case ')':
                        if (skobi.Count == 0 || skobi.Pop() != '(')
                        {
                            Console.WriteLine("Неправилно");
                            return;
                        }
                        break;
                    case '[':
                        skobi.Push(c);
                        break;
                    case ']':
                        if (skobi.Count == 0 || skobi.Pop() != '[')
                        {
                            Console.WriteLine("Неправилно");
                            return;
                        }
                        
                        break;
                    case '{':
                        skobi.Push(c);
                        break;
                    case '}':
                        if (skobi.Count == 0 || skobi.Pop() != '{')
                        {
                            Console.WriteLine("Неправилно");
                            return;
                        }
                        
                        break;


                }
                
            }
            if (skobi.Count == 0)
            {
                Console.WriteLine("Правилно");
            }
            else
            {
                Console.WriteLine("Неправилно");
            }


        }
    }
}
