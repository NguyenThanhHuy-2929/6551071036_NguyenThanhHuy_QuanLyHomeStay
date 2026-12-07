using System.Drawing.Printing;
using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmInHoaDon : Form
{
    private readonly HoaDonDto _hoaDon;
    private readonly HomestaySettings _homestay;
    private readonly RichTextBox _rtbPreview = new();
    private readonly PrintDocument _printDoc = new();

    public FrmInHoaDon(int maHD)
    {
        _hoaDon = new HoaDonBLL().GetById(maHD);
        _homestay = UiTheme.LoadHomestaySettings();

        Text = $"Hóa đơn {_hoaDon.SoHoaDon}";
        Size = new Size(640, 720);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UiTheme.PageBg;
        Font = UiTheme.FontBody;

        _printDoc.PrintPage += PrintDoc_PrintPage;
        BuildUi();
        RenderTextPreview();
    }

    private void BuildUi()
    {
        var topBar = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White, Padding = new Padding(14, 10, 14, 10) };
        var lbl = new Label
        {
            Text = $"HÓA ĐƠN #{_hoaDon.SoHoaDon} • {_hoaDon.TrangThai}",
            Font = UiTheme.FontSubtitle,
            ForeColor = UiTheme.Primary,
            Dock = DockStyle.Left,
            AutoSize = true
        };
        var btnPrintPreview = UiTheme.CreateButton("🖨 Xem trước & In", ButtonKind.Primary, 155, 34);
        btnPrintPreview.Dock = DockStyle.Right;
        btnPrintPreview.Click += (_, _) =>
        {
            using var preview = new PrintPreviewDialog { Document = _printDoc, Width = 860, Height = 680 };
            preview.ShowDialog(this);
        };
        topBar.Controls.AddRange([lbl, btnPrintPreview]);

        _rtbPreview.Dock = DockStyle.Fill;
        _rtbPreview.ReadOnly = true;
        _rtbPreview.BackColor = Color.White;
        _rtbPreview.Font = new Font("Consolas", 10f);
        _rtbPreview.BorderStyle = BorderStyle.None;
        _rtbPreview.Padding = new Padding(16);

        var container = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16) };
        container.Controls.Add(_rtbPreview);

        Controls.Add(container);
        Controls.Add(topBar);
    }

    private void RenderTextPreview()
    {
        var lines = new List<string>
        {
            $"               {_homestay.TenHomestay}",
            $"       {_homestay.DiaChi}",
            $"       ĐT: {_homestay.SoDienThoai} | Email: {_homestay.Email}",
            "================================================================",
            $"                   HÓA ĐƠN THANH TOÁN",
            $"Số hóa đơn : {_hoaDon.SoHoaDon}",
            $"Mã đặt phòng: {_hoaDon.MaPhieuDat}",
            $"Ngày lập   : {_hoaDon.NgayLap:dd/MM/yyyy HH:mm}",
            $"Khách hàng : {_hoaDon.TenKhachHang} ({_hoaDon.SoDienThoaiKhach})",
            $"Nhân viên  : {_hoaDon.TenNhanVien}",
            "----------------------------------------------------------------",
            $"{"Nội dung",-32} {"SL",5} {"Đơn giá",11} {"Thành tiền",13}",
            "----------------------------------------------------------------"
        };

        foreach (var ct in _hoaDon.ChiTietHoaDons)
        {
            string desc = ct.NoiDung.Length > 31 ? ct.NoiDung[..31] : ct.NoiDung;
            lines.Add($"{desc,-32} {ct.SoLuong,5:N0} {ct.DonGia,11:N0} {ct.ThanhTien,13:N0}");
        }

        lines.Add("----------------------------------------------------------------");
        lines.Add($"{"Tổng tiền phòng:",-46} {_hoaDon.TongTienPhong,14:N0} đ");
        lines.Add($"{"Tổng tiền dịch vụ:",-46} {_hoaDon.TongTienDichVu,14:N0} đ");
        lines.Add($"{"Phụ phí:",-46} {_hoaDon.PhuPhi,14:N0} đ");
        lines.Add($"{"Giảm giá:",-46} -{_hoaDon.GiamGia,13:N0} đ");
        lines.Add($"{"Tiền cọc đã trừ:",-46} -{_hoaDon.TienCocTru,13:N0} đ");
        lines.Add("================================================================");
        lines.Add($"{"TỔNG THANH TOÁN:",-46} {_hoaDon.TongThanhToan,14:N0} đ");
        lines.Add($"{"Đã thanh toán:",-46} {_hoaDon.DaThanhToan,14:N0} đ");
        lines.Add($"{"Còn lại:",-46} {_hoaDon.ConLai,14:N0} đ");
        lines.Add($"Trạng thái: {_hoaDon.TrangThai}");

        if (_hoaDon.LichSuThanhToans.Count > 0)
        {
            lines.Add("");
            lines.Add("Lịch sử giao dịch:");
            foreach (var tt in _hoaDon.LichSuThanhToans)
                lines.Add($" - {tt.NgayThanhToan:dd/MM HH:mm} | {tt.PhuongThuc} | {tt.SoTien:N0} đ {(string.IsNullOrEmpty(tt.MaGiaoDich) ? "" : $"({tt.MaGiaoDich})")}");
        }

        lines.Add("");
        lines.Add("        Cảm ơn Quý khách đã lưu trú tại Homestay!");
        _rtbPreview.Text = string.Join(Environment.NewLine, lines);
    }

    private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
    {
        if (e.Graphics is null) return;

        float y = 40;
        float left = 45;
        float right = e.MarginBounds.Right;
        using var fontHeader = new Font("Segoe UI", 15, FontStyle.Bold);
        using var fontSub = new Font("Segoe UI", 10, FontStyle.Bold);
        using var fontBody = new Font("Segoe UI", 9.5f);
        using var brush = new SolidBrush(Color.Black);
        using var pen = new Pen(Color.Gray, 1);

        e.Graphics.DrawString(_homestay.TenHomestay, fontHeader, brush, left, y);
        y += 28;
        e.Graphics.DrawString($"{_homestay.DiaChi}  |  ĐT: {_homestay.SoDienThoai}", fontBody, brush, left, y);
        y += 26;
        e.Graphics.DrawLine(pen, left, y, right, y);
        y += 14;

        e.Graphics.DrawString($"HÓA ĐƠN THANH TOÁN - {_hoaDon.SoHoaDon}", fontSub, brush, left, y);
        y += 22;
        e.Graphics.DrawString($"Khách hàng: {_hoaDon.TenKhachHang} ({_hoaDon.SoDienThoaiKhach})", fontBody, brush, left, y);
        e.Graphics.DrawString($"Ngày lập: {_hoaDon.NgayLap:dd/MM/yyyy HH:mm}", fontBody, brush, left + 350, y);
        y += 22;
        e.Graphics.DrawString($"Mã đặt phòng: {_hoaDon.MaPhieuDat}  |  Thu ngân: {_hoaDon.TenNhanVien}", fontBody, brush, left, y);
        y += 26;
        e.Graphics.DrawLine(pen, left, y, right, y);
        y += 10;

        e.Graphics.DrawString("Nội dung", fontSub, brush, left, y);
        e.Graphics.DrawString("SL", fontSub, brush, left + 320, y);
        e.Graphics.DrawString("Đơn giá", fontSub, brush, left + 380, y);
        e.Graphics.DrawString("Thành tiền", fontSub, brush, left + 490, y);
        y += 22;

        foreach (var ct in _hoaDon.ChiTietHoaDons)
        {
            e.Graphics.DrawString(ct.NoiDung, fontBody, brush, left, y);
            e.Graphics.DrawString($"{ct.SoLuong:N0}", fontBody, brush, left + 320, y);
            e.Graphics.DrawString($"{ct.DonGia:N0}", fontBody, brush, left + 380, y);
            e.Graphics.DrawString($"{ct.ThanhTien:N0} đ", fontBody, brush, left + 490, y);
            y += 20;
        }

        y += 8;
        e.Graphics.DrawLine(pen, left, y, right, y);
        y += 12;

        e.Graphics.DrawString($"Tiền phòng: {UiTheme.FormatVnd(_hoaDon.TongTienPhong)}   |   Dịch vụ: {UiTheme.FormatVnd(_hoaDon.TongTienDichVu)}", fontBody, brush, left, y);
        y += 20;
        e.Graphics.DrawString($"Phụ phí: {UiTheme.FormatVnd(_hoaDon.PhuPhi)}   |   Giảm giá: {UiTheme.FormatVnd(_hoaDon.GiamGia)}   |   Trừ cọc: {UiTheme.FormatVnd(_hoaDon.TienCocTru)}", fontBody, brush, left, y);
        y += 24;
        e.Graphics.DrawString($"TỔNG THANH TOÁN: {UiTheme.FormatVnd(_hoaDon.TongThanhToan)}", fontHeader, brush, left, y);
        y += 28;
        e.Graphics.DrawString($"Đã thanh toán: {UiTheme.FormatVnd(_hoaDon.DaThanhToan)}   |   Còn lại: {UiTheme.FormatVnd(_hoaDon.ConLai)}", fontSub, brush, left, y);
    }
}
