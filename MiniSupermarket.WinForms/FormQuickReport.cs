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
        private readonly DateTimePicker dtpToDate = new();
        private readonly DataGridView dgvTopProducts = new();
        private readonly Panel chartPanel = new();
        private List<CashierRevenueDto> _cashierRows = new();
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
            BackColor = UiTheme.Background;

            // Filter Bar theo docs AnalyticsView: Từ - Đến + mốc chọn nhanh.
            Controls.Add(new Label
            {
                Text = "Từ ngày:",
                AutoSize = true,
                Location = new Point(16, 20),
                Font = UiTheme.Font(11, FontStyle.Bold)
            });
            dtpReportDate.Location = new Point(96, 16);
            dtpReportDate.Size = new Size(140, 28);
            dtpReportDate.Format = DateTimePickerFormat.Short;
            Controls.Add(dtpReportDate);

            Controls.Add(new Label
            {
                Text = "Đến ngày:",
                AutoSize = true,
                Location = new Point(248, 20),
                Font = UiTheme.Font(11, FontStyle.Bold)
            });
            dtpToDate.Location = new Point(336, 16);
            dtpToDate.Size = new Size(140, 28);
            dtpToDate.Format = DateTimePickerFormat.Short;
            Controls.Add(dtpToDate);

            var btnRunReport = new Button
            {
                Text = "Xem báo cáo",
                Location = new Point(488, 14),
                Size = new Size(130, 34)
            };
            UiTheme.StyleButton(btnRunReport, UiTheme.ButtonKind.Primary);
            btnRunReport.Click += async (_, _) => await RunReportAsync();
            Controls.Add(btnRunReport);

            AddQuickRangeButton("Hôm nay", 630, () =>
                SetRange(DateTime.Today, DateTime.Today));
            AddQuickRangeButton("Hôm qua", 726, () =>
                SetRange(DateTime.Today.AddDays(-1), DateTime.Today.AddDays(-1)));
            AddQuickRangeButton("Tuần này", 822, () =>
            {
                int diff = (7 + (DateTime.Today.DayOfWeek - DayOfWeek.Monday)) % 7;
                SetRange(DateTime.Today.AddDays(-diff), DateTime.Today);
            });
            AddQuickRangeButton("Tháng này", 918, () =>
                SetRange(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1),
                    DateTime.Today));

            AddKpiCard("Tổng số hóa đơn", lblTotalOrders, 16, UiTheme.Accent);
            AddKpiCard("Tổng doanh thu", lblTotalRevenue, 356, UiTheme.Success);
            AddKpiCard("Mặt hàng bán chạy nhất", lblBestSeller, 696, UiTheme.Warning);

            Controls.Add(UiTheme.SectionTitle(
                "DOANH THU THEO THU NGÂN", 16, 190));
            Controls.Add(UiTheme.SectionTitle(
                "TOP SẢN PHẨM BÁN CHẠY NHẤT", 652, 190));

            dgvRevenueByCashier.Location = new Point(16, 222);
            dgvRevenueByCashier.Size = new Size(620, 238);
            dgvRevenueByCashier.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                         AnchorStyles.Left | AnchorStyles.Right;
            dgvRevenueByCashier.AllowUserToAddRows = false;
            dgvRevenueByCashier.ReadOnly = true;
            dgvRevenueByCashier.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            UiTheme.StyleGrid(dgvRevenueByCashier);
            Controls.Add(dgvRevenueByCashier);

            dgvTopProducts.Location = new Point(652, 222);
            dgvTopProducts.Size = new Size(364, 238);
            dgvTopProducts.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dgvTopProducts.AllowUserToAddRows = false;
            dgvTopProducts.ReadOnly = true;
            dgvTopProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            UiTheme.StyleGrid(dgvTopProducts);
            Controls.Add(dgvTopProducts);

            // Biểu đồ cột doanh thu theo thu ngân vẽ từ dữ liệu thật của
            // Stored Procedure; hệ thống chưa có dữ liệu theo giờ/ngành hàng
            // nên không vẽ biểu đồ giả theo giờ như ảnh minh họa.
            Controls.Add(UiTheme.SectionTitle("BIỂU ĐỒ DOANH THU THEO THU NGÂN", 16, 472));
            chartPanel.Location = new Point(16, 500);
            chartPanel.Size = new Size(1000, 116);
            chartPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            chartPanel.BackColor = UiTheme.Surface;
            chartPanel.BorderStyle = BorderStyle.FixedSingle;
            chartPanel.Paint += ChartPanel_Paint;
            Controls.Add(chartPanel);
        }

        private void AddQuickRangeButton(string text, int x, Action apply)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(x, 14),
                Size = new Size(92, 34)
            };
            UiTheme.StyleButton(button);
            button.Click += async (_, _) =>
            {
                apply();
                await RunReportAsync();
            };
            Controls.Add(button);
        }

        private void SetRange(DateTime from, DateTime to)
        {
            dtpReportDate.Value = from;
            dtpToDate.Value = to;
        }

        private void ChartPanel_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            if (_cashierRows.Count == 0)
            {
                g.DrawString("Chưa có dữ liệu doanh thu trong khoảng ngày đã chọn.",
                    UiTheme.Font(10), Brushes.Gray, 16, 16);
                return;
            }

            decimal max = _cashierRows.Max(r => r.TotalRevenue);
            if (max <= 0)
                return;

            int chartHeight = chartPanel.Height - 44;
            int slotWidth = Math.Max(60, (chartPanel.Width - 32) / _cashierRows.Count);
            int barWidth = Math.Min(72, slotWidth - 18);
            using var barBrush = new SolidBrush(UiTheme.Accent);
            using var textBrush = new SolidBrush(UiTheme.Text);
            using var valueFont = UiTheme.Font(8.5f, FontStyle.Bold);
            using var labelFont = UiTheme.Font(8.5f);

            for (int i = 0; i < _cashierRows.Count; i++)
            {
                var row = _cashierRows[i];
                int barHeight = (int)(chartHeight * (double)(row.TotalRevenue / max));
                int x = 16 + i * slotWidth + (slotWidth - barWidth) / 2;
                int y = 8 + (chartHeight - barHeight);
                g.FillRectangle(barBrush, x, y, barWidth, barHeight);
                g.DrawString($"{row.TotalRevenue:N0}", valueFont, textBrush,
                    x - 8, Math.Max(2, y - 16));
                g.DrawString(row.CashierUsername, labelFont, textBrush,
                    x - 8, chartPanel.Height - 22);
            }
        }

        private void AddKpiCard(string title, Label valueLabel, int x, Color color)
        {
            var card = UiTheme.KpiCard(title, valueLabel, x, 64, 320, color);
            card.Height = 104;
            valueLabel.Font = UiTheme.Font(17, FontStyle.Bold);
            Controls.Add(card);
        }

        private async Task RunReportAsync()
        {
            try
            {
                var from = dtpReportDate.Value.Date;
                var to = dtpToDate.Value.Date;
                if (to < from)
                {
                    MessageBox.Show("Đến ngày phải lớn hơn hoặc bằng Từ ngày!",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Doanh thu theo thu ngân trong khoảng ngày (Stored Procedure
                // sp_GetRevenueByDateRange đã có ở Buổi 5).
                var rows = await GetWrappedListAsync<CashierRevenueDto>(
                    $"reports/revenue-by-date-range?fromDate={from:yyyy-MM-dd}&toDate={to:yyyy-MM-dd}");
                if (rows == null)
                    return;
                _cashierRows = rows;
                dgvRevenueByCashier.DataSource = rows;
                chartPanel.Invalidate();

                lblTotalOrders.Text = rows.Sum(r => r.TotalOrders).ToString("N0");
                lblTotalRevenue.Text = $"{rows.Sum(r => r.TotalRevenue):N0} đ";

                // Top sản phẩm bán chạy (sp_GetTop5SellingProducts).
                var top = await GetWrappedListAsync<TopSellingProductDto>(
                    "reports/top5-selling-products");
                dgvTopProducts.DataSource = top ?? new List<TopSellingProductDto>();

                // Một ngày duy nhất: mặt hàng bán chạy đúng ngày đó qua
                // reports/quick. Khoảng nhiều ngày: lấy Top 1 toàn hệ thống.
                if (from == to)
                {
                    var quick = await ApiClientService.Client
                        .GetFromJsonAsync<QuickReportDto>(
                            $"reports/quick?date={from:yyyy-MM-dd}");
                    lblBestSeller.Text = quick != null && quick.BestSellerQuantity > 0
                        ? $"{quick.BestSeller} ({quick.BestSellerQuantity})"
                        : "Chưa có dữ liệu";
                }
                else if (top != null && top.Count > 0)
                {
                    lblBestSeller.Text =
                        $"{top[0].ProductName} ({top[0].TotalQuantitySold})";
                }
                else
                {
                    lblBestSeller.Text = "Chưa có dữ liệu";
                }
                lblBestSeller.Font = UiTheme.Font(
                    lblBestSeller.Text.Length > 28 ? 11 : 15, FontStyle.Bold);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Response báo cáo bọc { success, data: [...] } nên đọc bằng JsonDocument.
        private async Task<List<T>?> GetWrappedListAsync<T>(string url)
        {
            var response = await ApiClientService.Client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show("Lỗi báo cáo: " +
                    await ApiClientService.ReadErrorMessageAsync(response),
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var dataJson = doc.RootElement.GetProperty("data").GetRawText();
            return JsonSerializer.Deserialize<List<T>>(
                dataJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new List<T>();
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

    public class TopSellingProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}
