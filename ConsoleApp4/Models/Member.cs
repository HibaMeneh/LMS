using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ConsoleApp4.Models
{
    internal class Member: AbstractPerson
    {
        public Member(int id, string name) : base(id, name) { }

        public override void DisplayInfo()
        {
            Console.WriteLine($"Member ID: {Id}, Name: {Name}");
        }

    }
}
