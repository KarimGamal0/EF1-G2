using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.Models.Airline
{
    [Table("AirLineTable")]
    internal class Airline
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column(name: "AirlineName", TypeName = "varchar")]
        [MaxLength(20)]
        [MinLength(3)]
        public string Name { get; set; }

        [Required]
        [Column(name: "AirlineAddress", TypeName = "varchar")]
        [MaxLength(100)]
        [MinLength(10)]
        public string Address { get; set; }

        [Range(0, 50)]
        public int CountPerson { get; set; }
    }
}
