using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CleanHouse.API.Models
{
    /// <summary>
    /// Nhà cung cấp hóa phẩm cho cửa hàng Clean House (phục vụ quản lý kho,
    /// nhập hàng theo từng nhà phân phối)
    /// Ánh xạ tương ứng với bảng [Suppliers] trong SQL Server
    /// </summary>
    [Table("Suppliers")]
    public class Supplier
    {
        // 1. Khóa chính tự tăng IDENTITY(1,1)
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int SupplierId { get; set; }

        // 2. Tên nhà cung cấp: Bắt buộc, tối đa 150 ký tự
        [Required(ErrorMessage = "Tên nhà cung cấp không được để trống!")]
        [StringLength(150, ErrorMessage = "Tên nhà cung cấp không vượt quá 150 ký tự!")]
        public string SupplierName { get; set; } = string.Empty;

        // 3. Người liên hệ phía nhà cung cấp
        [StringLength(100)]
        public string? ContactName { get; set; }

        // 4. Số điện thoại liên hệ đặt hàng
        [Required(ErrorMessage = "Số điện thoại không được để trống!")]
        [StringLength(15, ErrorMessage = "Số điện thoại không vượt quá 15 ký tự!")]
        public string PhoneNumber { get; set; } = string.Empty;

        // 5. Địa chỉ kho / văn phòng nhà cung cấp
        [StringLength(200)]
        public string? Address { get; set; }

        // Quan hệ 1-Nhiều: 1 nhà cung cấp cung ứng nhiều sản phẩm
        [JsonIgnore]
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();

        // Quan hệ 1-Nhiều: 1 nhà cung cấp có nhiều phiếu nhập kho
        [JsonIgnore]
        public virtual ICollection<GoodsReceipt> GoodsReceipts { get; set; } = new List<GoodsReceipt>();
    }
}
