using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CleanHouse.API.Models
{
    /// <summary>
    /// Chi tiết từng mặt hàng trong một phiếu nhập kho
    /// Ánh xạ tương ứng với bảng [GoodsReceiptDetails] trong SQL Server
    /// </summary>
    [Table("GoodsReceiptDetails")]
    public class GoodsReceiptDetail
    {
        // 1. Khóa chính tự tăng
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GoodsReceiptDetailId { get; set; }

        // 2. Khóa ngoại đến phiếu nhập (GoodsReceipts.GoodsReceiptId)
        [Required]
        public int GoodsReceiptId { get; set; }

        // 3. Khóa ngoại đến sản phẩm được nhập (Products.ProductId)
        [Required]
        public int ProductId { get; set; }

        // 4. Số lượng nhập (Tối thiểu là 1)
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng nhập tối thiểu là 1!")]
        public int Quantity { get; set; }

        // 5. Đơn giá nhập tại thời điểm nhập kho
        [Column(TypeName = "decimal(18,2)")]
        public decimal ImportPrice { get; set; }

        // 6. Thành tiền dòng nhập (LineTotal = Quantity * ImportPrice)
        [Column(TypeName = "decimal(18,2)")]
        public decimal LineTotal { get; set; }

        // Điều hướng về phiếu nhập cha
        [ForeignKey(nameof(GoodsReceiptId))]
        [JsonIgnore]
        public virtual GoodsReceipt? GoodsReceipt { get; set; }

        // Điều hướng đến sản phẩm được nhập
        [ForeignKey(nameof(ProductId))]
        public virtual Product? Product { get; set; }
    }
}
