using System.ComponentModel.DataAnnotations;

namespace TEST_WEB_API.Models
{
    public class HangHoaModel
    {
       
        [Required]
        [MaxLength(100)]
        public string TenHh { get; set; }
        public string MoTa { get; set; }
        [Range(0, double.MaxValue)]
        public double DonGia { get; set; }
    }
}
