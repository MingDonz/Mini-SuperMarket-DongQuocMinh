using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CleanHouse.API.Models
{
    /// <summary>
    /// Sản phẩm hóa phẩm tẩy rửa: giá nhập, giá bán POS và tồn kho
    /// Ánh xạ tương ứng với bảng [Products] trong SQL Server
    /// </summary>
    [Table("Products")]
    public class Product
    {
        // 1. Khóa chính tự tăng IDENTITY(1,1)
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProductId { get; set; }

        // 2. Mã vạch Barcode quét tại quầy thu ngân POS: Duy nhất, tối đa 50 ký tự
        [Required(ErrorMessage = "Mã vạch không được để trống!")]
        [StringLength(50, ErrorMessage = "Mã vạch không vượt quá 50 ký tự!")]
        public string Barcode { get; set; } = string.Empty;

        // 3. Tên sản phẩm hóa phẩm
        [Required(ErrorMessage = "Tên sản phẩm không được để trống!")]
        [StringLength(150, ErrorMessage = "Tên sản phẩm không vượt quá 150 ký tự!")]
        public string ProductName { get; set; } = string.Empty;

        // 4. Đơn vị tính: Chai, Túi, Can, Cục, Bộ, Cuộn...
        [Required(ErrorMessage = "Đơn vị tính không được để trống!")]
        [StringLength(20)]
        public string Unit { get; set; } = string.Empty;

        // 5. Giá nhập từ nhà cung cấp: decimal(18,2)
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá nhập phải lớn hơn hoặc bằng 0!")]
        public decimal CostPrice { get; set; }

        // 6. Giá bán lẻ tại quầy POS: decimal(18,2)
        [Column(TypeName = "decimal(18,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá bán phải lớn hơn hoặc bằng 0!")]
        public decimal Price { get; set; }

        // 7. Số lượng tồn kho hiện tại
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng tồn kho không được âm!")]
        public int StockQuantity { get; set; }

        // 8. Mức tồn tối thiểu: xuống dưới mức này thì cảnh báo nhập hàng
        [Range(0, int.MaxValue, ErrorMessage = "Mức tồn tối thiểu không được âm!")]
        public int MinStockQuantity { get; set; } = 10;

        // 9. Khóa ngoại đến nhóm hàng (Categories)
        [Required]
        public int CategoryId { get; set; }

        [ForeignKey(nameof(CategoryId))]
        public virtual Category? Category { get; set; }

        // 10. Khóa ngoại đến nhà cung cấp (Suppliers)
        [Required]
        public int SupplierId { get; set; }

        [ForeignKey(nameof(SupplierId))]
        public virtual Supplier? Supplier { get; set; }

        // Các dòng hóa đơn bán ra chứa sản phẩm này
        [JsonIgnore]
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

        // Các dòng phiếu nhập kho chứa sản phẩm này
        [JsonIgnore]
        public virtual ICollection<GoodsReceiptDetail> GoodsReceiptDetails { get; set; } = new List<GoodsReceiptDetail>();

        // Cảnh báo sắp hết hàng cho màn hình quản lý kho (không lưu vào CSDL)
        [NotMapped]
        public bool IsLowStock => StockQuantity <= MinStockQuantity;
    }
}
