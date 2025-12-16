using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Application.DTOs
{
    public class UpdateAuthorDto
    {
        [Required]
        public string Name { get; set; } = null!;

        public string? Bio { get; set; }
        public DateTime? DateOfBirth { get; set; }
    }
}
