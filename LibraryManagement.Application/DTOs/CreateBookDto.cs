using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.DTOs
{
    public class CreateBookDto
    {
        [Required]
        public string Title { get; set; } = null!;

        [Required]
        public string ISBN { get; set; } = null!;

        [Range(1500, 2100)]
        public int PublishedYear { get; set; }

        [Range(1, int.MaxValue)]
        public int TotalCopies { get; set; }

        [Required]
        public int AuthorId { get; set; }
    }
}
