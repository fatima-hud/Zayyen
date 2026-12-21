using System.ComponentModel.DataAnnotations;

namespace Zayyen.Application.Dto.Driver
{
    public class RequestUpdateDriverLocationDto
    {
        [Required]
        public int OrderId { get; set; }

        [Range(-90, 90)]
        public double Latitude { get; set; }

        [Range(-180, 180)]
        public double Longitude { get; set; }
    }
}