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
        private readonly Label lblBreadcrumb = new();
        private readonly Label lblClock = new();
        private readonly Label lblUserInfo = new();
        private readonly Label lblSidebarUser = new();
        private readonly System.Windows.Forms.Timer _clockTimer = new();

        private readonly Button btnPOS = new();
        private readonly Button btnCategory = new();
        private readonly Button btnProduct = new();
        private readonly Button btnCustomer = new();
        private readonly Button btnInvoices = new();
        private readonly Button btnGoodsReceipt = new();
        private readonly Button btnReports = new();
        private readonly Button btnUserManage = new();
        private readonly Button btnLogout = new();

        private Form? _activeForm;
        private static readonly Color SidebarColor = UiTheme.Sidebar;
        private static readonly Color ActiveColor = UiTheme.Accent;

        public FormMainShell()
        {
            InitializeComponent();
            Load += FormMainShell_Load;
        }

        private void InitializeComponent()
        {
            Text = "Clean House POS & Inventory";
            Size = new Size(1280, 720);
            BackColor = UiTheme.Background;
            KeyPreview = true;
            KeyDown += FormMainShell_KeyDown;
            MinimumSize = new Size(1024, 600);
            StartPosition = FormStartPosition.CenterScreen;

            // Main content (Fill) thêm trước, Header (Top), Sidebar (Left) sau
            // để Sidebar chiếm trọn chiều cao bên trái.
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.BackColor = UiTheme.Background;
            Controls.Add(panelMainContent);

            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Height = 60;
            panelTopHeader.BackColor = Color.White;
            Controls.Add(panelTopHeader);

            // Header theo docs: breadcrumb Trang chủ > phân hệ + đồng hồ thời gian thực.
            lblBreadcrumb.Text = "Trang chủ";
            lblBreadcrumb.Font = UiTheme.Font(9.5f);
            lblBreadcrumb.ForeColor = UiTheme.Muted;
            lblBreadcrumb.AutoSize = true;
            lblBreadcrumb.Location = new Point(16, 6);
            panelTopHeader.Controls.Add(lblBreadcrumb);

            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            lblTitle.Font = UiTheme.Font(14, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.Sidebar;
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(16, 24);
            panelTopHeader.Controls.Add(lblTitle);

            lblClock.Font = UiTheme.Font(10, FontStyle.Bold);
            lblClock.ForeColor = UiTheme.Muted;
            lblClock.AutoSize = true;
            lblClock.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblClock.Location = new Point(880, 6);
            panelTopHeader.Controls.Add(lblClock);
            _clockTimer.Interval = 1000;
            _clockTimer.Tick += (_, _) => UpdateClock();
            _clockTimer.Start();
            UpdateClock();

            lblUserInfo.Font = UiTheme.Font(10);
            lblUserInfo.AutoSize = true;
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.Location = new Point(760, 32);
            panelTopHeader.Controls.Add(lblUserInfo);

            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Width = 230;
            panelSidebar.BackColor = SidebarColor;
            Controls.Add(panelSidebar);

            var lblLogo = new Label
            {
                Text = "Clean House",
                ForeColor = Color.White,
                Font = UiTheme.Font(16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(16, 16)
            };
            var lblLogoSub = new Label
            {
                Text = "POS & Inventory",
                ForeColor = Color.FromArgb(148, 163, 184),
                Font = UiTheme.Font(9.5f),
                AutoSize = true,
                Location = new Point(17, 46)
            };
            panelSidebar.Controls.Add(lblLogoSub);
            panelSidebar.Controls.Add(lblLogo);

            // Đường nhấn xanh lá dưới thương hiệu, cùng ngôn ngữ với
            // dải header của Form đăng nhập.
            var pnlBrandLine = new Panel
            {
                BackColor = UiTheme.Success,
                Size = new Size(230, 3),
                Location = new Point(0, 74),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            panelSidebar.Controls.Add(pnlBrandLine);

            ConfigureNavButton(btnPOS, "Thu ngân (POS)  F1", 84, btnPOS_Click);
            ConfigureNavButton(btnCategory, "Danh mục  F2", 132, btnCategory_Click);
            ConfigureNavButton(btnProduct, "Sản phẩm & Kho  F3", 180, btnProduct_Click);
            ConfigureNavButton(btnCustomer, "Khách hàng  F4", 228, btnCustomer_Click);
            ConfigureNavButton(btnReports, "Báo cáo  F5", 276, btnReports_Click);
            ConfigureNavButton(btnUserManage, "Tài khoản & Cài đặt  F6", 324, btnUserManage_Click);
            ConfigureNavButton(btnInvoices, "Hóa đơn  F7", 372, btnInvoices_Click);
            ConfigureNavButton(btnGoodsReceipt, "Nhập kho", 420, btnGoodsReceipt_Click);

            // Thông tin nhân viên ở đáy Sidebar như docs MainForm.
            lblSidebarUser.ForeColor = Color.FromArgb(203, 213, 225);
            lblSidebarUser.Font = UiTheme.Font(9.5f);
            lblSidebarUser.AutoSize = false;
            lblSidebarUser.Size = new Size(202, 44);
            lblSidebarUser.Location = new Point(16, 556);
            lblSidebarUser.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            panelSidebar.Controls.Add(lblSidebarUser);

            btnLogout.Text = "Đăng xuất";
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.ForeColor = Color.White;
            btnLogout.BackColor = SidebarColor;
            btnLogout.Font = UiTheme.Font(11);
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.Padding = new Padding(16, 0, 0, 0);
            btnLogout.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Size = new Size(230, 48);
            btnLogout.Location = new Point(0, 612);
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
            button.Font = UiTheme.Font(10.5f);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(16, 0, 0, 0);
            button.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover;
            button.Cursor = Cursors.Hand;
            button.Size = new Size(230, 48);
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
                Math.Max(16, panelTopHeader.Width - lblUserInfo.Width - 16), 32);
            lblSidebarUser.Text =
                $"{SessionManager.CurrentFullName}\n{SessionManager.CurrentUsername} · {SessionManager.CurrentRole}";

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

            // Form Designer cũ (Danh mục/Khách hàng) nhận giao diện docs
            // qua lớp UiTheme, không đổi handler hay cấu trúc của chúng.
            if (childForm is FormCategoryManagement)
                UiTheme.ApplyToLegacyForm(childForm, "F2");
            else if (childForm is FormCustomerManagement)
                UiTheme.ApplyToLegacyForm(childForm, "F6");
            else
                childForm.BackColor = UiTheme.Background;

            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(childForm);
            panelMainContent.Tag = childForm;
            lblTitle.Text = screenTitle;
            lblBreadcrumb.Text = "Trang chủ  >  " + BreadcrumbFor(senderButton);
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
                    btnInvoices.Visible = true;
                    btnGoodsReceipt.Visible = true;
                    break;

                case "CASHIER":
                    btnPOS.Visible = true;
                    btnCustomer.Visible = true;
                    btnCategory.Visible = false;
                    btnProduct.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnInvoices.Visible = true;
                    btnGoodsReceipt.Visible = false;
                    break;

                case "WAREHOUSE":
                    btnPOS.Visible = false;
                    btnCustomer.Visible = false;
                    btnReports.Visible = false;
                    btnUserManage.Visible = false;
                    btnInvoices.Visible = false;
                    btnGoodsReceipt.Visible = true;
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

            LayoutNavButtons();
        }

        // Xếp lại các nút điều hướng đang hiển thị sát nhau từ dưới
        // thương hiệu, để vai trò ít nút (Cashier/Warehouse) không bị
        // khoảng trống của nút đã ẩn làm giãn cách.
        private void LayoutNavButtons()
        {
            Button[] ordered =
            {
                btnPOS, btnCategory, btnProduct, btnCustomer,
                btnReports, btnUserManage, btnInvoices, btnGoodsReceipt
            };

            int top = 92;
            foreach (Button button in ordered)
            {
                if (!button.Visible)
                    continue;
                button.Location = new Point(0, top);
                top += button.Height + 4;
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

        private void UpdateClock()
        {
            lblClock.Text = DateTime.Now.ToString("dd/MM/yyyy  HH:mm:ss");
            lblClock.Location = new Point(
                Math.Max(16, panelTopHeader.Width - lblClock.Width - 16), 6);
        }

        private string BreadcrumbFor(Button button)
        {
            if (button == btnPOS) return "POS";
            if (button == btnCategory) return "Danh mục";
            if (button == btnProduct) return "Sản phẩm";
            if (button == btnCustomer) return "Khách hàng";
            if (button == btnInvoices) return "Hóa đơn";
            if (button == btnGoodsReceipt) return "Nhập kho";
            if (button == btnReports) return "Báo cáo";
            if (button == btnUserManage) return "Tài khoản & Cài đặt";
            return "Trang chủ";
        }

        // Phím tắt điều hướng F1-F7, chỉ mở màn hình vai trò được phép thấy.
        private void FormMainShell_KeyDown(object? sender, KeyEventArgs e)
        {
            Button? target = e.KeyCode switch
            {
                Keys.F1 => btnPOS,
                Keys.F2 => btnCategory,
                Keys.F3 => btnProduct,
                Keys.F4 => btnCustomer,
                Keys.F5 => btnReports,
                Keys.F6 => btnUserManage,
                Keys.F7 => btnInvoices,
                _ => null
            };
            if (target == null || !target.Visible)
                return;
            // F2/F6 trong Form Danh mục/Khách hàng là phím Thêm mới của
            // chính Form đó, không cướp phím khi đang ở đúng màn hình ấy.
            if ((e.KeyCode == Keys.F2 &&
                    (_activeForm is FormCategoryManagement ||
                     _activeForm is FormProductManagement)) ||
                (e.KeyCode == Keys.F6 && _activeForm is FormCustomerManagement))
                return;
            e.Handled = true;
            target.PerformClick();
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

        private void btnInvoices_Click(object? sender, EventArgs e)
        {
            // Thu ngân và Admin được xem hóa đơn; API lọc tiếp theo
            // CashierUsername nên thu ngân chỉ thấy hóa đơn của mình.
            if (!string.Equals(SessionManager.CurrentRole, "Admin",
                    StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(SessionManager.CurrentRole, "Cashier",
                    StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không có quyền xem hóa đơn bán hàng!",
                    "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormInvoiceManagement(),
                "HÓA ĐƠN BÁN HÀNG", btnInvoices);
        }

        private void btnGoodsReceipt_Click(object? sender, EventArgs e)
        {
            // RBAC lớp 2: chỉ Admin/Warehouse được nhập kho.
            if (!string.Equals(SessionManager.CurrentRole, "Admin",
                    StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(SessionManager.CurrentRole, "Warehouse",
                    StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không có quyền nhập kho!",
                    "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            OpenChildForm(new FormGoodsReceiptManagement(),
                "QUẢN LÝ NHẬP KHO & PHIẾU NHẬP", btnGoodsReceipt);
        }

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
