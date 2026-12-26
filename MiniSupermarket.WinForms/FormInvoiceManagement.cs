using System.Net.Http;
using System.Net.Http.Json;

namespace CleanHouse.WinForms
{
    // Màn hình Hóa đơn cho thu ngân: xem danh sách + chi tiết hóa đơn,
    // in hóa đơn (xem trước khổ 80mm) và xuất file HTML/TXT.
    // API tự lọc: Admin thấy tất cả, Cashier chỉ thấy hóa đơn của mình.
    public class FormInvoiceManagement : Form
    {
        private readonly DateTimePicker dtpDate = new();
        private readonly CheckBox chkAllDates = new();
        private readonly TextBox txtKeyword = new();
        private readonly DataGridView dgvInvoices = new();
        private readonly DataGridView dgvItems = new();
        private readonly Label lblInvoiceInfo = new();
        private OrderInvoiceDto? _currentInvoice;

        public FormInvoiceManagement()
        {
            InitializeComponent();
            Load += async (_, _) => await LoadInvoicesAsync();
        }

        private void InitializeComponent()
        {
            Text = "Hóa đơn";
            Size = new Size(1050, 660);
            BackColor = UiTheme.Background;

            Controls.Add(UiTheme.SectionTitle("DANH SÁCH HÓA ĐƠN", 16, 14));

            var lblDate = new Label
            {
                Text = "Ngày:",
                AutoSize = true,
                Location = new Point(16, 52),
                Font = UiTheme.Font(10.5f, FontStyle.Bold)
            };
            Controls.Add(lblDate);

            dtpDate.Location = new Point(64, 48);
            dtpDate.Size = new Size(140, 28);
            dtpDate.Format = DateTimePickerFormat.Short;
            Controls.Add(dtpDate);

            chkAllDates.Text = "Tất cả ngày";
            chkAllDates.AutoSize = true;
            chkAllDates.Location = new Point(216, 52);
            chkAllDates.Font = UiTheme.Font(10.5f);
            chkAllDates.CheckedChanged += (_, _) => dtpDate.Enabled = !chkAllDates.Checked;
            Controls.Add(chkAllDates);

            txtKeyword.Location = new Point(340, 48);
            txtKeyword.Size = new Size(230, 28);
            txtKeyword.PlaceholderText = "Tìm mã hóa đơn / tên / SĐT khách...";
            txtKeyword.KeyDown += async (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    await LoadInvoicesAsync();
                }
            };
            Controls.Add(txtKeyword);

            var btnSearch = new Button
            {
                Text = "Tìm kiếm",
                Location = new Point(582, 46),
                Size = new Size(110, 34)
            };
            UiTheme.StyleButton(btnSearch, UiTheme.ButtonKind.Primary);
            btnSearch.Click += async (_, _) => await LoadInvoicesAsync();
            Controls.Add(btnSearch);

            dgvInvoices.Location = new Point(16, 92);
            dgvInvoices.Size = new Size(620, 524);
            dgvInvoices.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvInvoices.AllowUserToAddRows = false;
            dgvInvoices.ReadOnly = true;
            SetupInvoiceGrid();
            UiTheme.StyleGrid(dgvInvoices);
            dgvInvoices.CellClick += async (_, e) =>
            {
                if (e.RowIndex >= 0)
                    await LoadInvoiceDetailAsync(e.RowIndex);
            };
            Controls.Add(dgvInvoices);

            // Vùng chi tiết + in/xuất bên phải.
            var detailPanel = UiTheme.Card(648, 40, 368, 576);
            detailPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            Controls.Add(detailPanel);
            Controls.Add(UiTheme.SectionTitle("CHI TIẾT HÓA ĐƠN", 660, 54));

            lblInvoiceInfo.Location = new Point(660, 88);
            lblInvoiceInfo.Size = new Size(344, 92);
            lblInvoiceInfo.Font = UiTheme.Font(10.5f);
            lblInvoiceInfo.Text = "Chọn một hóa đơn bên trái để xem chi tiết.";
            Controls.Add(lblInvoiceInfo);

            dgvItems.Location = new Point(660, 186);
            dgvItems.Size = new Size(344, 300);
            dgvItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dgvItems.AllowUserToAddRows = false;
            dgvItems.ReadOnly = true;
            SetupItemGrid();
            UiTheme.StyleGrid(dgvItems);
            Controls.Add(dgvItems);

