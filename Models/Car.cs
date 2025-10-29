using System.ComponentModel.DataAnnotations;

namespace AutomatedVehicleDirectory.Models
{
    public class Car
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(17)]
        public string VIN { get; set; } = string.Empty;
        
        [Required]
        public int EnginePower { get; set; }
        
        [Required]
        [StringLength(50)]
        public string BodyType { get; set; } = string.Empty;
        
        [Required]
        public int Doors { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Manufacturer { get; set; } = string.Empty;
        
        [Required]
        public int Year { get; set; }
    }
}
