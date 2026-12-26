using System.ComponentModel;
using System.Net.Http;
using System.Net.Http.Json;

namespace CleanHouse.WinForms
{
    // Buổi 4: màn hình POS (Cashier/Admin). Quét barcode gọi API ADO.NET
    // GET /api/ado-products/barcode/{barcode} (Buổi 5 - Tiết 2),
    // thanh toán POST /api/checkout trong SqlTransaction (Tiết 5).
    public class FormPOS : Form
    {
        private readonly BindingList<CartItemDto> _cart = new();

        private readonly TextBox txtBarcode = new();
        private readonly DataGridView dgvProducts = new();
        private readonly DataGridView dgvCart = new();
        private readonly TextBox txtCustomerPhone = new();
        private readonly Label lblCustomerName = new();
        private readonly Label lblTotalAmount = new();
        private readonly TextBox txtCashReceived = new();
        private readonly Label lblChange = new();
        private readonly ComboBox cboPaymentMethod = new();
        private readonly Button btnPayCash = new();
        private readonly Button btnPayTransfer = new();
        private readonly Button btnPayCard = new();
        private readonly Button btnCheckout = new();
        private readonly Button btnClearCart = new();
        private readonly Button btnFindCustomer = new();
        private readonly Button btnScanBarcode = new();
        private Panel? _cartPanel;
        private Panel? _payPanel;

        public FormPOS()
        {
            InitializeComponent();
            SetupCartGrid();
            SetupProductGrid();
            UpdateCartDisplay();
            Load += async (_, _) => await LoadProductsAsync();
        }

        private void InitializeComponent()
        {
            Text = "Bán hàng POS";
            Size = new Size(1050, 660);
            BackColor = UiTheme.Background;
            KeyPreview = true;
            KeyDown += FormPOS_KeyDown;

            // Bố cục 7:3 theo docs POSView: GIỎ HÀNG trái, THANH TOÁN phải.
            var cartPanel = UiTheme.Card(8, 8, 666, 600);
            _cartPanel = cartPanel;
            Controls.Add(cartPanel);
            var payPanel = UiTheme.Card(682, 8, 344, 600);
            _payPanel = payPanel;
            Controls.Add(payPanel);
            Controls.Add(UiTheme.SectionTitle("GIỎ HÀNG", 16, 14));
            Controls.Add(UiTheme.SectionTitle("THANH TOÁN", 690, 14));

            var lblBarcode = new Label
            {
                Text = "Quét mã vạch (Enter):",
                AutoSize = true,
                Location = new Point(16, 44),
                Font = UiTheme.Font(11, FontStyle.Bold)
            };
            Controls.Add(lblBarcode);

            txtBarcode.Location = new Point(190, 40);
            txtBarcode.Size = new Size(320, 28);
            txtBarcode.Font = new Font("Segoe UI", 12);
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            Controls.Add(txtBarcode);

            btnScanBarcode.Text = "Quét mã";
            btnScanBarcode.Location = new Point(518, 39);
            btnScanBarcode.Size = new Size(100, 30);
            btnScanBarcode.Click += async (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtBarcode.Text))
                {
                    txtBarcode.Focus();
                    return;
                }
                var barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
                txtBarcode.Focus();
            };
            Controls.Add(btnScanBarcode);

            Controls.Add(new Label
            {
                Text = "Sản phẩm mẫu (nhấp đúp để thêm vào giỏ):",
                AutoSize = true,
                Location = new Point(16, 76),
                Font = UiTheme.Font(10.5f, FontStyle.Bold)
            });
            dgvProducts.Location = new Point(16, 100);
            dgvProducts.Size = new Size(650, 176);
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.CellDoubleClick += async (_, e) =>
            {
                if (e.RowIndex >= 0 &&
                    dgvProducts.Rows[e.RowIndex].DataBoundItem is ProductDto product)
                    await AddProductToCartByBarcodeAsync(product.Barcode);
            };
            Controls.Add(dgvProducts);

