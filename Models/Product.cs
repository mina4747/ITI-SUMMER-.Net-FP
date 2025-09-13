using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Contracts;


namespace FP.Models
{
    public class Product
    {
        [Key]
        [DisplayName("ProductId")]
        public int ProductId { get; set; }

        [DisplayName("Product Name")]
        [StringLength(50, MinimumLength =2 , ErrorMessage ="Product Name must be 2 to 50 characters")]
        public string title { get; set; }


        [DisplayName("Price")]
        public decimal Price { get; set; }

        [DisplayName("Description")]
        public string Description { get; set; }

     

        [DisplayName("Quantity")]
        public int Quantity { get; set; }

        [DisplayName("Image")]
        public string ImagePath { get; set; }

        [DisplayName("Category")]
        [ForeignKey(nameof(Category))]
        public int CategoryId { get; set; }

        public virtual Category Category { get; set; } 
        

    }
}
