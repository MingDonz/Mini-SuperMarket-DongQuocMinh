using System.Net.Http;
using System.Net.Http.Json;

namespace CleanHouse.WinForms
{
    // Buổi 4: quản trị tài khoản & phân quyền (chỉ Admin).
    public class FormUserManagement : Form
    {
        private readonly DataGridView dgvUsers = new();
        private readonly TextBox txtUsername = new();
        private readonly TextBox txtFullName = new();
        private readonly TextBox txtPassword = new();
        private readonly ComboBox cboRole = new();
        private int _selectedUserId;

        public FormUserManagement()
        {
            InitializeComponent();
            Load += async (_, _) => await LoadUsersAsync();
        }

        private void InitializeComponent()
        {
            Text = "Quản trị Tài khoản";
            Size = new Size(1050, 660);
            BackColor = UiTheme.Background;
            Controls.Add(UiTheme.SectionTitle("PHÂN QUYỀN & TÀI KHOẢN", 16, 14));

            dgvUsers.Location = new Point(16, 48);
            dgvUsers.Size = new Size(650, 568);
            dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                              AnchorStyles.Left | AnchorStyles.Right;
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            SetupUserGrid();
            dgvUsers.CellClick += dgvUsers_CellClick;
            Controls.Add(dgvUsers);

            int x = 690;
            var detailPanel = UiTheme.Card(678, 40, 364, 576);
            detailPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            Controls.Add(detailPanel);
            detailPanel.SendToBack();
            Controls.Add(UiTheme.SectionTitle("CHI TIẾT & SỬA ĐỔI", x, 54));
            int y = 92;
            AddField("Tên đăng nhập:", txtUsername, x, ref y);
            AddField("Họ và tên:", txtFullName, x, ref y);
            AddField("Mật khẩu:", txtPassword, x, ref y);
            txtPassword.UseSystemPasswordChar = true;

            Controls.Add(new Label
            {
                Text = "Vai trò:",
                AutoSize = true,
                Location = new Point(x, y),
                Font = new Font("Segoe UI", 10)
            });
            cboRole.Location = new Point(x + 130, y - 4);
            cboRole.Size = new Size(200, 28);
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;
            Controls.Add(cboRole);
            y += 52;

            var btnAddUser = AddButton("Tạo tài khoản", x, y, 160);
            btnAddUser.Click += btnAddUser_Click;
            var btnLoad = AddButton("Tải lại", x + 170, y, 160);
            btnLoad.Click += async (_, _) => await LoadUsersAsync();
            y += 48;

            var btnResetPassword = AddButton("Đặt lại mật khẩu", x, y, 160);
            btnResetPassword.Click += btnResetPassword_Click;
            var btnToggleLock = AddButton("Khóa / Mở khóa", x + 170, y, 160);
            btnToggleLock.Click += btnToggleLock_Click;

            UiTheme.StyleGrid(dgvUsers);
            foreach (var input in new Control[]
                     { txtUsername, txtFullName, txtPassword, cboRole })
                UiTheme.StyleInput(input);
            UiTheme.StyleButton(btnAddUser, UiTheme.ButtonKind.Primary);
            UiTheme.StyleButton(btnLoad);
            UiTheme.StyleButton(btnResetPassword, UiTheme.ButtonKind.Success);
            UiTheme.StyleButton(btnToggleLock, UiTheme.ButtonKind.Danger);

            // Menu chuột phải đơn giản như docs màn hình Phân quyền.
            var menu = new ContextMenuStrip { Font = UiTheme.Font(10) };
            var detailItem = new ToolStripMenuItem("Xem chi tiết");
            detailItem.Click += (_, _) => txtFullName.Focus();
            menu.Items.Add(detailItem);
            var editItem = new ToolStripMenuItem("Sửa người dùng");
            editItem.Click += (_, _) => txtFullName.Focus();
            menu.Items.Add(editItem);
            var resetItem = new ToolStripMenuItem("Reset mật khẩu");
            resetItem.Click += (_, _) => btnResetPassword.PerformClick();
            menu.Items.Add(resetItem);
            var disableItem = new ToolStripMenuItem("Vô hiệu hóa / Kích hoạt");
            disableItem.Click += (_, _) => btnToggleLock.PerformClick();
            menu.Items.Add(disableItem);
            dgvUsers.ContextMenuStrip = menu;
            dgvUsers.CellMouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    dgvUsers.ClearSelection();
                    dgvUsers.Rows[e.RowIndex].Selected = true;
                    dgvUsers.CurrentCell =
                        dgvUsers.Rows[e.RowIndex].Cells[Math.Max(0, e.ColumnIndex)];
                    dgvUsers_CellClick(dgvUsers,
                        new DataGridViewCellEventArgs(e.ColumnIndex, e.RowIndex));
                }
            };
        }

        // Đúng sáu cột bảng Users theo docs; mật khẩu chỉ hiện dấu hoa thị,
        // IsActive là checkbox. API không trả PasswordHash thật.
        private void SetupUserGrid()
        {
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.Columns.Clear();
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "UserId", HeaderText = "UserId", Width = 70 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "Username", HeaderText = "Username", Width = 130 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "PasswordMask", HeaderText = "Password", Width = 110 });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "FullName",
                HeaderText = "Full Name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
                { DataPropertyName = "Role", HeaderText = "Role", Width = 110 });
            dgvUsers.Columns.Add(new DataGridViewCheckBoxColumn
                { DataPropertyName = "IsActive", HeaderText = "IsActive", Width = 80 });
        }

        private void AddField(string label, TextBox input, int x, ref int y)
        {
            Controls.Add(new Label
            {
                Text = label,
                AutoSize = true,
                Location = new Point(x, y),
                Font = new Font("Segoe UI", 10)
            });
            input.Location = new Point(x + 130, y - 4);
            input.Size = new Size(200, 28);
            Controls.Add(input);
            y += 42;
        }

        private Button AddButton(string text, int x, int y, int width)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 38),
                Font = new Font("Segoe UI", 10)
            };
            Controls.Add(button);
            return button;
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var users = await ApiClientService.Client
                    .GetFromJsonAsync<List<UserDto>>("users");
                dgvUsers.DataSource = users;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (dgvUsers.Rows[e.RowIndex].DataBoundItem is not UserDto user)
                return;

            _selectedUserId = user.UserId;
            txtUsername.Text = user.Username;
            txtFullName.Text = user.FullName;
            cboRole.SelectedItem = user.Role;
            txtPassword.Clear();
        }

        private async void btnAddUser_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Tên đăng nhập, họ tên và mật khẩu không được trống!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var newUser = new
                {
                    Username = txtUsername.Text.Trim(),
                    Password = txtPassword.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
                };
                var response = await ApiClientService.Client
                    .PostAsJsonAsync("users", newUser);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Tạo tài khoản mới thành công!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                    txtUsername.Clear();
                    txtPassword.Clear();
                    txtFullName.Clear();
                    _selectedUserId = 0;
                }
                else
                {
                    MessageBox.Show("Tạo tài khoản thất bại: " +
                        await ApiClientService.ReadErrorMessageAsync(response),
                        "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Hãy chọn tài khoản cần đặt lại mật khẩu!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtPassword.Text.Trim().Length < 6)
            {
                MessageBox.Show("Nhập mật khẩu mới từ 6 ký tự vào ô Mật khẩu!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var response = await ApiClientService.Client.PostAsJsonAsync(
                    $"users/{_selectedUserId}/reset-password",
                    new { NewPassword = txtPassword.Text.Trim() });
                MessageBox.Show(response.IsSuccessStatusCode
                        ? "Đã đặt lại mật khẩu!"
                        : "Đặt lại mật khẩu thất bại: " +
                          await ApiClientService.ReadErrorMessageAsync(response),
                    "Thông báo", MessageBoxButtons.OK,
                    response.IsSuccessStatusCode
                        ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                if (response.IsSuccessStatusCode)
                    txtPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnToggleLock_Click(object? sender, EventArgs e)
        {
            if (_selectedUserId <= 0)
            {
                MessageBox.Show("Hãy chọn tài khoản cần khóa/mở khóa!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var response = await ApiClientService.Client.PutAsync(
                    $"users/{_selectedUserId}/toggle-lock", null);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Đã khóa/mở khóa tài khoản!",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                }
                else
                {
                    MessageBox.Show("Thao tác thất bại: " +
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
    }

    public class UserDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public string PasswordMask => "********";
    }
}
