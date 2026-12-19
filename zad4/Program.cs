using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<char> letters = new Stack<char>();
            Console.Write("Input: ");
            string word = Console.ReadLine();
            foreach (char c in word)
            {
                letters.Push(c);
            }
            Console.Write("Output: ");
            while(letters.Count > 0) 
            {
                Console.Write(letters.Pop());
            }

        }
    }
}
