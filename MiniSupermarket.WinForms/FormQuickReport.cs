using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace CleanHouse.WinForms
{
    // Buổi 4 mở rộng + Buổi 5 Tiết 3: báo cáo doanh thu nhanh (chỉ Admin).
    // KPI từ GET /api/reports/quick, bảng theo thu ngân từ Stored Procedure
    // qua GET /api/reports/revenue-by-cashier.
    public class FormQuickReport : Form
    {
        private readonly DateTimePicker dtpReportDate = new();
        private readonly Label lblTotalOrders = new();
        private readonly Label lblTotalRevenue = new();
        private readonly Label lblBestSeller = new();
        private readonly DataGridView dgvRevenueByCashier = new();

        public FormQuickReport()
        {
            InitializeComponent();
            Load += async (_, _) => await RunReportAsync();
        }

        private void InitializeComponent()
        {
            Text = "Báo cáo Doanh thu nhanh";
            Size = new Size(1050, 660);

            Controls.Add(new Label
            {
                Text = "Ngày báo cáo:",
                AutoSize = true,
                Location = new Point(16, 20),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            });
            dtpReportDate.Location = new Point(140, 16);
            dtpReportDate.Size = new Size(180, 28);
            dtpReportDate.Format = DateTimePickerFormat.Short;
            Controls.Add(dtpReportDate);

            var btnRunReport = new Button
            {
                Text = "Xem báo cáo",
                Location = new Point(336, 14),
                Size = new Size(140, 34),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnRunReport.Click += async (_, _) => await RunReportAsync();
            Controls.Add(btnRunReport);

            AddKpiCard("Tổng số hóa đơn", lblTotalOrders, 16, Color.FromArgb(41, 100, 180));
            AddKpiCard("Tổng doanh thu", lblTotalRevenue, 356, Color.FromArgb(0, 128, 0));
            AddKpiCard("Mặt hàng bán chạy nhất", lblBestSeller, 696, Color.FromArgb(192, 96, 0));

            Controls.Add(new Label
            {
                Text = "Doanh thu theo thu ngân (Stored Procedure sp_GetRevenueByCashier):",
                AutoSize = true,
                Location = new Point(16, 190),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            });

            dgvRevenueByCashier.Location = new Point(16, 222);
            dgvRevenueByCashier.Size = new Size(1000, 400);
            dgvRevenueByCashier.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                         AnchorStyles.Left | AnchorStyles.Right;
            dgvRevenueByCashier.AllowUserToAddRows = false;
            dgvRevenueByCashier.ReadOnly = true;
            dgvRevenueByCashier.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Controls.Add(dgvRevenueByCashier);
        }

        private void AddKpiCard(string title, Label valueLabel, int x, Color color)
        {
            var panel = new Panel
            {
                Location = new Point(x, 64),
                Size = new Size(320, 104),
                BackColor = color
            };
            panel.Controls.Add(new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(14, 12)
            });
            valueLabel.Text = "-";
            valueLabel.ForeColor = Color.White;
            valueLabel.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            valueLabel.AutoSize = false;
            valueLabel.Size = new Size(292, 56);
            valueLabel.Location = new Point(14, 40);
            panel.Controls.Add(valueLabel);
            Controls.Add(panel);
        }

        private async Task RunReportAsync()
        {
            try
            {
                var date = dtpReportDate.Value.ToString("yyyy-MM-dd");
                var quick = await ApiClientService.Client
                    .GetFromJsonAsync<QuickReportDto>($"reports/quick?date={date}");
                if (quick != null)
                {
                    lblTotalOrders.Text = quick.TotalOrders.ToString("N0");
                    lblTotalRevenue.Text = $"{quick.TotalRevenue:N0} đ";
                    lblBestSeller.Text = quick.BestSellerQuantity > 0
                        ? $"{quick.BestSeller} ({quick.BestSellerQuantity})"
                        : quick.BestSeller;
                    lblBestSeller.Font = new Font("Segoe UI",
                        lblBestSeller.Text.Length > 28 ? 12 : 18, FontStyle.Bold);
                }

                // Response bọc { success, data: [...] } nên đọc bằng JsonDocument.
                var response = await ApiClientService.Client
                    .GetAsync("reports/revenue-by-cashier");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Lỗi báo cáo theo thu ngân: " +
                        await ApiClientService.ReadErrorMessageAsync(response),
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);
                var dataJson = doc.RootElement.GetProperty("data").GetRawText();
                var rows = JsonSerializer.Deserialize<List<CashierRevenueDto>>(
                    dataJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                dgvRevenueByCashier.DataSource = rows;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class QuickReportDto
    {
        public string ReportDate { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSeller { get; set; } = string.Empty;
        public int BestSellerQuantity { get; set; }
    }

    public class CashierRevenueDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalPointsAwarded { get; set; }
    }
}
