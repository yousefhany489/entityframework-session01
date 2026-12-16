using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_EFCore1.Models
{
    [Table("Table_Authors")]
    internal class Author
    {
        [Key]
        public int id { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Must be between 1 to 50 letters")]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Must be between 1 to 50 letters")]
        public string LastName { get; set; }
        
        [NotMapped]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        [Column(TypeName = "nvarchar(254)")]
        public string EmailAddress { get; set; }

        [StringLength(500, ErrorMessage = "Must be between 1 to 500 letters")]
        public string? Biography { get; set; }

        [Column(TypeName = "date")]
        public DateTime DOB { get; set; }
    }
}
