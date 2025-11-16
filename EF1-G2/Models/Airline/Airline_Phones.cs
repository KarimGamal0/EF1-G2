using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.Models.Airline
{
    [Table("AirLinePhones")]
    internal class Airline_Phones
    {
        [Key]
        public int Al_id { get; set; }

        [StringLength(10, MinimumLength = 7, ErrorMessage = "Phone number must be between 7 and 10 digits.")]
        public int Phone { get; set; }
    }
}
