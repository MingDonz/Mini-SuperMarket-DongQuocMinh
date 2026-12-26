using System.ComponentModel.DataAnnotations;

namespace CleanHouse.API.Models
{
    // Buổi 5 - Tiết 5: DTO giỏ hàng POS gửi lên CheckoutController.
    public class CartItemCheckoutDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Mã sản phẩm không hợp lệ!")]
        public int ProductId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Số lượng mua phải lớn hơn 0!")]
        public int Quantity { get; set; }

        // Giá client gửi chỉ để đối chiếu hiển thị; server luôn lấy
        // Price thật trong bảng Products khi tính tiền, không tin giá client.
        public decimal UnitPrice { get; set; }
    }

    public class CheckoutRequestDto
    {
        // Có thể bỏ trống: server lấy username thu ngân từ JWT.
        public string? CashierUsername { get; set; }

        // Một trong hai cách xác định khách; bỏ trống cả hai = khách vãng lai.
        public int? CustomerId { get; set; }
        public string? CustomerPhone { get; set; }

        [StringLength(50)]
        public string PaymentMethod { get; set; } = "Tiền mặt";

        [Required]
        public List<CartItemCheckoutDto> Items { get; set; } = new();
    }
}
