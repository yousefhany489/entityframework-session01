using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_EFCore1.Models
{
    [Table("Table_Books")]
    internal class Book
    {
        
        [Key]
        public int id { get; set; }
        
        [Required, StringLength(50, ErrorMessage ="The Title cannot exceed 50"), Column("Book Title")]
        public string? title { get; set; }
        
        [Column("Book Price", TypeName = "decimal(10,2)")]
        public decimal Price { get; set; }
        
        [Column("ISBN number")]
        public string? ISBN { get; set; }

        [Column("Number Of pages")]
        [Range(1, int.MaxValue)]
        public int NOOfPages { get; set; }
        
        [Required,Column("Publish year")]
        [Range(1700,2026)]
        public int YearItWaspublished { get; set; }
        
        [AllowedValues(true,false,ErrorMessage ="Your answer must be between true or false")]
        [Column("Book Statues")]
        public bool Statues { get; set; }
    }   
}
