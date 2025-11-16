using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.Models.ITI
{
    internal class Course_Instructor
    {
        public int Course_id {  get; set; }

        public int Instructor_id {  get; set; }

        public int Evalution {  get; set; }
    }
}
