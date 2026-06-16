using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ArrayListEX1
{
    internal class ArrayLists
    {
        static void Main(string[] args)
        {
            ArrayList ar = new ArrayList();
            ar.Add("gold");
            ar.Add("silver");
            ar.Add("Bronze");
            ar.Add("Titanium");
            ar.Add("Copper");
            Console.WriteLine("Total no.of metals");
            foreach (string s in ar)
            {
                Console.WriteLine(s);
            }
            ar.Insert(1, "Iridium");
            Console.WriteLine("No.of metals after inserting");
            foreach (string s in ar)
            {
                Console.WriteLine(s);
            }
            ar.Remove("Bronze");
            Console.WriteLine("No.of metals after Removing");
            foreach (string s in ar)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("Total no.of metals");
            foreach (string s in ar)
            {
                Console.WriteLine(s);
            }
        }
    }
}