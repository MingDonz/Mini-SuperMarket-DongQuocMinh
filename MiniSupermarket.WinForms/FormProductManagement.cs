using System.Net.Http;
using System.Net.Http.Json;

namespace CleanHouse.WinForms
{
    // Buổi 4: quản lý Sản phẩm & Kho (Warehouse/Admin).
    // ComboBox nhóm hàng + nhà cung cấp (SupplierId bắt buộc ở schema Clean House),
    // tìm theo barcode/tên và lọc theo nhóm hàng.
    public class FormProductManagement : Form
    {
        private readonly TextBox txtSearchBarcode = new();
        private readonly ComboBox cboFilterCategory = new();
        private readonly DataGridView dgvProducts = new();

        private readonly TextBox txtId = new();
        private readonly TextBox txtBarcode = new();
        private readonly TextBox txtProductName = new();
        private readonly TextBox txtUnit = new();
        private readonly NumericUpDown nudCostPrice = new();
        private readonly NumericUpDown nudPrice = new();
        private readonly NumericUpDown nudStock = new();
        private readonly NumericUpDown nudMinStock = new();
        private readonly ComboBox cboCategory = new();
        private readonly ComboBox cboSupplier = new();
        private readonly Label lblKpiTotal = new();
        private readonly Label lblKpiLowStock = new();
        private readonly Label lblKpiOutOfStock = new();

        public FormProductManagement()
        {
            InitializeComponent();
            Load += FormProductManagement_Load;
        }

        private void InitializeComponent()
        {
            Text = "Quản lý Sản phẩm & Kho hàng";
            Size = new Size(1050, 660);
            BackColor = UiTheme.Background;
            KeyPreview = true;
            KeyDown += FormProductManagement_KeyDown;

            AddLabel("Tìm barcode/tên:", 16, 18);
            txtSearchBarcode.Location = new Point(140, 14);
            txtSearchBarcode.Size = new Size(220, 28);
            Controls.Add(txtSearchBarcode);

            AddLabel("Lọc nhóm hàng:", 380, 18);
            cboFilterCategory.Location = new Point(490, 14);
            cboFilterCategory.Size = new Size(220, 28);
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cboFilterCategory);

            var btnSearch = AddButton("Tìm kiếm", 726, 13, 100);
            btnSearch.Click += async (_, _) => await LoadProductsAsync();

            var btnLoadTop = AddButton("Tải lại", 836, 13, 100);
            btnLoadTop.Click += async (_, _) =>
            {
                txtSearchBarcode.Clear();
                if (cboFilterCategory.Items.Count > 0)
                    cboFilterCategory.SelectedIndex = 0;
                await LoadProductsAsync();
            };

            // KPI kho theo docs InventoryView, tính từ danh sách đang tải:
            // tổng mặt hàng / sắp hết hàng (cam) / hết hàng (đỏ).
            // Schema Clean House không có hạn sử dụng nên không bịa thẻ cận hạn.
            Controls.Add(UiTheme.KpiCard("Tổng mặt hàng", lblKpiTotal, 16, 56, 218, UiTheme.Accent));
            Controls.Add(UiTheme.KpiCard("Sản phẩm sắp hết hàng", lblKpiLowStock, 246, 56, 218, UiTheme.Warning));
            Controls.Add(UiTheme.KpiCard("Sản phẩm hết hàng", lblKpiOutOfStock, 476, 56, 220, UiTheme.Danger));
            Controls.Add(UiTheme.SectionTitle("BẢNG DANH MỤC SẢN PHẨM", 16, 140));

            dgvProducts.Location = new Point(16, 168);
            dgvProducts.Size = new Size(680, 448);
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                 AnchorStyles.Left | AnchorStyles.Right;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            SetupProductGrid();
            dgvProducts.CellClick += dgvProducts_CellClick;
            Controls.Add(dgvProducts);

            int x = 720;
            var detailPanel = UiTheme.Card(708, 48, 334, 568);
            detailPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            Controls.Add(detailPanel);
            detailPanel.SendToBack();
            Controls.Add(UiTheme.SectionTitle("CHI TIẾT & SỬA ĐỔI", x, 60));
            int y = 96;
            AddField("Mã SP:", txtId, x, ref y);
            txtId.ReadOnly = true;
            AddField("Mã vạch:", txtBarcode, x, ref y);
            AddField("Tên sản phẩm:", txtProductName, x, ref y);
            AddField("Đơn vị tính:", txtUnit, x, ref y);
            AddField("Giá nhập:", nudCostPrice, x, ref y);
            AddField("Giá bán:", nudPrice, x, ref y);
            AddField("Tồn kho:", nudStock, x, ref y);
            AddField("Tồn tối thiểu:", nudMinStock, x, ref y);

            foreach (var nud in new[] { nudCostPrice, nudPrice })
            {
                nud.Maximum = 1000000000;
                nud.Increment = 1000;
                nud.ThousandsSeparator = true;
            }
            foreach (var nud in new[] { nudStock, nudMinStock })
                nud.Maximum = 1000000;

