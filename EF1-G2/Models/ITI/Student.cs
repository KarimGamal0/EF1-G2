using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.Models.ITI
{
    internal class Student
    {
        public int Id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; } 

        public int Age {  get; set; }

        public string Address { get; set; }

        public int Dep_id { get; set; }
    }
}
