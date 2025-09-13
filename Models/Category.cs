using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace FP.Models
{
    public class Category
    {
        [Key]
        [DisplayName("Category Id")]
        public int CategoryId { get; set; }

        [DisplayName("Category Name")]
        public string Name { get; set; }

        [DisplayName("Description")]
        public string Description { get; set; }

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
