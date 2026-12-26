namespace CleanHouse.API.Models
{
    // Phiếu nhập kho (Buổi 4: Warehouse/Admin quản lý nhập xuất kho).
    public class GoodsReceiptListItemDto
    {
        public int GoodsReceiptId { get; set; }
        public string ReceiptCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string WarehouseUsername { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string? Note { get; set; }
        public int TotalItems { get; set; }
    }

    public class GoodsReceiptDetailItemDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal ImportPrice { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class GoodsReceiptDto
    {
        public int GoodsReceiptId { get; set; }
        public string ReceiptCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string WarehouseUsername { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string? Note { get; set; }
        public List<GoodsReceiptDetailItemDto> Items { get; set; } = new();
    }

    public class CreateGoodsReceiptItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal ImportPrice { get; set; }
    }

    public class CreateGoodsReceiptDto
    {
        public int SupplierId { get; set; }
        public string? Note { get; set; }
        public List<CreateGoodsReceiptItemDto> Items { get; set; } = new();
    }
}
