using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmLichSuKhachHang : Form
{
    private readonly KhachHangBLL _khachHangBll = new();
    private readonly DichVuBLL _dichVuBll = new();
    private readonly DataGridView _dgvBookings = new();
    private readonly DataGridView _dgvServices = new();

    public FrmLichSuKhachHang(KhachHangDto kh)
    {
        Text = $"Lịch sử đặt phòng & dịch vụ - {kh.HoTen}";
        Size = new Size(880, 560);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = UiTheme.PageBg;
        Font = UiTheme.FontBody;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            ColumnCount = 1,
            RowCount = 3
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 55f));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 45f));

        var infoCard = UiTheme.CreateCard(new Padding(12));
        infoCard.Dock = DockStyle.Fill;
        infoCard.Controls.Add(new Label
        {
            Text = $"Khách hàng: {kh.HoTen}   |   SĐT: {kh.SoDienThoai}   |   CCCD: {kh.CCCD ?? "Chưa cập nhật"}   |   Email: {kh.Email ?? "Chưa cập nhật"}",
            Font = UiTheme.FontBodyBold,
            ForeColor = UiTheme.Primary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft
        });

        var bookingCard = UiTheme.CreateCard(new Padding(12));
        bookingCard.Dock = DockStyle.Fill;
        var lblB = new Label { Text = "Lịch sử đặt phòng (Chọn dòng để xem chi tiết dịch vụ đã dùng)", Font = UiTheme.FontSubtitle, Dock = DockStyle.Top, Height = 28 };
        _dgvBookings.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgvBookings);
        _dgvBookings.SelectionChanged += (_, _) => LoadSelectedBookingServices();
        bookingCard.Controls.Add(_dgvBookings);
        bookingCard.Controls.Add(lblB);

        var serviceCard = UiTheme.CreateCard(new Padding(12));
        serviceCard.Dock = DockStyle.Fill;
        serviceCard.Margin = new Padding(0);
        var lblS = new Label { Text = "Dịch vụ đã sử dụng trong phiếu đặt phòng", Font = UiTheme.FontSubtitle, Dock = DockStyle.Top, Height = 28 };
        _dgvServices.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgvServices);
        serviceCard.Controls.Add(_dgvServices);
        serviceCard.Controls.Add(lblS);

        root.Controls.Add(infoCard, 0, 0);
        root.Controls.Add(bookingCard, 0, 1);
        root.Controls.Add(serviceCard, 0, 2);
        Controls.Add(root);

        LoadHistory(kh.MaKH);
    }

    private void LoadHistory(int maKH)
    {
        UiTheme.RunSafe(() =>
        {
            var history = _khachHangBll.GetLichSuDatPhong(maKH);
            _dgvBookings.DataSource = history.Select(h => new
            {
                h.MaDatPhong,
                h.MaPhieu,
                h.DanhSachPhong,
                NgayDat = h.NgayDat.ToString("dd/MM/yyyy HH:mm"),
                NhanDuKien = h.NgayNhanDuKien.ToString("dd/MM/yyyy HH:mm"),
                TraDuKien = h.NgayTraDuKien.ToString("dd/MM/yyyy HH:mm"),
                TienDichVu = UiTheme.FormatVnd(h.TongTienDichVu),
                TongHoaDon = h.TongThanhToan.HasValue ? UiTheme.FormatVnd(h.TongThanhToan.Value) : "Chưa xuất",
                h.TrangThai
            }).ToList();

            UiTheme.SetGridHeaders(_dgvBookings,
                ("MaDatPhong", "Mã", false),
                ("MaPhieu", "Mã phiếu", true),
                ("DanhSachPhong", "Phòng", true),
                ("NgayDat", "Ngày đặt", true),
                ("NhanDuKien", "Nhận dự kiến", true),
                ("TraDuKien", "Trả dự kiến", true),
                ("TienDichVu", "Tiền dịch vụ", true),
                ("TongHoaDon", "Tổng thanh toán", true),
                ("TrangThai", "Trạng thái", true));
        });
    }

    private void LoadSelectedBookingServices()
    {
        if (_dgvBookings.CurrentRow is null)
        {
            _dgvServices.DataSource = null;
            return;
        }

        int maDatPhong = Convert.ToInt32(_dgvBookings.CurrentRow.Cells["MaDatPhong"].Value);
        var list = _dichVuBll.GetSuDungByDatPhong(maDatPhong);
        _dgvServices.DataSource = list.Select(x => new
        {
            x.SoPhong,
            x.TenDV,
            x.SoLuong,
            x.DonViTinh,
            DonGia = UiTheme.FormatVnd(x.DonGia),
            ThanhTien = UiTheme.FormatVnd(x.ThanhTien),
            ThoiGian = x.ThoiGianSuDung.ToString("dd/MM/yyyy HH:mm")
        }).ToList();

        UiTheme.SetGridHeaders(_dgvServices,
            ("SoPhong", "Phòng", true),
            ("TenDV", "Dịch vụ", true),
            ("SoLuong", "SL", true),
            ("DonViTinh", "ĐVT", true),
            ("DonGia", "Đơn giá", true),
            ("ThanhTien", "Thành tiền", true),
            ("ThoiGian", "Thời gian", true));
    }
}
