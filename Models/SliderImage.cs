using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations.Schema;

namespace HPCAA.Models
{
    public class SliderImage
    {
        public int Id { get; set; }

        public string? ImageUrl { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
