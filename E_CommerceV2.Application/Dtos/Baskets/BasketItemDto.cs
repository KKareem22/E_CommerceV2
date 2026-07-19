using System.ComponentModel.DataAnnotations;

namespace E_CommerceV2.Application.Dtos.Baskets
{
    public class BasketItemDto
    {
        [Required(ErrorMessage = "Product Id Is Required")]
        public int Id { get; set; }
        [Required(ErrorMessage = "Product Name Is Required")]
        public string ProductName { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        [Range(1,double.MaxValue,ErrorMessage ="Price can't be 0 or Negative")]
        public decimal Price { get; set; } = default!;
        [Range(1,50,ErrorMessage ="Quantity can't be less than 1 or more than 50")]
        public int Quantity { get; set; }

    }
}
