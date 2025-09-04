using System;
using System.ComponentModel.DataAnnotations;

namespace HPCAA.Models
{
    public class Notice
    {
        public int Id { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required, StringLength(150)]
        public string? Title { get; set; }

        public string? Summary { get; set; }
    }
}
