using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CleanHouse.API.Models
{
    /// <summary>
    /// Phiếu nhập kho: mỗi lần cửa hàng nhập hóa phẩm từ một nhà cung cấp
    /// Ánh xạ tương ứng với bảng [GoodsReceipts] trong SQL Server
    /// </summary>
    [Table("GoodsReceipts")]
    public class GoodsReceipt
    {
        // 1. Khóa chính tự tăng
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int GoodsReceiptId { get; set; }

        // 2. Mã phiếu nhập nghiệp vụ (VD: PN20261125-001)
        [Required]
        [StringLength(50)]
        public string ReceiptCode { get; set; } = string.Empty;

        // 3. Ngày giờ nhập kho
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        // 4. Khóa ngoại đến nhà cung cấp giao hàng
        [Required]
        public int SupplierId { get; set; }

        // 5. Tên tài khoản thủ kho lập phiếu nhập
        [Required]
        [StringLength(50)]
        public string WarehouseUsername { get; set; } = string.Empty;

        // 6. Tổng tiền nhập của phiếu (bằng tổng các dòng chi tiết)
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        // 7. Ghi chú nhập kho (Cho phép null)
        [StringLength(255)]
        public string? Note { get; set; }

        // Điều hướng về nhà cung cấp
        [ForeignKey(nameof(SupplierId))]
        public virtual Supplier? Supplier { get; set; }

        // Danh sách các dòng mặt hàng nhập trong phiếu
        public virtual ICollection<GoodsReceiptDetail> GoodsReceiptDetails { get; set; } = new List<GoodsReceiptDetail>();
    }
}
