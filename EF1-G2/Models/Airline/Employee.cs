using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.Models.Airline
{
    [Table("EmployeeTable")]
    internal class Employee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column(name: "EmployeeName", TypeName = "varchar")]
        [MaxLength(500)]
        [MinLength(3)]
        public string Name { get; set; }

        [Required]
        [MaxLength(500)]
        [MinLength(3)]
        public int Address { get; set; }

        [MaxLength(4)]
        public string Gender { get; set; }


        public int Position { get; set; }

        [StringLength(4, MinimumLength = 0, ErrorMessage = "Phone number must be between 7 and 10 digits.")]
        public int BdYear { get; set; }

        [Range(1,12)]
        public int BdMonth { get; set; }

        [Range(1,31)]
        public int bdDay { get; set; }

        public int Al_id { get; set; }
    }
}
