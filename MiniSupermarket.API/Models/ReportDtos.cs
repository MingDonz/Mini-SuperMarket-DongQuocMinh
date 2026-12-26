namespace CleanHouse.API.Models
{
    // Buổi 5 - Tiết 3: DTO hứng kết quả Stored Procedure báo cáo.
    public class CashierRevenueDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalPointsAwarded { get; set; }
    }

    public class TopSellingProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    // Buổi 4 (mở rộng) + Buổi 5: KPI cho FormQuickReport.
    public class QuickReportDto
    {
        public string ReportDate { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSeller { get; set; } = "Chưa có dữ liệu";
        public int BestSellerQuantity { get; set; }
    }
}
