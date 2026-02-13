using System.ComponentModel.DataAnnotations;

namespace RMS.Domain
{
    public class Equipment
    {
        [Required]
        public int SerialNumeber { get; set; }
        [Required]
        public string Model { get; set; }
        public Category Category { get; set; }
        [Required]
        public string Status { get; set; }
        public string? Details { get; set; }
    }
}
