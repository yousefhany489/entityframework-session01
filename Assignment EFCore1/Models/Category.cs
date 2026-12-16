using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_EFCore1.Models
{
    [Table("Table_Categories")]
    internal class Category
    {
        [Key]
        public int ID { get; set; }

        [Required]
        [StringLength(50,ErrorMessage ="Must be between 1 to 50 letters")]
        [Column("Category name")]
        public string? Name { get; set; }

        [StringLength(500, ErrorMessage = "Must be between 1 to 500 letters")]
        [Column("Category Description")]
        public string? Description { get; set; }
        
        [AllowedValues(true, false, ErrorMessage = "Your answer must be between true or false")]
        [Column("Category statues")]
        public bool CategoryStatues { get; set; }
    }
}
