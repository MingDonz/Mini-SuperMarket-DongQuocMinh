namespace CleanHouse.WinForms
{
    // Buổi 4: Single-Form Shell (Left Sidebar + Top Header + Main Content),
    // nhúng Form con động và phân quyền giao diện theo Admin/Cashier/Warehouse.
    // Giao diện dựng bằng code để không phụ thuộc file Designer.
    public class FormMainShell : Form
    {
        private readonly Panel panelSidebar = new();
        private readonly Panel panelTopHeader = new();
        private readonly Panel panelMainContent = new();
        private readonly Label lblTitle = new();
        private readonly Label lblUserInfo = new();

        private readonly Button btnPOS = new();
        private readonly Button btnCategory = new();
        private readonly Button btnProduct = new();
        private readonly Button btnCustomer = new();
        private readonly Button btnReports = new();
        private readonly Button btnUserManage = new();
        private readonly Button btnLogout = new();

        private Form? _activeForm;
        private static readonly Color SidebarColor = Color.FromArgb(24, 30, 48);
        private static readonly Color ActiveColor = Color.FromArgb(41, 100, 180);

        public FormMainShell()
        {
            InitializeComponent();
            Load += FormMainShell_Load;
        }

        private void InitializeComponent()
        {
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho - Clean House";
            Size = new Size(1280, 720);
            MinimumSize = new Size(1024, 600);
            StartPosition = FormStartPosition.CenterScreen;

            // Main content (Fill) thêm trước, Header (Top), Sidebar (Left) sau
            // để Sidebar chiếm trọn chiều cao bên trái.
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            Controls.Add(panelMainContent);

            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Height = 60;
            panelTopHeader.BackColor = Color.White;
            Controls.Add(panelTopHeader);

            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(16, 16);
            panelTopHeader.Controls.Add(lblTitle);

            lblUserInfo.Font = new Font("Segoe UI", 10);
            lblUserInfo.AutoSize = true;
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.Location = new Point(760, 20);
            panelTopHeader.Controls.Add(lblUserInfo);

            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Width = 230;
            panelSidebar.BackColor = SidebarColor;
            Controls.Add(panelSidebar);

            var lblLogo = new Label
            {
                Text = "🛒 Clean House POS",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 18)
            };
            panelSidebar.Controls.Add(lblLogo);

            ConfigureNavButton(btnPOS, "🛒 Bán hàng (POS)", 80, btnPOS_Click);
            ConfigureNavButton(btnCategory, "📁 Quản lý Danh mục", 130, btnCategory_Click);
            ConfigureNavButton(btnProduct, "📦 Quản lý Sản phẩm", 180, btnProduct_Click);
            ConfigureNavButton(btnCustomer, "👥 Quản lý Khách hàng", 230, btnCustomer_Click);
            ConfigureNavButton(btnReports, "📊 Báo cáo Doanh thu", 280, btnReports_Click);
            ConfigureNavButton(btnUserManage, "🛡 Quản trị Tài khoản", 330, btnUserManage_Click);

            btnLogout.Text = "🚪 Đăng xuất";
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.ForeColor = Color.White;
            btnLogout.BackColor = SidebarColor;
            btnLogout.Font = new Font("Segoe UI", 11);
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.Size = new Size(230, 50);
            btnLogout.Location = new Point(0, 640);
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnLogout.Click += btnLogout_Click;
            panelSidebar.Controls.Add(btnLogout);
        }

        private void ConfigureNavButton(
            Button button, string text, int top, EventHandler onClick)
        {
            button.Text = text;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.ForeColor = Color.White;
            button.BackColor = SidebarColor;
            button.Font = new Font("Segoe UI", 11);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Size = new Size(230, 45);
            button.Location = new Point(0, top);
            button.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            button.Click += onClick;
            panelSidebar.Controls.Add(button);
        }

        private void FormMainShell_Load(object? sender, EventArgs e)
        {
            lblUserInfo.Text =
                $"Nhân viên: {SessionManager.CurrentUsername} | Vai trò: [{SessionManager.CurrentRole}]";
            lblUserInfo.Location = new Point(
                Math.Max(16, panelTopHeader.Width - lblUserInfo.Width - 16), 20);

            ApplyRolePermissions(SessionManager.CurrentRole);
            OpenDefaultScreenByRole(SessionManager.CurrentRole);
        }

        // Nhúng Form con vào panelMainContent, đóng Form cũ giải phóng bộ nhớ.
        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            _activeForm?.Close();
            HighlightActiveButton(senderButton);

            _activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // Ẩn nút chuyển form kiểu cũ (Buổi 1/2) khi đã ở trong Shell.
            HideControlByName(childForm, "btnSwitchCustomer");
            HideControlByName(childForm, "btnSwitchCategory");

            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(childForm);
            panelMainContent.Tag = childForm;
            lblTitle.Text = screenTitle;
            childForm.BringToFront();
            childForm.Show();
        }

        private static void HideControlByName(Control parent, string name)
        {
            foreach (Control control in parent.Controls)
            {
                if (control.Name == name)
                    control.Visible = false;
                if (control.HasChildren)
                    HideControlByName(control, name);
            }
        }

        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Control control in panelSidebar.Controls)
            {
                if (control is Button button && button != btnLogout)
                    button.BackColor = SidebarColor;
            }
            activeButton.BackColor = ActiveColor;
        }

        // RBAC lớp 1: ẩn/hiện nút Sidebar theo vai trò.
        private void ApplyRolePermissions(string role)
        {
            switch (role.ToUpperInvariant())
            {
                case "ADMIN":
                    btnPOS.Visible = true;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    btnCustomer.Visible = true;
                    btnReports.Visible = true;
                    btnUserManage.Visible = true;
                    break;

                case "CASHIER":
                    btnPOS.Visible = true;
                    btnCustomer.Visible = true;
                    btnCategory.Visible = false;
                    btnProduct.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    break;

                case "WAREHOUSE":
                    btnPOS.Visible = false;
                    btnCustomer.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnCategory.Visible = true;
                    btnProduct.Visible = true;
                    break;

                default:
                    MessageBox.Show("Tài khoản chưa được cấp quyền hạn hợp lệ!",
                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.Cancel;
                    Close();
                    break;
            }
        }

        private void OpenDefaultScreenByRole(string role)
        {
            switch (role.ToUpperInvariant())
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(),
                        "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
                    break;
                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(),
                        "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
                    break;
                case "CASHIER":
                    OpenChildForm(new FormPOS(),
                        "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                    break;
            }
        }

        private void btnCategory_Click(object? sender, EventArgs e) =>
            OpenChildForm(new FormCategoryManagement(),
                "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);

        private void btnPOS_Click(object? sender, EventArgs e) =>
            OpenChildForm(new FormPOS(),
                "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);

        private void btnProduct_Click(object? sender, EventArgs e) =>
            OpenChildForm(new FormProductManagement(),
                "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);

        private void btnCustomer_Click(object? sender, EventArgs e) =>
            OpenChildForm(new FormCustomerManagement(),
                "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);

        private void btnReports_Click(object? sender, EventArgs e)
        {
            // RBAC lớp 2 (Defense-in-Depth): chặn ngay ở sự kiện bấm nút,
            // ngoài việc ẩn nút và chặn ở API ReportsController.
            if (!string.Equals(SessionManager.CurrentRole, "Admin",
                    StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của cửa hàng!",
                    "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormQuickReport(),
                "BÁO CÁO DOANH THU & HIỆU SUẤT", btnReports);
        }

        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            if (!string.Equals(SessionManager.CurrentRole, "Admin",
                    StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không có quyền quản trị tài khoản!",
                    "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormUserManagement(),
                "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất phiên làm việc?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
                return;

            SessionManager.Clear();
            // Program.cs nhận Retry và mở lại FormLogin.
            DialogResult = DialogResult.Retry;
            Close();
        }
    }
}
