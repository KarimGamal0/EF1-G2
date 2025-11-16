using EF1_G2.Models.Airline;
using EF1_G2.Models.ITI;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.DatabaseContext
{
    internal class ITIDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=ITI;Trusted_Connection=true;TrustServerCertificate=True");
        }

        #region ITI  TABLES
        public DbSet<Student> Students { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Topic> Topics { get; set; }
        //public DbSet<Stud_Course> Studs_course { get; set; }
        //public DbSet<Course_Instructor> Course_Instructors { get; set; }

        #endregion

        

    }
}
