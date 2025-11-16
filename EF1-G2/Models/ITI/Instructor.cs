using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.Models.ITI
{
    internal class Instructor
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Address { get;set; }

        public int Bouns { get; set; }

        public decimal Salary { get; set; }

        public double HourRate {  get; set; }

        public int Dep_id {  get; set; }
    }
}
