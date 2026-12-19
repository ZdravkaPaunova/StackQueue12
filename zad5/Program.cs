using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Queue<Document> documents = new Queue<Document>();
            Document d1 = new Document("Report.docx", 5);
            documents.Enqueue(d1);
            Document d2 = new Document("Homework.pdf", 3);
            documents.Enqueue(d2);
            Document d3 = new Document("Project.docx", 10);
            documents.Enqueue(d3);
            
            while(documents.Count > 0) 
            {
                int sumOfAllPages = 0;
                Console.WriteLine($"Документ за печат: {documents.Dequeue().Name}");
                if(documents.Count>0) Console.WriteLine($"Следващ документ: {documents.Peek().Name}");
                Console.WriteLine($"Чакащи документи: ");
                foreach (Document doc in documents)
                {
                    Console.WriteLine(doc.Name);
                    sumOfAllPages+=doc.Pages;
                }
              
                Console.WriteLine($"Чакащи страници: {sumOfAllPages}");
            }
        }
    }
}
