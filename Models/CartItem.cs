using System.ComponentModel.DataAnnotations.Schema;

namespace BooksSpr2026_sec02.Models
{
    public class CartItem
    {

        public int CartItemId { get; set; }
        public int BookId { get; set; }

        [ForeignKey("BookId")]
        public Book Book { get; set; }//navigational property

        public string UserId { get; set; }

        [ForeignKey("UserId")]

        public ApplicationUser ApplicationUser { get; set; }//navigational property

        public int Quantity { get; set; }

        [NotMapped]
        public decimal SubTotal { get; set; }



    }
}
