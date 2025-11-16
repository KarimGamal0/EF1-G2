using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.Models.Airline
{
    [Table("EmpQualification")]
    internal class Emp_Qualifications
    {
        [Key]
        public int Emp_id { get; set; }

        [Required]
        [Column(name: "Qualification", TypeName = "varchar")]
        [MaxLength(100)]
        [MinLength(20)]
        public string Qualification { get; set; }
    }
}