            AddLabel("Nhóm hàng:", x, y);
            cboCategory.Location = new Point(x + 120, y - 4);
            cboCategory.Size = new Size(200, 28);
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cboCategory);
            y += 38;

            AddLabel("Nhà cung cấp:", x, y);
            cboSupplier.Location = new Point(x + 120, y - 4);
            cboSupplier.Size = new Size(200, 28);
            cboSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cboSupplier);
            y += 48;

            var btnAdd = AddButton("THÊM SP MỚI (F2)", x, y, 150);
            btnAdd.Click += btnAdd_Click;
            var btnUpdate = AddButton("CẬP NHẬT", x + 160, y, 110);
            btnUpdate.Click += btnUpdate_Click;
            var btnDelete = AddButton("XÓA", x + 160, y + 44, 110);
            btnDelete.Click += btnDelete_Click;
            if (!string.Equals(SessionManager.CurrentRole, "Admin",
                    StringComparison.OrdinalIgnoreCase))
            {
                btnDelete.Enabled = false;
                btnDelete.Text = "XÓA (Admin)";
            }

            var btnClear = AddButton("Làm trống", x, y + 44, 150);
            btnClear.Click += (_, _) => ClearInputs();

            UiTheme.StyleGrid(dgvProducts);
            foreach (var input in new Control[]
                     { txtSearchBarcode, cboFilterCategory, txtId, txtBarcode,
                       txtProductName, txtUnit, nudCostPrice, nudPrice,
                       nudStock, nudMinStock, cboCategory, cboSupplier })
                UiTheme.StyleInput(input);
            UiTheme.StyleButton(btnAdd, UiTheme.ButtonKind.Primary);
            UiTheme.StyleButton(btnUpdate, UiTheme.ButtonKind.Success);
            UiTheme.StyleButton(btnDelete, UiTheme.ButtonKind.Danger);
            UiTheme.StyleButton(btnClear);

            // Menu chuột phải trên bảng như docs: Sửa / Xem chi tiết / Xóa.
            var menu = new ContextMenuStrip { Font = UiTheme.Font(10) };
            var editItem = new ToolStripMenuItem("Sửa sản phẩm");
            editItem.Click += (_, _) => txtProductName.Focus();
            menu.Items.Add(editItem);
            var detailItem = new ToolStripMenuItem("Xem chi tiết");
            detailItem.Click += (_, _) => txtBarcode.Focus();
            menu.Items.Add(detailItem);
            var deleteItem = new ToolStripMenuItem("Xóa sản phẩm");
            deleteItem.Click += (_, _) =>
            {
                if (btnDelete.Enabled)
                    btnDelete.PerformClick();
            };
            menu.Items.Add(deleteItem);
            dgvProducts.ContextMenuStrip = menu;
            dgvProducts.CellMouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    dgvProducts.ClearSelection();
                    dgvProducts.Rows[e.RowIndex].Selected = true;
                    dgvProducts.CurrentCell =
                        dgvProducts.Rows[e.RowIndex].Cells[Math.Max(0, e.ColumnIndex)];
                    dgvProducts_CellClick(dgvProducts,
                        new DataGridViewCellEventArgs(e.ColumnIndex, e.RowIndex));
                }
            };
            dgvProducts.CellFormatting += dgvProducts_CellFormatting;
        }

        // Cột bảng theo docs: ProductId, Barcode, ProductName, Category,
        // CostPrice, SellingPrice (Price), StockQuantity, Unit + nhà cung cấp.
        private void SetupProductGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();
            void Col(string prop, string header, int width, string? format = null) =>
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
                {
                    DataPropertyName = prop,
                    HeaderText = header,
                    Width = width,
                    DefaultCellStyle = format == null
                        ? new DataGridViewCellStyle()
                        : new DataGridViewCellStyle { Format = format }
                });

            Col("ProductId", "Mã SP", 56);
            Col("Barcode", "Mã vạch", 104);
            Col("ProductName", "Tên sản phẩm", 190);
            Col("CategoryName", "Ngành hàng", 110);
            Col("CostPrice", "Giá nhập", 86, "N0");
            Col("Price", "Giá bán", 86, "N0");
            Col("StockQuantity", "Tồn kho", 64);
            Col("Unit", "ĐVT", 52);
            Col("SupplierName", "Nhà cung cấp", 130);
        }

        private void dgvProducts_CellFormatting(
            object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                dgvProducts.Rows[e.RowIndex].DataBoundItem is not ProductDto product)
                return;
            var row = dgvProducts.Rows[e.RowIndex];
            if (product.StockQuantity <= 0)
                row.DefaultCellStyle.BackColor = UiTheme.OutOfStockRow;
            else if (product.IsLowStock)
                row.DefaultCellStyle.BackColor = UiTheme.LowStockRow;
        }

        // F2: mở nhập sản phẩm mới trong vùng CHI TIẾT & SỬA ĐỔI.
        private void FormProductManagement_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.F2)
                return;
            e.Handled = true;
            ClearInputs();
            txtBarcode.Focus();
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(x, y),
                Font = new Font("Segoe UI", 10)
            });
        }

        private Button AddButton(string text, int x, int y, int width)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 34),
                Font = new Font("Segoe UI", 10)
            };
            Controls.Add(button);
            return button;
        }

        private void AddField(string label, Control input, int x, ref int y)
        {
            AddLabel(label, x, y);
            input.Location = new Point(x + 120, y - 4);
            input.Size = new Size(200, 28);
            Controls.Add(input);
            y += 38;
        }

        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            await LoadCombosAsync();
            await LoadProductsAsync();
        }

        private async Task LoadCombosAsync()
        {
            try
            {
                var categories = await ApiClientService.Client
                    .GetFromJsonAsync<List<CategoryDto>>("categories")
                    ?? new List<CategoryDto>();
                cboCategory.DataSource = categories;
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";

                var filter = new List<CategoryDto>
                {
                    new() { CategoryId = 0, CategoryName = "-- Tất cả nhóm hàng --" }
                };
                filter.AddRange(categories);
                cboFilterCategory.DataSource = filter;
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";

                var suppliers = await ApiClientService.Client
                    .GetFromJsonAsync<List<SupplierDto>>("suppliers")
                    ?? new List<SupplierDto>();
                cboSupplier.DataSource = suppliers;
                cboSupplier.DisplayMember = "SupplierName";
                cboSupplier.ValueMember = "SupplierId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục/nhà cung cấp: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var keyword = txtSearchBarcode.Text.Trim();
                var categoryId = cboFilterCategory.SelectedValue is int id ? id : 0;
                var url = $"products/search?keyword={Uri.EscapeDataString(keyword)}" +
                          $"&categoryId={categoryId}";
                var products = await ApiClientService.Client
                    .GetFromJsonAsync<List<ProductDto>>(url)
                    ?? new List<ProductDto>();
                dgvProducts.DataSource = products;
                lblKpiTotal.Text = products.Count.ToString("N0");
                lblKpiLowStock.Text = products
                    .Count(p => p.IsLowStock && p.StockQuantity > 0).ToString("N0");
                lblKpiOutOfStock.Text = products
                    .Count(p => p.StockQuantity <= 0).ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (dgvProducts.Rows[e.RowIndex].DataBoundItem is not ProductDto product)
                return;

            txtId.Text = product.ProductId.ToString();
            txtBarcode.Text = product.Barcode;
            txtProductName.Text = product.ProductName;
            txtUnit.Text = product.Unit;
            nudCostPrice.Value = Math.Min(nudCostPrice.Maximum, product.CostPrice);
            nudPrice.Value = Math.Min(nudPrice.Maximum, product.Price);
            nudStock.Value = Math.Min(nudStock.Maximum, product.StockQuantity);
            nudMinStock.Value = Math.Min(nudMinStock.Maximum, product.MinStockQuantity);
            cboCategory.SelectedValue = product.CategoryId;
            cboSupplier.SelectedValue = product.SupplierId;
        }

        private object BuildPayload() => new
        {
            Barcode = txtBarcode.Text.Trim(),
            ProductName = txtProductName.Text.Trim(),
            Unit = txtUnit.Text.Trim(),
            CostPrice = nudCostPrice.Value,
            Price = nudPrice.Value,
            StockQuantity = (int)nudStock.Value,
            MinStockQuantity = (int)nudMinStock.Value,
            CategoryId = cboCategory.SelectedValue is int c ? c : 0,
            SupplierId = cboSupplier.SelectedValue is int s ? s : 0
        };

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) ||
                string.IsNullOrWhiteSpace(txtProductName.Text) ||
                string.IsNullOrWhiteSpace(txtUnit.Text))
            {
                MessageBox.Show("Mã vạch, tên sản phẩm và đơn vị tính không được trống!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cboCategory.SelectedValue == null || cboSupplier.SelectedValue == null)
            {
                MessageBox.Show("Hãy chọn nhóm hàng và nhà cung cấp!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;
            try
            {
                var response = await ApiClientService.Client
                    .PostAsJsonAsync("products", BuildPayload());
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm mới sản phẩm thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Thêm mới thất bại: " +
                        await ApiClientService.ReadErrorMessageAsync(response),
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id) || !ValidateInputs())
            {
                if (!int.TryParse(txtId.Text, out _))
                    MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var response = await ApiClientService.Client
                    .PutAsJsonAsync($"products/{id}", BuildPayload());
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại: " +
                        await ApiClientService.ReadErrorMessageAsync(response),
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                != DialogResult.Yes)
                return;

            try
            {
                var response = await ApiClientService.Client.DeleteAsync($"products/{id}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã xóa sản phẩm!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadProductsAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại: " +
                        await ApiClientService.ReadErrorMessageAsync(response),
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            txtUnit.Clear();
            nudCostPrice.Value = 0;
            nudPrice.Value = 0;
            nudStock.Value = 0;
            nudMinStock.Value = 10;
        }
    }

    public class SupplierDto
    {
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public string? ContactName { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
    }
}
