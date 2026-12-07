using QuanLyHomeStay.BLL;
using QuanLyHomeStay.Helpers;
using QuanLyHomeStay.UserControls;

namespace QuanLyHomeStay.Forms;

public class FrmMain : Form
{
    private readonly TaiKhoanBLL _taiKhoanBll = new();
    private readonly Panel _sidebar = new();
    private readonly Panel _contentHost = new();
    private readonly Label _lblHeaderTitle = new();
    private readonly Label _lblUserInfo = new();

    private readonly Dictionary<string, Button> _navButtons = [];
    private string _activeKey = string.Empty;

    public bool LogoutRequested { get; private set; }

    public FrmMain()
    {
        var user = SessionContext.RequireLogin();
        var settings = UiTheme.LoadHomestaySettings();

        Text = $"QuanLyHomeStay - {settings.TenHomestay}";
        Size = new Size(1340, 820);
        MinimumSize = new Size(1120, 680);
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        BackColor = UiTheme.PageBg;
        Font = UiTheme.FontBody;

        BuildUi(user.HoTen, user.VaiTro, user.IsAdmin, settings.TenHomestay);
        NavigateTo("Dashboard");
    }

    private void BuildUi(string hoTen, string vaiTro, bool isAdmin, string tenHomestay)
    {
        // Sidebar
        _sidebar.Dock = DockStyle.Left;
        _sidebar.Width = 245;
        _sidebar.BackColor = UiTheme.SidebarBg;

        var brandPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 84,
            BackColor = UiTheme.PrimaryDark,
            Padding = new Padding(16, 14, 16, 10)
        };
        brandPanel.Controls.Add(new Label
        {
            Text = "🏡 QuanLyHomeStay",
            Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(14, 14),
            AutoSize = true
        });
        brandPanel.Controls.Add(new Label
        {
            Text = tenHomestay,
            Font = UiTheme.FontSmall,
            ForeColor = UiTheme.PrimarySoft,
            Location = new Point(16, 46),
            Size = new Size(210, 20)
        });

