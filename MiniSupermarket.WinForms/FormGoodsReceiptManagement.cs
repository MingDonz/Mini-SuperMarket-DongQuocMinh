using System.ComponentModel;
using System.Net.Http.Json;

namespace CleanHouse.WinForms
{
    // Buổi 4: Nhập kho cho Warehouse/Admin. Xem danh sách phiếu nhập,
    // lập phiếu nhập mới từ nhà cung cấp, tồn kho tăng theo phiếu.
    public class FormGoodsReceiptManagement : Form
    {
        private readonly DataGridView dgvReceipts = new();
        private readonly DataGridView dgvItems = new();
        private readonly ComboBox cboSupplier = new();
        private readonly ComboBox cboProduct = new();
        private readonly NumericUpDown nudQuantity = new();
        private readonly NumericUpDown nudImportPrice = new();
        private readonly TextBox txtNote = new();
        private readonly Label lblTotal = new();
        private readonly BindingList<ReceiptItemRow> _items = new();

        public FormGoodsReceiptManagement()
        {
            InitializeComponent();
            Load += async (_, _) => await LoadDataAsync();
        }

        private void InitializeComponent()
        {
            Text = "Nhập kho";
            Size = new Size(1050, 660);
            BackColor = UiTheme.Background;

            Controls.Add(UiTheme.SectionTitle("DANH SÁCH PHIẾU NHẬP KHO", 16, 14));

            dgvReceipts.Location = new Point(16, 44);
            dgvReceipts.Size = new Size(600, 560);
            dgvReceipts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                 AnchorStyles.Left | AnchorStyles.Right;
            dgvReceipts.AllowUserToAddRows = false;
            dgvReceipts.ReadOnly = true;
            dgvReceipts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReceipts.AutoGenerateColumns = false;
            dgvReceipts.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "ReceiptCode", HeaderText = "Mã phiếu", Width = 130 });
            dgvReceipts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "CreatedDate", HeaderText = "Ngày nhập", Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "dd/MM/yyyy HH:mm" }
            });
            dgvReceipts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SupplierName", HeaderText = "Nhà cung cấp",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvReceipts.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "WarehouseUsername", HeaderText = "Thủ kho", Width = 110 });
            dgvReceipts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalAmount", HeaderText = "Tổng tiền", Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
            UiTheme.StyleGrid(dgvReceipts);
            Controls.Add(dgvReceipts);

            var createPanel = UiTheme.Card(632, 40, 394, 576);
            createPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            Controls.Add(createPanel);
            Controls.Add(UiTheme.SectionTitle("LẬP PHIẾU NHẬP MỚI", 648, 54));

            int x = 648;
            AddLabel("Nhà cung cấp:", x, 86);
            cboSupplier.Location = new Point(x, 110);
            cboSupplier.Size = new Size(362, 28);
            cboSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            Controls.Add(cboSupplier);

            AddLabel("Sản phẩm:", x, 148);
            cboProduct.Location = new Point(x, 172);
            cboProduct.Size = new Size(362, 28);
            cboProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProduct.SelectedIndexChanged += (_, _) =>
            {
                if (cboProduct.SelectedItem is ProductDto product)
                    nudImportPrice.Value = product.CostPrice;
            };
            Controls.Add(cboProduct);

            AddLabel("Số lượng nhập:", x, 210);
            nudQuantity.Location = new Point(x, 234);
            nudQuantity.Size = new Size(170, 28);
            nudQuantity.Minimum = 1;
            nudQuantity.Maximum = 100000;
            nudQuantity.Value = 10;
            Controls.Add(nudQuantity);

            AddLabel("Giá nhập:", x + 190, 210);
            nudImportPrice.Location = new Point(x + 190, 234);
            nudImportPrice.Size = new Size(172, 28);
            nudImportPrice.Minimum = 0;
            nudImportPrice.Maximum = 100000000;
            nudImportPrice.ThousandsSeparator = true;
            Controls.Add(nudImportPrice);

            var btnAddItem = new Button
            {
                Text = "THÊM VÀO PHIẾU",
                Location = new Point(x, 272),
                Size = new Size(362, 38)
            };
            UiTheme.StyleButton(btnAddItem, UiTheme.ButtonKind.Primary);
            btnAddItem.Click += (_, _) => AddItem();
            Controls.Add(btnAddItem);

            dgvItems.Location = new Point(x, 320);
            dgvItems.Size = new Size(362, 150);
            dgvItems.AllowUserToAddRows = false;
            dgvItems.ReadOnly = true;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.AutoGenerateColumns = false;
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName", HeaderText = "Sản phẩm",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "Quantity", HeaderText = "SL", Width = 50 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LineTotal", HeaderText = "Thành tiền", Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
            UiTheme.StyleGrid(dgvItems);
            Controls.Add(dgvItems);

            lblTotal.Text = "Tổng tiền nhập: 0 đ";
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(x, 480);
            lblTotal.Font = UiTheme.Font(12, FontStyle.Bold);
            lblTotal.ForeColor = UiTheme.Danger;
            Controls.Add(lblTotal);

            txtNote.Location = new Point(x, 508);
            txtNote.Size = new Size(362, 28);
            txtNote.PlaceholderText = "Ghi chú phiếu nhập";
            UiTheme.StyleInput(txtNote);
            Controls.Add(txtNote);

            var btnSave = new Button
            {
                Text = "LƯU PHIẾU NHẬP & CỘNG TỒN KHO",
                Location = new Point(x, 546),
                Size = new Size(362, 48)
            };
            UiTheme.StyleButton(btnSave, UiTheme.ButtonKind.Success);
            btnSave.Click += async (_, _) => await SaveReceiptAsync();
            Controls.Add(btnSave);
            createPanel.SendToBack();
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(x, y),
                Font = UiTheme.Font(10.5f, FontStyle.Bold)
            });
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var suppliers = await ApiClientService.Client
                    .GetFromJsonAsync<List<SupplierDto>>("suppliers");
                cboSupplier.DataSource = suppliers;
                cboSupplier.DisplayMember = "SupplierName";
                cboSupplier.ValueMember = "SupplierId";

                var products = await ApiClientService.Client
                    .GetFromJsonAsync<List<ProductDto>>("products");
                cboProduct.DataSource = products;
                cboProduct.DisplayMember = "ProductName";
                cboProduct.ValueMember = "ProductId";

                await LoadReceiptsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp dữ liệu nhập kho: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadReceiptsAsync()
        {
            var receipts = await ApiClientService.Client
                .GetFromJsonAsync<List<GoodsReceiptListItemDto>>("goods-receipts");
            dgvReceipts.DataSource =
                new BindingSource { DataSource = receipts };
        }

        private void AddItem()
        {
            if (cboProduct.SelectedItem is not ProductDto product)
                return;

            var existing = _items.FirstOrDefault(i => i.ProductId == product.ProductId);
            if (existing != null)
            {
                existing.Quantity += (int)nudQuantity.Value;
                existing.ImportPrice = nudImportPrice.Value;
            }
            else
            {
                _items.Add(new ReceiptItemRow
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    Quantity = (int)nudQuantity.Value,
                    ImportPrice = nudImportPrice.Value
                });
            }
            RefreshItems();
        }

        private void RefreshItems()
        {
            if (dgvItems.DataSource == null)
                dgvItems.DataSource = _items;
            _items.ResetBindings();
            lblTotal.Text = $"Tổng tiền nhập: {_items.Sum(i => i.LineTotal):N0} đ";
        }

        private async Task SaveReceiptAsync()
        {
            if (cboSupplier.SelectedValue == null || _items.Count == 0)
            {
                MessageBox.Show("Chọn nhà cung cấp và thêm ít nhất một sản phẩm vào phiếu.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var payload = new
            {
                SupplierId = (int)cboSupplier.SelectedValue,
                Note = txtNote.Text.Trim(),
                Items = _items.Select(i => new
                {
                    i.ProductId,
                    i.Quantity,
                    i.ImportPrice
                }).ToList()
            };

            var response = await ApiClientService.Client
                .PostAsJsonAsync("goods-receipts", payload);
            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show("Lưu phiếu nhập thất bại từ máy chủ!",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Đã lưu phiếu nhập và cộng tồn kho!",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _items.Clear();
            txtNote.Clear();
            RefreshItems();
            await LoadReceiptsAsync();
        }

        private class ReceiptItemRow
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal ImportPrice { get; set; }
            public decimal LineTotal => Quantity * ImportPrice;
        }
    }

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
}
