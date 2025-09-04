using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace HPCAA.ViewModels
{
    public class ProfileViewModel
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [StringLength(100)]
        public string? Profession { get; set; }

        [StringLength(100)]
        public string? Location { get; set; }

        [EmailAddress]
        public string? ContactEmail { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        public string? ProfilePicUrl { get; set; }  // Existing image URL/path

        [StringLength(150)]
        public string? SchoolName { get; set; }

        [StringLength(150)]
        public string? CollegeName { get; set; }

        [StringLength(50)]
        public string? CollegeBatch { get; set; }

        [StringLength(150)]
        public string? UniversityName { get; set; }

        [Url]
        public string? LinkedInUrl { get; set; }

        [Url]
        public string? FacebookUrl { get; set; }

        [Url]
        public string? TwitterUrl { get; set; }

        [Url]
        public string? InstagramUrl { get; set; }

        [StringLength(1000)]
        public string? AboutMe { get; set; }

        [StringLength(1000)]
        public string? PersonalBio { get; set; }

        [StringLength(1000)]
        public string? ProfessionalInterests { get; set; }
    }
}
