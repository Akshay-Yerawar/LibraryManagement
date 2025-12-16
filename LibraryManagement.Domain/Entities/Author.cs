using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagement.Domain.Entities
{
    public class Author : BaseEntity
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Bio { get; set; }

        public DateTime? DateOfBirth { get; set; }

        // Navigation property
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}

