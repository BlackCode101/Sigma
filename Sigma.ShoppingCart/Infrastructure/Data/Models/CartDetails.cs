using Sigma.Contracts;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sigma.ShoppingCart.Infrastructure.Data.Models
{
    public class CartDetails
    {
        [Key]
        public int CartDetailsId { get; set; }
        public int CartHeaderId { get; set; }
        
        [ForeignKey("CartHeaderId")]
        public CartHearder CartHearder { get; set; }

        public int ProductId { get; set; }
        public int Count { get; set; }

        [NotMapped]
        public ProductDTO?  ProductDTO { get; set; }
    }
}
