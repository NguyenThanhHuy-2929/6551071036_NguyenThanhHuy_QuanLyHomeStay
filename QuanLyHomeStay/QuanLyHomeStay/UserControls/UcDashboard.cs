using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.UserControls;

public class UcDashboard : UserControl
{
    private readonly ThongKeBLL _thongKeBll = new();
    private readonly PhongBLL _phongBll = new();
    private readonly DatPhongBLL _datPhongBll = new();

    private readonly Label _lblTongPhong = new();
    private readonly Label _lblDangSuDung = new();
    private readonly Label _lblConTrong = new();
    private readonly Label _lblDoanhThuHomNay = new();
    private readonly FlowLayoutPanel _flpRooms = new();
    private readonly DataGridView _dgvBookings = new();

    public event Action<string>? NavigateRequested;

    public UcDashboard()
    {
        BackColor = UiTheme.PageBg;
        Font = UiTheme.FontBody;
        Dock = DockStyle.Fill;
        BuildUi();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 1,
            RowCount = 3
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 118));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 55f));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 45f));

        // 1. Top 4 KPI cards
        var kpiGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 12)
        };
        for (int i = 0; i < 4; i++)
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

        kpiGrid.Controls.Add(CreateKpiCard("TỔNG SỐ PHÒNG", "🏨", UiTheme.Primary, _lblTongPhong), 0, 0);
        kpiGrid.Controls.Add(CreateKpiCard("PHÒNG ĐANG SỬ DỤNG", "🔑", UiTheme.Danger, _lblDangSuDung), 1, 0);
        kpiGrid.Controls.Add(CreateKpiCard("PHÒNG CÒN TRỐNG", "✅", UiTheme.Success, _lblConTrong), 2, 0);
        kpiGrid.Controls.Add(CreateKpiCard("DOANH THU HÔM NAY", "💰", UiTheme.Info, _lblDoanhThuHomNay), 3, 0);

        // 2. Room Map Card
        var roomCard = UiTheme.CreateCard(new Padding(14));
        roomCard.Dock = DockStyle.Fill;

        var roomHeader = new Panel { Dock = DockStyle.Top, Height = 36 };
        var lblRoomTitle = new Label
        {
            Text = "Sơ đồ tình trạng phòng hiện tại",
            Font = UiTheme.FontSubtitle,
            ForeColor = UiTheme.TextPrimary,
            Dock = DockStyle.Left,
            AutoSize = true
        };
        var legend = CreateLegendPanel();
        legend.Dock = DockStyle.Right;
        roomHeader.Controls.AddRange([lblRoomTitle, legend]);

        _flpRooms.Dock = DockStyle.Fill;
        _flpRooms.AutoScroll = true;
        _flpRooms.Padding = new Padding(0, 8, 0, 0);

        roomCard.Controls.Add(_flpRooms);
        roomCard.Controls.Add(roomHeader);

        // 3. Active & Upcoming Bookings Card
        var bookingCard = UiTheme.CreateCard(new Padding(14));
        bookingCard.Dock = DockStyle.Fill;
        bookingCard.Margin = new Padding(0);

        var bookingHeader = new Panel { Dock = DockStyle.Top, Height = 36 };
        var lblBookingTitle = new Label
        {
            Text = "Đặt phòng đang hoạt động & sắp nhận phòng",
            Font = UiTheme.FontSubtitle,
            ForeColor = UiTheme.TextPrimary,
            Dock = DockStyle.Left,
            AutoSize = true
        };
        var btnQuickBook = UiTheme.CreateButton("+ Đặt phòng mới", ButtonKind.Primary, 145, 30);
        btnQuickBook.Dock = DockStyle.Right;
        btnQuickBook.Click += (_, _) => NavigateRequested?.Invoke("DatPhong");
        bookingHeader.Controls.AddRange([lblBookingTitle, btnQuickBook]);

        _dgvBookings.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgvBookings);

        bookingCard.Controls.Add(_dgvBookings);
        bookingCard.Controls.Add(bookingHeader);

        root.Controls.Add(kpiGrid, 0, 0);
        root.Controls.Add(roomCard, 0, 1);
        root.Controls.Add(bookingCard, 0, 2);
        Controls.Add(root);
    }

    private static Panel CreateKpiCard(string title, string icon, Color accent, Label valueLabel)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 10, 0),
            Padding = new Padding(16, 12, 16, 12)
        };

        var strip = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = accent
        };

        var lblTitle = new Label
        {
            Text = title,
            Font = UiTheme.FontSmall,
            ForeColor = UiTheme.TextMuted,
            Location = new Point(18, 12),
            AutoSize = true
        };

        var lblIcon = new Label
        {
            Text = icon,
            Font = new Font("Segoe UI Emoji", 20f),
            ForeColor = accent,
            Dock = DockStyle.Right,
            Width = 46,
            TextAlign = ContentAlignment.MiddleCenter
        };

        valueLabel.Font = new Font("Segoe UI", 18f, FontStyle.Bold);
        valueLabel.ForeColor = UiTheme.TextPrimary;
        valueLabel.Location = new Point(18, 42);
        valueLabel.AutoSize = true;
        valueLabel.Text = "0";

        card.Controls.AddRange([lblTitle, valueLabel, lblIcon, strip]);
        return card;
    }

    private static FlowLayoutPanel CreateLegendPanel()
    {
        var flp = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false
        };
        foreach (var status in AppConstants.TrangThaiPhong.TatCa)
        {
            var (_, _, accent) = UiTheme.GetRoomStatusColors(status);
            var item = new Label
            {
                Text = $"● {status}",
                ForeColor = accent,
                Font = UiTheme.FontSmall,
                AutoSize = true,
                Margin = new Padding(10, 6, 0, 0)
            };
            flp.Controls.Add(item);
        }
        return flp;
    }

    public void RefreshData()
    {
        UiTheme.RunSafe(() =>
        {
            var summary = _thongKeBll.GetDashboardSummary();
            _lblTongPhong.Text = summary.TongSoPhong.ToString();
            _lblDangSuDung.Text = summary.PhongDangSuDung.ToString();
            _lblConTrong.Text = summary.PhongConTrong.ToString();
            _lblDoanhThuHomNay.Text = UiTheme.FormatVnd(summary.DoanhThuHomNay);

            var rooms = _phongBll.GetAll();
            RenderRooms(rooms);

            var bookings = _datPhongBll.GetAll()
                .Where(b => b.TrangThai is AppConstants.TrangThaiDatPhong.DaDat or AppConstants.TrangThaiDatPhong.DaNhanPhong)
                .Select(b => new
                {
                    b.MaPhieu,
                    KhachHang = b.TenKhachHang,
                    SDT = b.SoDienThoaiKhach,
                    Phong = b.DanhSachPhong,
                    NhanDuKien = b.NgayNhanDuKien.ToString("dd/MM/yyyy HH:mm"),
                    TraDuKien = b.NgayTraDuKien.ToString("dd/MM/yyyy HH:mm"),
                    b.HinhThucThue,
                    b.TrangThai
                })
                .ToList();

            _dgvBookings.DataSource = bookings;
            UiTheme.SetGridHeaders(_dgvBookings,
                ("MaPhieu", "Mã phiếu", true),
                ("KhachHang", "Khách hàng", true),
                ("SDT", "Số ĐT", true),
                ("Phong", "Phòng", true),
                ("NhanDuKien", "Nhận dự kiến", true),
                ("TraDuKien", "Trả dự kiến", true),
                ("HinhThucThue", "Hình thức", true),
                ("TrangThai", "Trạng thái", true));
        });
    }

    private void RenderRooms(List<PhongDto> rooms)
    {
        _flpRooms.SuspendLayout();
        _flpRooms.Controls.Clear();

        foreach (var room in rooms)
        {
            var (back, fore, accent) = UiTheme.GetRoomStatusColors(room.TrangThai);
            var card = new Panel
            {
                Width = 185,
                Height = 108,
                BackColor = back,
                Margin = new Padding(0, 0, 10, 10),
                Padding = new Padding(10),
                Cursor = Cursors.Hand
            };

            var topBar = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = accent };
            var lblCode = new Label
            {
                Text = $"{room.SoPhong} • {room.TenLoai}",
                Font = UiTheme.FontBodyBold,
                ForeColor = fore,
                Location = new Point(10, 12),
                Size = new Size(165, 20)
            };
            var lblName = new Label
            {
                Text = room.TenPhong,
                Font = UiTheme.FontSmall,
                ForeColor = UiTheme.TextPrimary,
                Location = new Point(10, 34),
                Size = new Size(165, 18)
            };
            var lblPrice = new Label
            {
                Text = $"{UiTheme.FormatVnd(room.GiaPhong)}/ngày",
                Font = UiTheme.FontSmall,
                ForeColor = UiTheme.TextMuted,
                Location = new Point(10, 54),
                Size = new Size(165, 18)
            };
            var lblStatus = new Label
            {
                Text = room.TrangThai,
                Font = UiTheme.FontBodyBold,
                ForeColor = accent,
                Location = new Point(10, 76),
                Size = new Size(165, 20)
            };

            var menu = new ContextMenuStrip();
            foreach (var status in AppConstants.TrangThaiPhong.TatCa)
            {
                var targetStatus = status;
                menu.Items.Add($"Đặt trạng thái: {targetStatus}", null, (_, _) =>
                {
                    if (UiTheme.RunSafe(() => _phongBll.UpdateStatus(room.MaPhong, targetStatus)))
                        RefreshData();
                });
            }
            card.ContextMenuStrip = menu;
            card.Click += (_, _) => NavigateRequested?.Invoke("Phong");

            card.Controls.AddRange([lblCode, lblName, lblPrice, lblStatus, topBar]);
            _flpRooms.Controls.Add(card);
        }

        _flpRooms.ResumeLayout();
    }
}