            Controls.Add(new Label
            {
                Text = "Giỏ hàng:",
                AutoSize = true,
                Location = new Point(16, 284),
                Font = UiTheme.Font(10.5f, FontStyle.Bold)
            });
            dgvCart.Location = new Point(16, 308);
            dgvCart.Size = new Size(650, 268);
            dgvCart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                             AnchorStyles.Left;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.ReadOnly = true;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Controls.Add(dgvCart);

            int x = 690;
            AddLabel("SĐT khách thân thiết:", x, 44);
            txtCustomerPhone.Location = new Point(x, 70);
            txtCustomerPhone.Size = new Size(220, 28);
            Controls.Add(txtCustomerPhone);

            btnFindCustomer.Text = "Tìm khách";
            btnFindCustomer.Location = new Point(x + 228, 69);
            btnFindCustomer.Size = new Size(100, 30);
            btnFindCustomer.Click += btnFindCustomer_Click;
            Controls.Add(btnFindCustomer);

            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(x, 108);
            lblCustomerName.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            Controls.Add(lblCustomerName);

            AddLabel("Hình thức thanh toán:", x, 148);
            cboPaymentMethod.Location = new Point(x, 174);
            cboPaymentMethod.Size = new Size(220, 28);
            cboPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPaymentMethod.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ" });
            cboPaymentMethod.SelectedIndex = 0;
            cboPaymentMethod.Visible = false;
            Controls.Add(cboPaymentMethod);

            // Nút phương thức thanh toán nhanh kèm phím tắt như docs:
            // Tiền mặt F8, Chuyển khoản F9, Thẻ F10. Vẫn ghi vào
            // cboPaymentMethod để payload checkout giữ nguyên.
            ConfigurePayButton(btnPayCash, "Tiền mặt\nF8", x, 0);
            ConfigurePayButton(btnPayTransfer, "Chuyển khoản\nF9", x + 112, 1);
            ConfigurePayButton(btnPayCard, "Thẻ POS\nF10", x + 224, 2);
            HighlightPayButton();

            AddLabel("TỔNG CỘNG:", x, 268);
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(x, 294);
            lblTotalAmount.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(192, 0, 0);
            Controls.Add(lblTotalAmount);

            AddLabel("Tiền khách đưa:", x, 350);
            txtCashReceived.Location = new Point(x, 376);
            txtCashReceived.Size = new Size(220, 28);
            txtCashReceived.Font = new Font("Segoe UI", 12);
            txtCashReceived.TextChanged += (_, _) => CalculateChange();
            Controls.Add(txtCashReceived);

            AddLabel("Tiền thừa:", x, 416);
            lblChange.Text = "0 đ";
            lblChange.AutoSize = true;
            lblChange.Location = new Point(x, 442);
            lblChange.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            Controls.Add(lblChange);

            btnCheckout.Text = "THANH TOÁN & IN HÓA ĐƠN (F12)";
            btnCheckout.Location = new Point(x, 492);
            btnCheckout.Size = new Size(328, 56);
            btnCheckout.BackColor = Color.FromArgb(0, 128, 0);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Click += btnCheckout_Click;
            Controls.Add(btnCheckout);

            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.Location = new Point(x, 556);
            btnClearCart.Size = new Size(328, 44);
            btnClearCart.BackColor = Color.FromArgb(192, 0, 0);
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnClearCart.FlatStyle = FlatStyle.Flat;
            btnClearCart.Click += (_, _) =>
            {
                _cart.Clear();
                UpdateCartDisplay();
                txtBarcode.Focus();
            };
            Controls.Add(btnClearCart);

