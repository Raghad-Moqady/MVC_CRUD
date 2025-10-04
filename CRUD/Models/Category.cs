using System.ComponentModel.DataAnnotations;

namespace CRUD.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [MinLength(5) , MaxLength(10, ErrorMessage = "Category Name must be 10 characters or less")]
        public string Name { get; set; }

        [Required]
        [MinLength(5), MaxLength(50, ErrorMessage = "Description must be 50 characters or less")]
        public string Description { get; set; }

    }
}
