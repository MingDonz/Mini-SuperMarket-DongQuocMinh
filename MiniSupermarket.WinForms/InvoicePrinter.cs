using System.Drawing.Printing;
using System.Net;
using System.Text;

namespace CleanHouse.WinForms
{
    // DTO hóa đơn khớp API /api/orders.
    public class OrderListItemDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CashierUsername { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
    }

    public class OrderDetailItemDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class OrderInvoiceDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CustomerAddress { get; set; } = string.Empty;
        public string MembershipRank { get; set; } = string.Empty;
        public string CashierUsername { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
        public List<OrderDetailItemDto> Items { get; set; } = new();
    }

    // In hóa đơn khổ giấy nhiệt 80mm (xem trước rồi in) và xuất file HTML/TXT.
    // Không cần thêm thư viện ngoài; file HTML mở bằng trình duyệt và in ra PDF được.
    public static class InvoicePrinter
    {
        public static void ShowPrintPreview(OrderInvoiceDto invoice, IWin32Window? owner = null)
        {
            using var document = BuildDocument(invoice);
            using var preview = new PrintPreviewDialog
            {
                Document = document,
                Width = 520,
                Height = 760,
                Text = $"In hóa đơn {invoice.OrderCode}"
            };
            preview.ShowDialog(owner);
        }

