using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DAL;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmLogin : Form
{
    private readonly TaiKhoanBLL _taiKhoanBll = new();
    private readonly TextBox _txtUsername = new();
    private readonly TextBox _txtPassword = new() { UseSystemPasswordChar = true };
    private readonly CheckBox _chkShowPassword = new();
    private readonly Label _lblDbStatus = new();
    private readonly Button _btnLogin = UiTheme.CreateButton("ĐĂNG NHẬP", ButtonKind.Primary, 300, 42);

    public FrmLogin()
    {
        Text = "Đăng nhập - QuanLyHomeStay";
        Size = new Size(820, 490);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.White;
        Font = UiTheme.FontBody;

        BuildUi();
        Shown += (_, _) => CheckDatabaseConnection();
    }

    private void BuildUi()
    {
        var split = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));

        // Left Brand Panel
        var leftPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = UiTheme.Primary,
            Padding = new Padding(28)
        };

        var settings = UiTheme.LoadHomestaySettings();
        var lblIcon = new Label
        {
            Text = "🏡",
            Font = new Font("Segoe UI Emoji", 42f),
            ForeColor = Color.White,
            Location = new Point(28, 46),
            AutoSize = true
        };
        var lblAppName = new Label
        {
            Text = "QuanLyHomeStay",
            Font = new Font("Segoe UI", 22f, FontStyle.Bold),
            ForeColor = Color.White,
            Location = new Point(28, 128),
            AutoSize = true
        };
        var lblBrand = new Label
        {
            Text = $"{settings.TenHomestay}\n{settings.DiaChi}",
            Font = new Font("Segoe UI", 10f),
            ForeColor = Color.FromArgb(204, 251, 241),
            Location = new Point(28, 174),
            Size = new Size(310, 60)
        };
        var lblDesc = new Label
        {
            Text = "Hệ thống quản lý khách sạn mini & homestay\n• Quản lý phòng & đặt phòng thông minh\n• Check-in / Check-out tính tiền tự động\n• Dịch vụ, hóa đơn & thống kê trực quan",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.White,
            Location = new Point(28, 248),
            Size = new Size(320, 110)
        };
        var lblDemo = new Label
        {
            Text = "Tài khoản mẫu:\nAdmin: admin / Admin@123\nNhân viên: nhanvien / Nv@12345",
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = Color.FromArgb(204, 251, 241),
            Location = new Point(28, 376),
            Size = new Size(310, 60)
        };

        leftPanel.Controls.AddRange([lblIcon, lblAppName, lblBrand, lblDesc, lblDemo]);

        // Right Login Form Panel
        var rightPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(44, 48, 44, 30)
        };

        var lblHeader = new Label
        {
            Text = "Chào mừng trở lại!",
            Font = new Font("Segoe UI", 18f, FontStyle.Bold),
            ForeColor = UiTheme.TextPrimary,
            Location = new Point(44, 48),
            AutoSize = true
        };
        var lblSub = new Label
        {
            Text = "Vui lòng đăng nhập để bắt đầu ca làm việc",
            Font = UiTheme.FontBody,
            ForeColor = UiTheme.TextMuted,
            Location = new Point(44, 84),
            AutoSize = true
        };

        var lblUser = new Label
        {
            Text = "Tên đăng nhập",
            Font = UiTheme.FontBodyBold,
            ForeColor = UiTheme.TextPrimary,
            Location = new Point(44, 134),
            AutoSize = true
        };
        _txtUsername.Location = new Point(44, 158);
        _txtUsername.Size = new Size(330, 32);
        _txtUsername.Font = new Font("Segoe UI", 11f);
        _txtUsername.Text = "admin";

        var lblPass = new Label
        {
            Text = "Mật khẩu",
            Font = UiTheme.FontBodyBold,
            ForeColor = UiTheme.TextPrimary,
            Location = new Point(44, 206),
            AutoSize = true
        };
        _txtPassword.Location = new Point(44, 230);
        _txtPassword.Size = new Size(330, 32);
        _txtPassword.Font = new Font("Segoe UI", 11f);
        _txtPassword.Text = "Admin@123";

        _chkShowPassword.Text = "Hiển thị mật khẩu";
        _chkShowPassword.Location = new Point(44, 272);
        _chkShowPassword.AutoSize = true;
        _chkShowPassword.CheckedChanged += (_, _) => _txtPassword.UseSystemPasswordChar = !_chkShowPassword.Checked;

        _btnLogin.Location = new Point(44, 314);
        _btnLogin.Size = new Size(330, 44);
        _btnLogin.Click += (_, _) => PerformLogin();

        _lblDbStatus.Location = new Point(44, 372);
        _lblDbStatus.Size = new Size(330, 24);
        _lblDbStatus.Font = UiTheme.FontSmall;
        _lblDbStatus.ForeColor = UiTheme.TextMuted;

        var lnkConfigDb = new LinkLabel
        {
            Text = "⚙ Cấu hình kết nối SQL Server",
            Location = new Point(44, 404),
            AutoSize = true,
            LinkColor = UiTheme.Primary
        };
        lnkConfigDb.Click += (_, _) =>
        {
            using var frm = new FrmCauHinhDb();
            if (frm.ShowDialog(this) == DialogResult.OK)
                CheckDatabaseConnection();
        };

        rightPanel.Controls.AddRange([
            lblHeader, lblSub, lblUser, _txtUsername, lblPass, _txtPassword,
            _chkShowPassword, _btnLogin, _lblDbStatus, lnkConfigDb
        ]);

        split.Controls.Add(leftPanel, 0, 0);
        split.Controls.Add(rightPanel, 1, 0);
        Controls.Add(split);

        AcceptButton = _btnLogin;
    }

    private void CheckDatabaseConnection()
    {
        if (DbHelper.TestConnection(out var err))
        {
            _lblDbStatus.ForeColor = UiTheme.Success;
            _lblDbStatus.Text = "● Đã sẵn sàng kết nối SQL Server";
        }
        else
        {
            _lblDbStatus.ForeColor = UiTheme.Danger;
            _lblDbStatus.Text = $"● Chưa kết nối được SQL Server ({err})";
        }
    }

    private void PerformLogin()
    {
        _btnLogin.Enabled = false;
        try
        {
            UiTheme.RunSafe(() =>
            {
                _taiKhoanBll.Login(_txtUsername.Text, _txtPassword.Text);
                DialogResult = DialogResult.OK;
                Close();
            });
        }
        finally
        {
            _btnLogin.Enabled = true;
        }
    }
}
