using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HPCAA.Models
{
    public class GalleryPhoto
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string? Title { get; set; }

        public string? Category { get; set; }

        public string? ImageUrl { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}
