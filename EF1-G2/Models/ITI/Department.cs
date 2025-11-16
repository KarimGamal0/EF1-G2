using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.Models.ITI
{
    internal class Department
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public DateOnly HiringDate {  get; set; }

        public int Ins_id { get ; set; }
    }
}