        var navPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(10, 12, 10, 12)
        };

        AddNavItem(navPanel, "Dashboard", "📊  Tổng quan (Dashboard)");
        AddNavItem(navPanel, "Phong", "🛏  Quản lý phòng");
        AddNavItem(navPanel, "LoaiPhong", "🏷  Loại phòng & Bảng giá");
        AddNavItem(navPanel, "KhachHang", "👥  Khách hàng");
        AddNavItem(navPanel, "DatPhong", "📅  Đặt phòng");
        AddNavItem(navPanel, "NhanTraPhong", "🔑  Nhận / Trả phòng");
        AddNavItem(navPanel, "DichVu", "🍽  Dịch vụ");
        AddNavItem(navPanel, "HoaDon", "🧾  Hóa đơn & Thanh toán");
        AddNavItem(navPanel, "ThongKe", "📈  Thống kê & Báo cáo");

        if (isAdmin)
            AddNavItem(navPanel, "TaiKhoan", "🛡  Nhân viên & Tài khoản");

        var bottomPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 96,
            Padding = new Padding(10, 8, 10, 12),
            BackColor = Color.FromArgb(22, 31, 46)
        };
        var btnChangePw = UiTheme.CreateButton("🔒 Đổi mật khẩu", ButtonKind.Secondary, 223, 34);
        btnChangePw.Location = new Point(11, 10);
        btnChangePw.FlatAppearance.BorderSize = 1;
        btnChangePw.FlatAppearance.BorderColor = UiTheme.SidebarHover;
        btnChangePw.Click += (_, _) =>
        {
            using var frm = new FrmDoiMatKhau();
            frm.ShowDialog(this);
        };

        var btnLogout = UiTheme.CreateButton("🚪 Đăng xuất", ButtonKind.Danger, 223, 34);
        btnLogout.Location = new Point(11, 50);
        btnLogout.Click += (_, _) =>
        {
            if (UiTheme.Confirm("Bạn có muốn đăng xuất khỏi hệ thống?"))
            {
                _taiKhoanBll.Logout();
                LogoutRequested = true;
                Close();
            }
        };
        bottomPanel.Controls.AddRange([btnChangePw, btnLogout]);

        _sidebar.Controls.Add(navPanel);
        _sidebar.Controls.Add(brandPanel);
        _sidebar.Controls.Add(bottomPanel);

        // Main Right Container
        var rightArea = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.PageBg };

        var topHeader = new Panel
        {
            Dock = DockStyle.Top,
            Height = 58,
            BackColor = Color.White,
            Padding = new Padding(20, 0, 20, 0)
        };
        var borderBottom = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = UiTheme.BorderColor };

        _lblHeaderTitle.Font = new Font("Segoe UI", 14.5f, FontStyle.Bold);
        _lblHeaderTitle.ForeColor = UiTheme.TextPrimary;
        _lblHeaderTitle.Dock = DockStyle.Left;
        _lblHeaderTitle.AutoSize = true;
        _lblHeaderTitle.TextAlign = ContentAlignment.MiddleLeft;
        _lblHeaderTitle.Padding = new Padding(0, 14, 0, 0);

        _lblUserInfo.Text = $"👤 {hoTen}  |  Quyền: {(isAdmin ? "Quản trị viên" : "Nhân viên")}";
        _lblUserInfo.Font = UiTheme.FontBodyBold;
        _lblUserInfo.ForeColor = UiTheme.Primary;
        _lblUserInfo.Dock = DockStyle.Right;
        _lblUserInfo.AutoSize = true;
        _lblUserInfo.Padding = new Padding(0, 18, 0, 0);

        topHeader.Controls.AddRange([_lblHeaderTitle, _lblUserInfo, borderBottom]);

        _contentHost.Dock = DockStyle.Fill;
        _contentHost.BackColor = UiTheme.PageBg;

        rightArea.Controls.Add(_contentHost);
        rightArea.Controls.Add(topHeader);

        Controls.Add(rightArea);
        Controls.Add(_sidebar);
    }

    private void AddNavItem(FlowLayoutPanel container, string key, string text)
    {
        var btn = new Button
        {
            Text = text,
            Width = 223,
            Height = 42,
            FlatStyle = FlatStyle.Flat,
            BackColor = UiTheme.SidebarBg,
            ForeColor = Color.FromArgb(226, 232, 240),
            Font = new Font("Segoe UI", 10f, FontStyle.Regular),
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(12, 0, 8, 0),
            Margin = new Padding(0, 0, 0, 4),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = UiTheme.SidebarHover;
        btn.Click += (_, _) => NavigateTo(key);

        _navButtons[key] = btn;
        container.Controls.Add(btn);
    }

    public void NavigateTo(string key)
    {
        if (_activeKey == key && _contentHost.Controls.Count > 0)
        {
            RefreshCurrentControl();
            return;
        }

        _activeKey = key;
        foreach (var (k, btn) in _navButtons)
        {
            bool active = k == key;
            btn.BackColor = active ? UiTheme.Primary : UiTheme.SidebarBg;
            btn.ForeColor = active ? Color.White : Color.FromArgb(226, 232, 240);
            btn.Font = new Font("Segoe UI", 10f, active ? FontStyle.Bold : FontStyle.Regular);
        }

        UserControl? control = key switch
        {
            "Dashboard" => CreateDashboard(),
            "Phong" => new UcPhong(),
            "LoaiPhong" => new UcLoaiPhong(),
            "KhachHang" => new UcKhachHang(),
            "DatPhong" => new UcDatPhong(),
            "NhanTraPhong" => new UcNhanTraPhong(),
            "DichVu" => new UcDichVu(),
            "HoaDon" => new UcHoaDon(),
            "ThongKe" => new UcThongKe(),
            "TaiKhoan" => new UcTaiKhoan(),
            _ => CreateDashboard()
        };

        _lblHeaderTitle.Text = key switch
        {
            "Dashboard" => "Tổng quan hoạt động Homestay",
            "Phong" => "Quản lý phòng",
            "LoaiPhong" => "Quản lý loại phòng & Bảng giá",
            "KhachHang" => "Quản lý khách hàng",
            "DatPhong" => "Quản lý đặt phòng",
            "NhanTraPhong" => "Quản lý nhận phòng & trả phòng",
            "DichVu" => "Quản lý dịch vụ & sử dụng dịch vụ",
            "HoaDon" => "Quản lý hóa đơn & thanh toán",
            "ThongKe" => "Thống kê & báo cáo doanh thu",
            "TaiKhoan" => "Quản lý nhân viên & phân quyền tài khoản",
            _ => "QuanLyHomeStay"
        };

        foreach (Control old in _contentHost.Controls)
            old.Dispose();
        _contentHost.Controls.Clear();

        if (control is not null)
        {
            control.Dock = DockStyle.Fill;
            _contentHost.Controls.Add(control);
        }
    }

    private UcDashboard CreateDashboard()
    {
        var dash = new UcDashboard();
        dash.NavigateRequested += NavigateTo;
        dash.RefreshData();
        return dash;
    }

    private void RefreshCurrentControl()
    {
        if (_contentHost.Controls.Count == 0) return;
        switch (_contentHost.Controls[0])
        {
            case UcDashboard c: c.RefreshData(); break;
            case UcPhong c: c.RefreshData(); break;
            case UcLoaiPhong c: c.RefreshData(); break;
            case UcKhachHang c: c.RefreshData(); break;
            case UcDatPhong c: c.RefreshData(); break;
            case UcNhanTraPhong c: c.RefreshData(); break;
            case UcDichVu c: c.RefreshData(); break;
            case UcHoaDon c: c.RefreshData(); break;
            case UcThongKe c: c.RefreshData(); break;
            case UcTaiKhoan c: c.RefreshData(); break;
        }
    }
}