            var btnPrint = new Button
            {
                Text = "IN HÓA ĐƠN",
                Location = new Point(660, 500),
                Size = new Size(168, 44)
            };
            btnPrint.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            UiTheme.StyleButton(btnPrint, UiTheme.ButtonKind.Success);
            btnPrint.Click += (_, _) =>
            {
                if (_currentInvoice == null)
                {
                    MessageBox.Show("Hãy chọn một hóa đơn trước!",
                        "Hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                InvoicePrinter.ShowPrintPreview(_currentInvoice, this);
            };
            Controls.Add(btnPrint);

            var btnExport = new Button
            {
                Text = "XUẤT HÓA ĐƠN",
                Location = new Point(836, 500),
                Size = new Size(168, 44)
            };
            btnExport.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            UiTheme.StyleButton(btnExport, UiTheme.ButtonKind.Primary);
            btnExport.Click += (_, _) =>
            {
                if (_currentInvoice == null)
                {
                    MessageBox.Show("Hãy chọn một hóa đơn trước!",
                        "Hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                InvoicePrinter.ExportWithDialog(_currentInvoice, this);
            };
            Controls.Add(btnExport);

            // Menu chuột phải trên danh sách: Xem chi tiết / In / Xuất.
            var menu = new ContextMenuStrip { Font = UiTheme.Font(10) };
            var detailItem = new ToolStripMenuItem("Xem chi tiết");
            detailItem.Click += async (_, _) =>
            {
                if (dgvInvoices.CurrentRow != null)
                    await LoadInvoiceDetailAsync(dgvInvoices.CurrentRow.Index);
            };
            menu.Items.Add(detailItem);
            var printItem = new ToolStripMenuItem("In hóa đơn");
            printItem.Click += async (_, _) =>
            {
                if (dgvInvoices.CurrentRow != null)
                {
                    await LoadInvoiceDetailAsync(dgvInvoices.CurrentRow.Index);
                    if (_currentInvoice != null)
                        InvoicePrinter.ShowPrintPreview(_currentInvoice, this);
                }
            };
            menu.Items.Add(printItem);
            var exportItem = new ToolStripMenuItem("Xuất hóa đơn");
            exportItem.Click += async (_, _) =>
            {
                if (dgvInvoices.CurrentRow != null)
                {
                    await LoadInvoiceDetailAsync(dgvInvoices.CurrentRow.Index);
                    if (_currentInvoice != null)
                        InvoicePrinter.ExportWithDialog(_currentInvoice, this);
                }
            };
            menu.Items.Add(exportItem);
            dgvInvoices.ContextMenuStrip = menu;
            dgvInvoices.CellMouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    dgvInvoices.ClearSelection();
                    dgvInvoices.Rows[e.RowIndex].Selected = true;
                    dgvInvoices.CurrentCell =
                        dgvInvoices.Rows[e.RowIndex].Cells[Math.Max(0, e.ColumnIndex)];
                }
            };

            UiTheme.StyleInput(txtKeyword);
            detailPanel.SendToBack();
        }

        private void SetupInvoiceGrid()
        {
            dgvInvoices.AutoGenerateColumns = false;
            dgvInvoices.Columns.Clear();
            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "OrderCode", HeaderText = "Mã hóa đơn", Width = 130 });
            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CreatedDate",
                HeaderText = "Ngày giờ",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM HH:mm" }
            });
            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CustomerName",
                HeaderText = "Khách hàng",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "CashierUsername", HeaderText = "Thu ngân", Width = 100 });
            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "PaymentMethod", HeaderText = "Thanh toán", Width = 100 });
            dgvInvoices.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FinalAmount",
                HeaderText = "Tổng tiền",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
        }

        private void SetupItemGrid()
        {
            dgvItems.AutoGenerateColumns = false;
            dgvItems.Columns.Clear();
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Mặt hàng",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "Quantity", HeaderText = "SL", Width = 44 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn giá",
                Width = 86,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LineTotal",
                HeaderText = "Thành tiền",
                Width = 96,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
        }

        private async Task LoadInvoicesAsync()
        {
            try
            {
                var url = "orders?";
                if (!chkAllDates.Checked)
                    url += $"date={dtpDate.Value:yyyy-MM-dd}&";
                if (!string.IsNullOrWhiteSpace(txtKeyword.Text))
                    url += $"keyword={Uri.EscapeDataString(txtKeyword.Text.Trim())}";

                var response = await ApiClientService.Client.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Lỗi tải hóa đơn: " +
                        await ApiClientService.ReadErrorMessageAsync(response),
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var invoices = await response.Content
                    .ReadFromJsonAsync<List<OrderListItemDto>>()
                    ?? new List<OrderListItemDto>();
                dgvInvoices.DataSource = invoices;
                _currentInvoice = null;
                dgvItems.DataSource = null;
                lblInvoiceInfo.Text = invoices.Count == 0
                    ? "Không có hóa đơn nào trong điều kiện lọc này."
                    : $"Có {invoices.Count} hóa đơn. Chọn một hóa đơn để xem chi tiết.";

                if (invoices.Count > 0)
                    await LoadInvoiceDetailAsync(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadInvoiceDetailAsync(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvInvoices.Rows.Count)
                return;
            if (dgvInvoices.Rows[rowIndex].DataBoundItem is not OrderListItemDto item)
                return;

            try
            {
                var response = await ApiClientService.Client
                    .GetAsync($"orders/{item.OrderId}");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Lỗi tải chi tiết hóa đơn: " +
                        await ApiClientService.ReadErrorMessageAsync(response),
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _currentInvoice = await response.Content
                    .ReadFromJsonAsync<OrderInvoiceDto>();
                if (_currentInvoice == null)
                    return;

                dgvItems.DataSource = _currentInvoice.Items;
                lblInvoiceInfo.Text =
                    $"Mã: {_currentInvoice.OrderCode}\n" +
                    $"Ngày: {_currentInvoice.CreatedDate:dd/MM/yyyy HH:mm} - Thu ngân: {_currentInvoice.CashierUsername}\n" +
                    $"Khách: {_currentInvoice.CustomerName} ({_currentInvoice.CustomerPhone})\n" +
                    $"Thanh toán: {_currentInvoice.PaymentMethod} - Tổng: {_currentInvoice.FinalAmount:N0} đ";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
