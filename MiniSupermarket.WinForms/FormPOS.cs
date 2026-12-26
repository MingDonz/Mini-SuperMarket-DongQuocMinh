using System.Net.Http;
using System.Net.Http.Json;

namespace CleanHouse.WinForms
{
    // Buổi 4: màn hình POS (Cashier/Admin). Quét barcode gọi API ADO.NET
    // GET /api/ado-products/barcode/{barcode} (Buổi 5 - Tiết 2),
    // thanh toán POST /api/checkout trong SqlTransaction (Tiết 5).
    public class FormPOS : Form
    {
        private readonly List<CartItemDto> _cart = new();

        private readonly TextBox txtBarcode = new();
        private readonly DataGridView dgvCart = new();
        private readonly TextBox txtCustomerPhone = new();
        private readonly Label lblCustomerName = new();
        private readonly Label lblTotalAmount = new();
        private readonly TextBox txtCashReceived = new();
        private readonly Label lblChange = new();
        private readonly ComboBox cboPaymentMethod = new();
        private readonly Button btnCheckout = new();
        private readonly Button btnClearCart = new();
        private readonly Button btnFindCustomer = new();

        public FormPOS()
        {
            InitializeComponent();
            SetupCartGrid();
            UpdateCartDisplay();
        }

        private void InitializeComponent()
        {
            Text = "Bán hàng POS";
            Size = new Size(1050, 660);
            KeyPreview = true;
            KeyDown += FormPOS_KeyDown;

            var lblBarcode = new Label
            {
                Text = "Quét mã vạch (Enter):",
                AutoSize = true,
                Location = new Point(16, 18),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            Controls.Add(lblBarcode);

            txtBarcode.Location = new Point(190, 14);
            txtBarcode.Size = new Size(320, 28);
            txtBarcode.Font = new Font("Segoe UI", 12);
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            Controls.Add(txtBarcode);

            dgvCart.Location = new Point(16, 56);
            dgvCart.Size = new Size(650, 520);
            dgvCart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                             AnchorStyles.Left | AnchorStyles.Right;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.ReadOnly = true;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Controls.Add(dgvCart);

            int x = 690;
            AddLabel("SĐT khách thân thiết:", x, 18);
            txtCustomerPhone.Location = new Point(x, 44);
            txtCustomerPhone.Size = new Size(220, 28);
            Controls.Add(txtCustomerPhone);

            btnFindCustomer.Text = "Tìm khách";
            btnFindCustomer.Location = new Point(x + 228, 43);
            btnFindCustomer.Size = new Size(100, 30);
            btnFindCustomer.Click += btnFindCustomer_Click;
            Controls.Add(btnFindCustomer);

            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(x, 82);
            lblCustomerName.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            Controls.Add(lblCustomerName);

            AddLabel("Hình thức thanh toán:", x, 122);
            cboPaymentMethod.Location = new Point(x, 148);
            cboPaymentMethod.Size = new Size(220, 28);
            cboPaymentMethod.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPaymentMethod.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ" });
            cboPaymentMethod.SelectedIndex = 0;
            Controls.Add(cboPaymentMethod);

            AddLabel("Tổng tiền:", x, 196);
            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(x, 222);
            lblTotalAmount.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.FromArgb(192, 0, 0);
            Controls.Add(lblTotalAmount);

            AddLabel("Tiền khách đưa:", x, 278);
            txtCashReceived.Location = new Point(x, 304);
            txtCashReceived.Size = new Size(220, 28);
            txtCashReceived.Font = new Font("Segoe UI", 12);
            txtCashReceived.TextChanged += (_, _) => CalculateChange();
            Controls.Add(txtCashReceived);

            AddLabel("Tiền thừa:", x, 344);
            lblChange.Text = "0 đ";
            lblChange.AutoSize = true;
            lblChange.Location = new Point(x, 370);
            lblChange.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            Controls.Add(lblChange);

            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.Location = new Point(x, 430);
            btnCheckout.Size = new Size(328, 56);
            btnCheckout.BackColor = Color.FromArgb(0, 128, 0);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Click += btnCheckout_Click;
            Controls.Add(btnCheckout);

            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.Location = new Point(x, 498);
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

        private void FormPOS_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F9)
            {
                e.Handled = true;
                btnCheckout_Click(sender, e);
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
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart;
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
                    MessageBox.Show("Thanh toán thành công và đã in hóa đơn!",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