        public static void ExportWithDialog(OrderInvoiceDto invoice, IWin32Window? owner = null)
        {
            using var dialog = new SaveFileDialog
            {
                Title = "Xuất hóa đơn",
                FileName = $"{invoice.OrderCode}.html",
                Filter = "Hóa đơn HTML (*.html)|*.html|Hóa đơn văn bản (*.txt)|*.txt"
            };
            if (dialog.ShowDialog(owner) != DialogResult.OK)
                return;

            var content = dialog.FilterIndex == 2
                ? BuildText(invoice)
                : BuildHtml(invoice);
            File.WriteAllText(dialog.FileName, content, new UTF8Encoding(true));
            MessageBox.Show($"Đã xuất hóa đơn:\n{dialog.FileName}",
                "Xuất hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static PrintDocument BuildDocument(OrderInvoiceDto invoice)
        {
            var document = new PrintDocument
            {
                DocumentName = $"Hoa don {invoice.OrderCode}"
            };
            // Giấy nhiệt 80mm: rộng khoảng 315 phần trăm inch.
            document.DefaultPageSettings.PaperSize =
                new PaperSize("Receipt80", 315, 1100);
            document.DefaultPageSettings.Margins = new Margins(12, 12, 12, 12);
            document.PrintPage += (_, e) => DrawInvoice(e, invoice);
            return document;
        }

        private static void DrawInvoice(PrintPageEventArgs e, OrderInvoiceDto invoice)
        {
            var g = e.Graphics!;
            float x = e.MarginBounds.Left;
            float width = e.MarginBounds.Width;
            float y = e.MarginBounds.Top;

            using var titleFont = new Font("Segoe UI", 15, FontStyle.Bold);
            using var headerFont = new Font("Segoe UI", 10, FontStyle.Bold);
            using var bodyFont = new Font("Segoe UI", 9.5f);
            using var totalFont = new Font("Segoe UI", 13, FontStyle.Bold);
            using var pen = new Pen(Color.Black, 1);
            using var dashPen = new Pen(Color.Black, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash };

            void Center(string text, Font font, float height)
            {
                var size = g.MeasureString(text, font);
                g.DrawString(text, font, Brushes.Black, x + (width - size.Width) / 2, y);
                y += height;
            }

            void Line(string left, string right, Font font, float height)
            {
                g.DrawString(left, font, Brushes.Black, x, y);
                var size = g.MeasureString(right, font);
                g.DrawString(right, font, Brushes.Black, x + width - size.Width, y);
                y += height;
            }

            void Separator(bool dashed = true)
            {
                g.DrawLine(dashed ? dashPen : pen, x, y, x + width, y);
                y += 8;
            }

            Center("CLEAN HOUSE", titleFont, 24);
            Center("Cửa hàng hóa phẩm tẩy rửa", bodyFont, 18);
            Separator(false);
            Center("HÓA ĐƠN BÁN HÀNG", headerFont, 20);
            Line("Mã hóa đơn:", invoice.OrderCode, bodyFont, 16);
            Line("Ngày:", invoice.CreatedDate.ToString("dd/MM/yyyy HH:mm"), bodyFont, 16);
            Line("Thu ngân:", invoice.CashierUsername, bodyFont, 16);
            Line("Khách hàng:", invoice.CustomerName, bodyFont, 16);
            if (!string.IsNullOrWhiteSpace(invoice.CustomerPhone) &&
                invoice.CustomerPhone != "0000000000")
                Line("SĐT:", invoice.CustomerPhone, bodyFont, 16);
            Separator();

            Line("Mặt hàng", "Thành tiền", headerFont, 18);
            foreach (var item in invoice.Items)
            {
                g.DrawString(item.ProductName, bodyFont, Brushes.Black,
                    new RectangleF(x, y, width, 32));
                y += MeasureWrappedHeight(g, item.ProductName, bodyFont, width);
                Line($"  {item.Quantity} {item.Unit} x {item.UnitPrice:N0} đ",
                    $"{item.LineTotal:N0} đ", bodyFont, 17);
            }

            Separator();
            Line("Tổng số món:", invoice.TotalItems.ToString("N0"), bodyFont, 17);
            Line("Thanh toán:", invoice.PaymentMethod, bodyFont, 17);
            if (invoice.RewardPoints > 0)
                Line("Điểm thưởng:", $"+{invoice.RewardPoints} điểm", bodyFont, 17);
            Line("TỔNG CỘNG:", $"{invoice.FinalAmount:N0} đ", totalFont, 24);
            Separator(false);
            Center("Cảm ơn quý khách!", headerFont, 18);
            Center("Hẹn gặp lại tại Clean House", bodyFont, 16);
        }

        private static float MeasureWrappedHeight(
            Graphics g, string text, Font font, float width)
        {
            var size = g.MeasureString(text, font, (int)width);
            return Math.Max(16, size.Height + 2);
        }

        public static string BuildText(OrderInvoiceDto invoice)
        {
            var sb = new StringBuilder();
            sb.AppendLine("CLEAN HOUSE - HÓA ĐƠN BÁN HÀNG");
            sb.AppendLine($"Mã hóa đơn: {invoice.OrderCode}");
            sb.AppendLine($"Ngày: {invoice.CreatedDate:dd/MM/yyyy HH:mm}");
            sb.AppendLine($"Thu ngân: {invoice.CashierUsername}");
            sb.AppendLine($"Khách hàng: {invoice.CustomerName} ({invoice.CustomerPhone})");
            sb.AppendLine(new string('-', 48));
            foreach (var item in invoice.Items)
            {
                sb.AppendLine(item.ProductName);
                sb.AppendLine($"  {item.Quantity} {item.Unit} x {item.UnitPrice:N0} đ = {item.LineTotal:N0} đ");
            }
            sb.AppendLine(new string('-', 48));
            sb.AppendLine($"Tổng số món: {invoice.TotalItems}");
            sb.AppendLine($"Thanh toán: {invoice.PaymentMethod}");
            if (invoice.RewardPoints > 0)
                sb.AppendLine($"Điểm thưởng: +{invoice.RewardPoints} điểm");
            sb.AppendLine($"TỔNG CỘNG: {invoice.FinalAmount:N0} đ");
            sb.AppendLine("Cảm ơn quý khách!");
            return sb.ToString();
        }

        public static string BuildHtml(OrderInvoiceDto invoice)
        {
            string Enc(string value) => WebUtility.HtmlEncode(value);
            var rows = string.Join("\n", invoice.Items.Select(item =>
                $"<tr><td>{Enc(item.ProductName)}<br><small>{Enc(item.Barcode)}</small></td>" +
                $"<td class=\"num\">{item.Quantity} {Enc(item.Unit)}</td>" +
                $"<td class=\"num\">{item.UnitPrice:N0} đ</td>" +
                $"<td class=\"num\">{item.LineTotal:N0} đ</td></tr>"));

            return $@"<!DOCTYPE html>
<html lang=""vi"">
<head>
<meta charset=""utf-8"">
<title>Hóa đơn {Enc(invoice.OrderCode)} - Clean House</title>
<style>
  body {{ font-family: 'Segoe UI', Arial, sans-serif; margin: 32px auto; max-width: 720px; color: #1f2937; }}
  h1 {{ margin: 0; color: #182030; }}
  .sub {{ color: #64748b; margin: 4px 0 20px; }}
  table {{ width: 100%; border-collapse: collapse; margin: 16px 0; }}
  th, td {{ border-bottom: 1px solid #d6dbe3; padding: 8px; text-align: left; }}
  th {{ background: #182030; color: #fff; }}
  .num {{ text-align: right; }}
  .total {{ font-size: 20px; font-weight: 700; text-align: right; }}
  .meta td {{ border: none; padding: 3px 8px; }}
  @media print {{ body {{ margin: 0; }} }}
</style>
</head>
<body>
  <h1>CLEAN HOUSE</h1>
  <p class=""sub"">Cửa hàng hóa phẩm tẩy rửa - Hóa đơn bán hàng</p>
  <table class=""meta"">
    <tr><td><strong>Mã hóa đơn</strong></td><td>{Enc(invoice.OrderCode)}</td></tr>
    <tr><td><strong>Ngày</strong></td><td>{invoice.CreatedDate:dd/MM/yyyy HH:mm}</td></tr>
    <tr><td><strong>Thu ngân</strong></td><td>{Enc(invoice.CashierUsername)}</td></tr>
    <tr><td><strong>Khách hàng</strong></td><td>{Enc(invoice.CustomerName)} ({Enc(invoice.CustomerPhone)})</td></tr>
    <tr><td><strong>Thanh toán</strong></td><td>{Enc(invoice.PaymentMethod)}</td></tr>
  </table>
  <table>
    <tr><th>Mặt hàng</th><th class=""num"">Số lượng</th><th class=""num"">Đơn giá</th><th class=""num"">Thành tiền</th></tr>
    {rows}
  </table>
  <p>Tổng số món: {invoice.TotalItems}{(invoice.RewardPoints > 0 ? $" - Điểm thưởng: +{invoice.RewardPoints} điểm" : "")}</p>
  <p class=""total"">TỔNG CỘNG: {invoice.FinalAmount:N0} đ</p>
  <p>Cảm ơn quý khách!</p>
</body>
</html>";
        }
    }
}
