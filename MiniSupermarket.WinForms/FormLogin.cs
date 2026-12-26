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

            // Giao diện docs: nền xám nhạt, thẻ trắng, nút chính màu nhấn.
            BackColor = UiTheme.Background;
            Font = UiTheme.Font(10.5f);
            UiTheme.StyleInput(txtUser);
            UiTheme.StyleInput(txtPass);
            UiTheme.StyleButton(btnLogin, UiTheme.ButtonKind.Primary);
            btnLogin.Text = "ĐĂNG NHẬP";
            btnLogin.Height = Math.Max(btnLogin.Height, 40);
            foreach (Control control in Controls)
            {
                if (control is Label label)
                {
                    label.Font = UiTheme.Font(10.5f, FontStyle.Bold);
                    label.ForeColor = UiTheme.Text;
                }
            }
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
