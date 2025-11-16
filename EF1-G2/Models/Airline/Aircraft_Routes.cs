using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.Models.Airline
{
    [Table("AircraftRouteTable")]
    internal class Aircraft_Routes
    {
        [Key]
        public int Ac_id { get; set; }

        public int Route_id { get; set; }

        public TimeOnly Departure { get; set; }

        [Range(1,50)]
        public int NumOFPass { get; set; }

        [Column(TypeName ="decimal(10,2)")]
        public decimal Price { get; set; }

        public TimeOnly Arrival { get; set; }
    }
}