            UiTheme.StyleGrid(dgvCart);
            UiTheme.StyleGrid(dgvProducts);
            UiTheme.StyleInput(txtBarcode);
            UiTheme.StyleInput(txtCustomerPhone);
            UiTheme.StyleInput(txtCashReceived);
            UiTheme.StyleButton(btnFindCustomer);
            UiTheme.StyleButton(btnScanBarcode, UiTheme.ButtonKind.Primary);
            UiTheme.StyleButton(btnCheckout, UiTheme.ButtonKind.Success);
            btnCheckout.Font = UiTheme.Font(13, FontStyle.Bold);
            UiTheme.StyleButton(btnClearCart, UiTheme.ButtonKind.Danger);
            lblTotalAmount.ForeColor = UiTheme.Danger;

            // Menu chuột phải trên giỏ: xóa dòng đang chọn / hủy giỏ.
            var cartMenu = new ContextMenuStrip { Font = UiTheme.Font(10) };
            var removeItem = new ToolStripMenuItem("Xóa dòng đang chọn");
            removeItem.Click += (_, _) => RemoveSelectedCartItem();
            cartMenu.Items.Add(removeItem);
            var clearItem = new ToolStripMenuItem("Hủy giỏ hàng");
            clearItem.Click += (_, _) =>
            {
                _cart.Clear();
                UpdateCartDisplay();
            };
            cartMenu.Items.Add(clearItem);
            dgvCart.ContextMenuStrip = cartMenu;

            cartPanel.SendToBack();
            payPanel.SendToBack();

