using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.Models.Airline
{
    [Table("RouteTable")]
    internal class Route
    {
        [Key]
        public int Id { get; set; }

        [Range(1,50000)]
        public int Distance { get;set; }

        [Required]
        [Column(name: "Destination", TypeName = "varchar")]
        [MaxLength(100)]
        [MinLength(20)]
        public string Destination { get; set; }

        [Required]
        [Column(name: "Origin", TypeName = "varchar")]
        [MaxLength(100)]
        [MinLength(20)]
        public string Origin { get; set; }

        [Required]
        [Column(name: "Classification", TypeName = "varchar")]
        [MaxLength(100)]
        [MinLength(20)]
        public string Classification { get; set; }
    }
}
