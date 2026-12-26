namespace CleanHouse.WinForms
{
    // Hệ thống giao diện dùng chung theo docs UI/UX Client WinForms:
    // Sidebar tối màu, Header sáng, vùng làm việc xám nhạt, một màu nhấn chính,
    // màu ngữ nghĩa chỉ dùng cho trạng thái (thành công/cảnh báo/nguy hiểm/VIP).
    // Chỉ là lớp trình bày: không đổi cấu trúc, endpoint hay logic nghiệp vụ.
    public static class UiTheme
    {
        public static readonly Color Sidebar = Color.FromArgb(24, 32, 48);
        public static readonly Color SidebarHover = Color.FromArgb(35, 46, 68);
        public static readonly Color Accent = Color.FromArgb(41, 100, 180);
        public static readonly Color Background = Color.FromArgb(244, 245, 247);
        public static readonly Color Surface = Color.White;
        public static readonly Color Border = Color.FromArgb(214, 219, 227);
        public static readonly Color Text = Color.FromArgb(31, 41, 55);
        public static readonly Color Muted = Color.FromArgb(100, 116, 139);
        public static readonly Color Success = Color.FromArgb(22, 128, 57);
        public static readonly Color Warning = Color.FromArgb(217, 119, 6);
        public static readonly Color Danger = Color.FromArgb(192, 38, 38);
        public static readonly Color LowStockRow = Color.FromArgb(255, 243, 224);
        public static readonly Color OutOfStockRow = Color.FromArgb(254, 226, 226);
        public static readonly Color VipRow = Color.FromArgb(237, 233, 255);

        public static Font Font(float size, FontStyle style = FontStyle.Regular) =>
            new("Segoe UI", size, style);

        public enum ButtonKind { Primary, Success, Danger, Secondary, Ghost }

        public static void StyleButton(Button button, ButtonKind kind = ButtonKind.Secondary)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = kind == ButtonKind.Secondary ? 1 : 0;
            button.FlatAppearance.BorderColor = Border;
            button.Font = Font(10, kind == ButtonKind.Secondary
                ? FontStyle.Regular : FontStyle.Bold);
            button.Cursor = Cursors.Hand;
            button.BackColor = kind switch
            {
                ButtonKind.Primary => Accent,
                ButtonKind.Success => Success,
                ButtonKind.Danger => Danger,
                ButtonKind.Ghost => Surface,
                _ => Surface
            };
            button.ForeColor = kind == ButtonKind.Secondary || kind == ButtonKind.Ghost
                ? Text : Color.White;
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.GridColor = Border;
            grid.Font = Font(10);
            grid.RowHeadersVisible = false;
            grid.AllowUserToResizeRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Sidebar,
                ForeColor = Color.White,
                Font = Font(10, FontStyle.Bold),
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                SelectionBackColor = Sidebar,
                SelectionForeColor = Color.White
            };
            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Surface,
                ForeColor = Text,
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Text,
                Padding = new Padding(4, 2, 4, 2)
            };
            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(248, 250, 252),
                SelectionBackColor = Color.FromArgb(219, 234, 254),
                SelectionForeColor = Text
            };
            grid.RowTemplate.Height = 30;
            grid.EnableHeadersVisualStyles = false;
            grid.DataError += (_, e) => e.ThrowException = false;
        }

        public static void StyleInput(Control input)
        {
            input.Font = Font(10.5f);
            input.BackColor = Surface;
            input.ForeColor = Text;
            if (input is TextBox textBox)
                textBox.BorderStyle = BorderStyle.FixedSingle;
            if (input is ComboBox comboBox)
                comboBox.FlatStyle = FlatStyle.Flat;
        }

        public static Label SectionTitle(string text, int x, int y) => new()
        {
            Text = text,
            AutoSize = true,
            Location = new Point(x, y),
            Font = Font(12, FontStyle.Bold),
            ForeColor = Sidebar
        };

        public static Panel Card(int x, int y, int width, int height) => new()
        {
            Location = new Point(x, y),
            Size = new Size(width, height),
            BackColor = Surface,
            BorderStyle = BorderStyle.FixedSingle
        };

        // Thẻ KPI: tiêu đề nhỏ phía trên, số lớn phía dưới, vạch màu bên trái.
        public static Panel KpiCard(
            string title, Label valueLabel, int x, int y, int width, Color accent)
        {
            var panel = Card(x, y, width, 72);
            panel.Controls.Add(new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(6, 72),
                BackColor = accent
            });
            panel.Controls.Add(new Label
            {
                Text = title,
                AutoSize = true,
                Location = new Point(16, 10),
                Font = Font(9.5f, FontStyle.Bold),
                ForeColor = Muted
            });
            valueLabel.Text = "-";
            valueLabel.AutoSize = false;
            valueLabel.Size = new Size(width - 24, 34);
            valueLabel.Location = new Point(16, 32);
            valueLabel.Font = Font(17, FontStyle.Bold);
            valueLabel.ForeColor = Text;
            panel.Controls.Add(valueLabel);
            return panel;
        }

        // Áp giao diện docs lên các Form Designer cũ (Danh mục/Khách hàng)
        // mà không sửa cấu trúc hay handler của chúng: đổi màu/font/bảng,
        // thêm menu chuột phải, phím tắt thêm mới và thanh trạng thái đếm dòng.
        public static void ApplyToLegacyForm(Form form, string addShortcutLabel)
        {
            form.BackColor = Background;
            form.Font = Font(10);
            StyleControlsRecursive(form);

            var grid = FindFirst<DataGridView>(form);
            var btnAdd = FindByName<Button>(form, "btnAdd");
            var btnUpdate = FindByName<Button>(form, "btnUpdate");
            var btnDelete = FindByName<Button>(form, "btnDelete");

            bool isAdmin = string.Equals(SessionManager.CurrentRole, "Admin",
                StringComparison.OrdinalIgnoreCase);
            bool isCustomerForm = form is FormCustomerManagement;
            if (isCustomerForm && !isAdmin)
            {
                // Cashier chỉ xem/tìm khách hàng, không thêm/sửa/xóa.
                if (btnAdd != null) btnAdd.Visible = false;
                if (btnUpdate != null) btnUpdate.Visible = false;
                if (btnDelete != null) btnDelete.Visible = false;
            }

            if (btnAdd != null)
                btnAdd.Text = $"THÊM MỚI ({addShortcutLabel})";
            if (btnUpdate != null)
                btnUpdate.Text = "CẬP NHẬT";
            if (btnDelete != null && btnDelete.Enabled)
                btnDelete.Text = "XÓA";

            if (grid != null)
            {
                // Menu chuột phải: Xem chi tiết / Cập nhật / Xóa như docs.
                var menu = new ContextMenuStrip { Font = Font(10) };
                var detailItem = new ToolStripMenuItem("Xem chi tiết");
                detailItem.Click += (_, _) => FocusFirstDetailInput(form);
                menu.Items.Add(detailItem);
                if (btnUpdate != null && btnUpdate.Visible)
                {
                    var updateItem = new ToolStripMenuItem("Cập nhật");
                    updateItem.Click += (_, _) => btnUpdate.PerformClick();
                    menu.Items.Add(updateItem);
                }
                if (btnDelete != null && btnDelete.Visible)
                {
                    var deleteItem = new ToolStripMenuItem("Xóa");
                    deleteItem.Click += (_, _) =>
                    {
                        if (btnDelete.Enabled)
                            btnDelete.PerformClick();
                    };
                    menu.Items.Add(deleteItem);
                }
                grid.ContextMenuStrip = menu;
                grid.CellMouseDown += (_, e) =>
                {
                    if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                    {
                        grid.ClearSelection();
                        grid.Rows[e.RowIndex].Selected = true;
                        grid.CurrentCell = grid.Rows[e.RowIndex].Cells[
                            Math.Max(0, e.ColumnIndex)];
                    }
                };
                grid.CellFormatting += LegacyGrid_CellFormatting;

                // Thanh trạng thái dưới cùng: tổng số dòng đang hiển thị.
                var status = new Label
                {
                    Dock = DockStyle.Bottom,
                    Height = 26,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = Font(9.5f),
                    ForeColor = Muted,
                    BackColor = Surface,
                    Padding = new Padding(12, 0, 0, 0),
                    Text = "Đang tải dữ liệu..."
                };
                form.Controls.Add(status);
                status.BringToFront();
                grid.DataBindingComplete += (_, _) =>
                    status.Text = $"Tổng số dòng: {grid.Rows.Count}";
            }

            // Phím tắt thêm mới: làm trống vùng chi tiết và đặt con trỏ nhập.
            form.KeyPreview = true;
            form.KeyDown += (_, e) =>
            {
                bool isAddKey = addShortcutLabel == "F6"
                    ? e.KeyCode == Keys.F6
                    : e.KeyCode == Keys.F2;
                if (!isAddKey)
                    return;
                e.Handled = true;
                foreach (var textBox in FindAll<TextBox>(form))
                {
                    if (!textBox.Name.Contains("Keyword",
                            StringComparison.OrdinalIgnoreCase))
                        textBox.Clear();
                }
                FocusFirstDetailInput(form);
            };
        }

        private static void LegacyGrid_CellFormatting(
            object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (sender is not DataGridView grid || e.RowIndex < 0)
                return;
            var row = grid.Rows[e.RowIndex];

            // Khách VIP (Bạch Kim/Vàng): dòng tím nhạt như docs.
            if (grid.Columns.Contains("MembershipRank"))
            {
                var rank = row.Cells["MembershipRank"].Value?.ToString();
                if (rank is "Bạch Kim" or "Vàng")
                    row.DefaultCellStyle.BackColor = VipRow;
            }

            // Sắp hết hàng: dòng cam nhạt; hết hàng: đỏ nhạt.
            if (grid.Columns.Contains("StockQuantity") &&
                int.TryParse(row.Cells["StockQuantity"].Value?.ToString(), out var stock))
            {
                if (stock <= 0)
                    row.DefaultCellStyle.BackColor = OutOfStockRow;
                else if (grid.Columns.Contains("IsLowStock") &&
                         row.Cells["IsLowStock"].Value is true)
                    row.DefaultCellStyle.BackColor = LowStockRow;
            }
        }

        private static void StyleControlsRecursive(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                switch (control)
                {
                    case DataGridView grid:
                        StyleGrid(grid);
                        break;
                    case Button button:
                        StyleButton(button, KindForButton(button));
                        break;
                    case TextBox:
                    case ComboBox:
                    case NumericUpDown:
                        StyleInput(control);
                        break;
                    case Label label:
                        label.Font = label.Name == "lblTitle"
                            ? Font(14, FontStyle.Bold)
                            : Font(10);
                        label.ForeColor = label.Name == "lblTitle" ? Sidebar : Text;
                        break;
                    case Panel panel:
                        panel.BackColor = Background;
                        break;
                }
                if (control.HasChildren)
                    StyleControlsRecursive(control);
            }
        }

        private static ButtonKind KindForButton(Button button)
        {
            var key = (button.Name + " " + button.Text).ToLowerInvariant();
            if (key.Contains("delete") || key.Contains("xóa"))
                return ButtonKind.Danger;
            if (key.Contains("add") || key.Contains("thêm"))
                return ButtonKind.Primary;
            if (key.Contains("update") || key.Contains("cập nhật"))
                return ButtonKind.Success;
            return ButtonKind.Secondary;
        }

        private static void FocusFirstDetailInput(Form form)
        {
            var input = FindAll<TextBox>(form)
                .FirstOrDefault(t => !t.ReadOnly &&
                    !t.Name.Contains("Keyword", StringComparison.OrdinalIgnoreCase) &&
                    !t.Name.Contains("Id", StringComparison.OrdinalIgnoreCase));
            input?.Focus();
            input?.SelectAll();
        }

        public static T? FindByName<T>(Control parent, string name) where T : Control
        {
            foreach (Control control in parent.Controls)
            {
                if (control is T typed && control.Name == name)
                    return typed;
                var found = FindByName<T>(control, name);
                if (found != null)
                    return found;
            }
            return null;
        }

        public static T? FindFirst<T>(Control parent) where T : Control =>
            FindAll<T>(parent).FirstOrDefault();

        public static IEnumerable<T> FindAll<T>(Control parent) where T : Control
        {
            foreach (Control control in parent.Controls)
            {
                if (control is T typed)
                    yield return typed;
                foreach (var child in FindAll<T>(control))
                    yield return child;
            }
        }
    }
}
