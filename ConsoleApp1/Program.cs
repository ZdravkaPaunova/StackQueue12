using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the count of tickets: ");
            int tickets=int.Parse(Console.ReadLine());
            Queue<string> queue=new Queue<string>();
            string input="";
            Console.WriteLine("Enter names or 'end' to exit: ");
            while (input.ToLower()!="end")
            {
                
                Console.Write("Added: ");
                input = Console.ReadLine();
                if(input.ToLower()!="end") queue.Enqueue(input);
            }
            while(queue.Count>0)
            {
                if (tickets>0)
                {
                    Console.WriteLine($"Served: {queue.Dequeue()}");
                    tickets--;
                    Console.WriteLine($"Remaining tickets: {tickets}");
                    if(queue.Count>0) Console.WriteLine($"Next: {queue.Peek()}");
                    if (queue.Count>0) Console.WriteLine($"People waiting in the queue: {queue.Count}");
                    else Console.WriteLine("The queue is empty.");

                }
                else
                {
                    Console.WriteLine("No tickets left.");
                    return;
                }
            }
        }
    }
}
