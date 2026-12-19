using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad5
{
    internal class Document
    {
        public Document(string name, int pages)
        {
            this.Name=name;
            this.Pages=pages;
        }
        public string Name { get; set; }
        public int Pages { get; set; }
    }
}