            Resize += (_, _) => LayoutPos();
            LayoutPos();
        }

        // Bố cục co giãn 7:3 theo kích thước cửa sổ: phóng full màn
        // hình lưới và cột thanh toán vẫn cân đối, không để khoảng trống.
        private void LayoutPos()
        {
            if (_cartPanel == null || _payPanel == null || ClientSize.Width < 700)
                return;

            int margin = 8;
            int gap = 8;
            int contentWidth = ClientSize.Width - margin * 2 - gap;
            int cartWidth = (int)(contentWidth * 0.68);
            int payWidth = contentWidth - cartWidth;
            int height = ClientSize.Height - margin * 2;
            int payX = margin + cartWidth + gap;

            _cartPanel.SetBounds(margin, margin, cartWidth, height);
            _payPanel.SetBounds(payX, margin, payWidth, height);

            int innerX = margin + 8;
            int innerWidth = cartWidth - 16;
            txtBarcode.Width = Math.Max(240, innerWidth - 298);
            btnScanBarcode.Left = innerX + innerWidth - 100;
            dgvProducts.SetBounds(innerX, 100, innerWidth,
                Math.Max(140, (height - 320) / 2));
            int cartTop = dgvProducts.Bottom + 32;
            dgvCart.SetBounds(innerX, cartTop, innerWidth,
                Math.Max(120, margin + height - cartTop - 12));

            foreach (Control control in Controls)
            {
                if (control is Label label && label.Text == "Giỏ hàng:")
                    label.Location = new Point(innerX, dgvProducts.Bottom + 8);
                if (control is Label title && title.Text == "THANH TOÁN")
                    title.Location = new Point(payX + 8, 14);
            }

            int px = payX + 8;
            int pInner = payWidth - 16;
            foreach (Control control in Controls)
            {
                if (control == _payPanel || control == btnScanBarcode)
                    continue;
                if (control.Tag is not int)
                {
                    if (control.Left < 682)
                        continue;
                    control.Tag = control.Left - 690;
                }
                control.Left = px + (int)control.Tag;
            }
            txtCustomerPhone.Width = pInner - 108;
            btnFindCustomer.Left = px + pInner - 100;
            txtCashReceived.Width = pInner;
            int payBtnWidth = (pInner - 16) / 3;
            btnPayCash.SetBounds(px, 200, payBtnWidth, 52);
            btnPayTransfer.SetBounds(px + payBtnWidth + 8, 200, payBtnWidth, 52);
            btnPayCard.SetBounds(px + (payBtnWidth + 8) * 2, 200,
                pInner - (payBtnWidth + 8) * 2, 52);
            btnCheckout.SetBounds(px, margin + height - 116, pInner, 56);
            btnClearCart.SetBounds(px, margin + height - 52, pInner, 44);
        }

        private void ConfigurePayButton(Button button, string text, int x, int index)
        {
            button.Text = text;
            button.Location = new Point(x, 200);
            button.Size = new Size(104, 52);
            button.Click += (_, _) =>
            {
                cboPaymentMethod.SelectedIndex = index;
                HighlightPayButton();
            };
            Controls.Add(button);
        }

        private void HighlightPayButton()
        {
            var buttons = new[] { btnPayCash, btnPayTransfer, btnPayCard };
            for (int i = 0; i < buttons.Length; i++)
            {
                UiTheme.StyleButton(buttons[i],
                    i == cboPaymentMethod.SelectedIndex
                        ? UiTheme.ButtonKind.Primary
                        : UiTheme.ButtonKind.Secondary);
            }
        }

        private void RemoveSelectedCartItem()
        {
            if (dgvCart.CurrentRow?.DataBoundItem is CartItemDto item)
            {
                _cart.Remove(item);
                UpdateCartDisplay();
            }
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                AutoSize = true,
                Location = new Point(x, y),
                Font = new Font("Segoe UI", 11)
            });
        }

        private void SetupCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 70 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Tên Sản Phẩm",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "UnitPrice",
                HeaderText = "Đơn Giá",
                Width = 110,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "Quantity", HeaderText = "SL", Width = 60 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TotalPrice",
                HeaderText = "Thành Tiền",
                Width = 120,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
        }

        private void SetupProductGrid()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "Barcode", HeaderText = "Mã vạch", Width = 110 });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductName",
                HeaderText = "Tên Sản Phẩm",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Price",
                HeaderText = "Đơn Giá",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" }
            });
            dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "StockQuantity", HeaderText = "Tồn kho", Width = 80 });
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var products = await ApiClientService.Client
                    .GetFromJsonAsync<List<ProductDto>>("products");
                dgvProducts.DataSource =
                    new BindingSource { DataSource = products };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh sách sản phẩm mẫu: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormPOS_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F8:
                    cboPaymentMethod.SelectedIndex = 0;
                    HighlightPayButton();
                    e.Handled = true;
                    break;
                case Keys.F9:
                    cboPaymentMethod.SelectedIndex = 1;
                    HighlightPayButton();
                    e.Handled = true;
                    break;
                case Keys.F10:
                    cboPaymentMethod.SelectedIndex = 2;
                    HighlightPayButton();
                    e.Handled = true;
                    break;
                case Keys.F12:
                    e.Handled = true;
                    btnCheckout_Click(sender, e);
                    break;
            }
        }

        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter || string.IsNullOrWhiteSpace(txtBarcode.Text))
                return;

            e.Handled = true;
            e.SuppressKeyPress = true;
            var barcode = txtBarcode.Text.Trim();
            txtBarcode.Clear();
            await AddProductToCartByBarcodeAsync(barcode);
            txtBarcode.Focus();
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                var product = await ApiClientService.Client
                    .GetFromJsonAsync<ProductDto>(
                        $"ado-products/barcode/{Uri.EscapeDataString(barcode)}");
                if (product == null)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var existing = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
                int requested = (existing?.Quantity ?? 0) + 1;
                if (requested > product.StockQuantity)
                {
                    MessageBox.Show(
                        $"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!",
                        "Hết hàng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (existing != null)
                    existing.Quantity++;
                else
                {
                    _cart.Add(new CartItemDto
                    {
                        ProductId = product.ProductId,
                        ProductName = product.ProductName,
                        UnitPrice = product.Price,
                        Quantity = 1
                    });
                }
                UpdateCartDisplay();
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này, hoặc API chưa chạy!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnFindCustomer_Click(object? sender, EventArgs e)
        {
            var phone = txtCustomerPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone))
            {
                lblCustomerName.Text = "Khách vãng lai";
                return;
            }

            try
            {
                var result = await ApiClientService.Client
                    .GetFromJsonAsync<List<CustomerDto>>(
                        $"customers/search?keyword={Uri.EscapeDataString(phone)}");
                var customer = result?.FirstOrDefault(c => c.PhoneNumber == phone);
                lblCustomerName.Text = customer == null
                    ? "Không tìm thấy khách (sẽ báo lỗi khi thanh toán)"
                    : $"{customer.CustomerName} - Hạng {customer.MembershipRank} - {customer.RewardPoints} điểm";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tra cứu khách hàng: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCartDisplay()
        {
            if (dgvCart.DataSource == null)
                dgvCart.DataSource = _cart;
            _cart.ResetBindings();
            lblTotalAmount.Text = $"{_cart.Sum(x => x.TotalPrice):N0} đ";
            CalculateChange();
        }

        private void CalculateChange()
        {
            var total = _cart.Sum(x => x.TotalPrice);
            var cashText = txtCashReceived.Text.Replace(".", "").Replace(",", "").Trim();
            if (decimal.TryParse(cashText, out var cashReceived))
            {
                var change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnCheckout.Enabled = false;
            try
            {
                var orderRequest = new
                {
                    CashierUsername = SessionManager.CurrentUsername,
                    CustomerPhone = string.IsNullOrWhiteSpace(txtCustomerPhone.Text)
                        ? null : txtCustomerPhone.Text.Trim(),
                    PaymentMethod = cboPaymentMethod.SelectedItem?.ToString() ?? "Tiền mặt",
                    Items = _cart.Select(i => new
                    {
                        i.ProductId,
                        i.Quantity,
                        i.UnitPrice
                    }).ToList()
                };

                var response = await ApiClientService.Client
                    .PostAsJsonAsync("checkout", orderRequest);
                if (response.IsSuccessStatusCode)
                {
                    // Lấy mã hóa đơn vừa tạo để in/xuất ngay tại quầy.
                    int? newOrderId = null;
                    string newOrderCode = string.Empty;
                    try
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        using var doc = System.Text.Json.JsonDocument.Parse(json);
                        if (doc.RootElement.TryGetProperty("orderId", out var idElement))
                            newOrderId = idElement.GetInt32();
                        if (doc.RootElement.TryGetProperty("orderCode", out var codeElement))
                            newOrderCode = codeElement.GetString() ?? string.Empty;
                    }
                    catch
                    {
                        // Thanh toán đã thành công; lỗi đọc mã hóa đơn không
                        // được làm hỏng luồng bán hàng.
                    }

                    var printConfirm = MessageBox.Show(
                        $"Thanh toán thành công hóa đơn {newOrderCode}!\n\nIn hóa đơn ngay?",
                        "Thành công", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (printConfirm == DialogResult.Yes && newOrderId.HasValue)
                    {
                        var invoice = await ApiClientService.Client
                            .GetFromJsonAsync<OrderInvoiceDto>($"orders/{newOrderId.Value}");
                        if (invoice != null)
                            InvoicePrinter.ShowPrintPreview(invoice, this);
                    }

                    _cart.Clear();
                    UpdateCartDisplay();
                    txtCashReceived.Clear();
                    txtCustomerPhone.Clear();
                    lblCustomerName.Text = "Khách vãng lai";
                    txtBarcode.Focus();
                }
                else
                {
                    var message = await ApiClientService.ReadErrorMessageAsync(response);
                    MessageBox.Show("Thanh toán thất bại: " + message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheckout.Enabled = true;
            }
        }
    }

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    // Dùng chung cho FormPOS và FormProductManagement.
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal CostPrice { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int MinStockQuantity { get; set; }
        public bool IsLowStock { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
    }
}
