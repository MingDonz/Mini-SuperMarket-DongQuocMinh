namespace CleanHouse.WinForms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            Text = "Đăng nhập - Clean House POS";
            AcceptButton = btnLogin;
            txtPass.UseSystemPasswordChar = true;

            ApplyLoginUi();
        }

        // Giao diện đăng nhập theo theme chung: nền tối như Sidebar,
        // thẻ trắng ở giữa, nhãn nằm trên ô nhập để không bị che chữ.
        // Chỉ đổi trình bày, giữ nguyên logic đăng nhập và control Designer.
        private void ApplyLoginUi()
        {
            ClientSize = new Size(560, 620);
            MinimumSize = new Size(560, 620);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UiTheme.Sidebar;
            Font = UiTheme.Font(10.5f);

            var card = UiTheme.Card(70, 70, 420, 480);
            Controls.Add(card);
            card.SendToBack();

            // Dải thương hiệu ở đầu thẻ: nền nhấn, chữ trắng, vạch trang trí dưới.
            var headerBand = new Panel
            {
                Location = new Point(70, 70),
                Size = new Size(420, 118),
                BackColor = UiTheme.Accent
            };
            Controls.Add(headerBand);
            headerBand.BringToFront();

            var lblBrand = new Label
            {
                Text = "Clean House",
                AutoSize = false,
                Size = new Size(420, 42),
                Location = new Point(70, 92),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = UiTheme.Font(25, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = UiTheme.Accent
            };
            Controls.Add(lblBrand);
            lblBrand.BringToFront();

            var lblSub = new Label
            {
                Text = "POS & Inventory",
                AutoSize = false,
                Size = new Size(420, 24),
                Location = new Point(70, 138),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = UiTheme.Font(11),
                ForeColor = Color.FromArgb(219, 234, 254),
                BackColor = UiTheme.Accent
            };
            Controls.Add(lblSub);
            lblSub.BringToFront();

            var accentLine = new Panel
            {
                Location = new Point(70, 188),
                Size = new Size(420, 5),
                BackColor = UiTheme.Success
            };
            Controls.Add(accentLine);
            accentLine.BringToFront();

            // Hai nhãn Designer cũ: đổi chữ và đưa lên trên ô nhập.
            var labels = Controls.OfType<Label>()
                .Where(l => l != lblBrand && l != lblSub)
                .OrderBy(l => l.Top)
                .ToList();
            if (labels.Count >= 1)
                ConfigureFieldLabel(labels[0], "Tài khoản", 216);
            if (labels.Count >= 2)
                ConfigureFieldLabel(labels[1], "Mật khẩu", 304);

            txtUser.Location = new Point(110, 244);
            txtUser.Size = new Size(340, 36);
            txtUser.PlaceholderText = "Nhập tên đăng nhập";
            UiTheme.StyleInput(txtUser);
            txtUser.BringToFront();

            txtPass.Location = new Point(110, 332);
            txtPass.Size = new Size(340, 36);
            txtPass.PlaceholderText = "Nhập mật khẩu";
            UiTheme.StyleInput(txtPass);
            txtPass.BringToFront();

            var chkShowPassword = new CheckBox
            {
                Text = "Hiện mật khẩu",
                AutoSize = true,
                Location = new Point(110, 382),
                Font = UiTheme.Font(10),
                ForeColor = UiTheme.Text,
                BackColor = UiTheme.Surface
            };
            chkShowPassword.CheckedChanged += (_, _) =>
                txtPass.UseSystemPasswordChar = !chkShowPassword.Checked;
            Controls.Add(chkShowPassword);
            chkShowPassword.BringToFront();

            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.Location = new Point(110, 424);
            btnLogin.Size = new Size(340, 48);
            UiTheme.StyleButton(btnLogin, UiTheme.ButtonKind.Primary);
            btnLogin.Font = UiTheme.Font(12, FontStyle.Bold);
            btnLogin.BringToFront();

            var lblFooter = new Label
            {
                Text = "Hệ thống quản lý bán lẻ & tồn kho",
                AutoSize = false,
                Size = new Size(420, 22),
                Location = new Point(70, 574),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = UiTheme.Font(9.5f),
                ForeColor = Color.FromArgb(148, 163, 184),
                BackColor = UiTheme.Sidebar
            };
            Controls.Add(lblFooter);
            lblFooter.BringToFront();

            txtUser.Focus();
        }

        private static void ConfigureFieldLabel(Label label, string text, int y)
        {
            label.Text = text;
            label.AutoSize = false;
            label.Size = new Size(340, 24);
            label.Location = new Point(110, y);
            label.Font = UiTheme.Font(10.5f, FontStyle.Bold);
            label.ForeColor = UiTheme.Text;
            label.BackColor = UiTheme.Surface;
            label.BringToFront();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!",
                    "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                // POST /api/auth/login, kiểm tra bảng Users trong SQL Server.
                if (await ApiClientService.LoginAsync(username, password))
                {
                    // Program.cs mở FormMainShell theo vai trò trong SessionManager.
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Sai tài khoản, mật khẩu hoặc tài khoản đã bị khóa!",
                        "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối đến Server (kiểm tra API đang chạy ở https://localhost:7257): "
                    + ex.Message,
                    "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }
    }
}
