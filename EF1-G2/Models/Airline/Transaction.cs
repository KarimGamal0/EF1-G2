using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.Models.Airline
{
    [Table("TransactionTable")]
    internal class Transaction
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Column(name: "TransactionDescription", TypeName = "varchar")]
        [MaxLength(500)]
        [MinLength(3)]
        public string Description { get; set; }
        [Required]
        [Range(0,5000)]
        public int Amount { get; set; }

        public DateOnly Date { get; set; }

        public int Al_id { get; set; }
    }
}
