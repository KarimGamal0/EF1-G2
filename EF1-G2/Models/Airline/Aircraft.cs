using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1_G2.Models.Airline
{
    [Table("AircraftTable")]
    internal class Aircraft
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int Capcity { get; set; }
        [Column(name: "ModelName", TypeName = "varchar")]
        [MaxLength(10)]
        [MinLength(3)]
        public string Model { get; set; }
        [Column(name: "PilotName", TypeName = "varchar")]
        [MaxLength(50)]
        [MinLength(10)]
        public string MajPilot { get; set; }
        [Column(name: "AssistantName", TypeName = "varchar")]
        [MaxLength(50)]
        [MinLength(10)]
        public string Assassitant { get; set; }
        [Required]
        [Column(name: "Host1", TypeName = "varchar")]
        [MaxLength(50)]
        [MinLength(10)]
        public string Host1 { get; set; }
        [Required]
        [Column(name: "Host2", TypeName = "varchar")]
        [MaxLength(50)]
        [MinLength(10)]
        public string Host2 { get; set; }

        public int Al_id { get; set; }
    }
}
