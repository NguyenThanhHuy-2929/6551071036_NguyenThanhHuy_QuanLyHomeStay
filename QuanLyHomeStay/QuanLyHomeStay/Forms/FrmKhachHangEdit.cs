using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmKhachHangEdit : Form
{
    private readonly KhachHangBLL _bll = new();
    private readonly KhachHangDto _dto;

    private readonly TextBox _txtHoTen = new();
    private readonly TextBox _txtSDT = new();
    private readonly TextBox _txtEmail = new();
    private readonly TextBox _txtCCCD = new();
    private readonly TextBox _txtDiaChi = new();
    private readonly TextBox _txtGhiChu = new() { Multiline = true, Height = 56 };

    public int SavedMaKH { get; private set; }

    public FrmKhachHangEdit(KhachHangDto? dto = null)
    {
        _dto = dto ?? new KhachHangDto();
        Text = _dto.MaKH > 0 ? "Cập nhật thông tin khách hàng" : "Thêm khách hàng mới";
        Size = new Size(480, 440);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = UiTheme.FontBody;

        BuildUi();
        LoadData();
    }

    private void BuildUi()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 2
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

        panel.Controls.Add(new Label { Text = "Họ tên khách hàng *", Font = UiTheme.FontBodyBold, AutoSize = true }, 0, 0);
        panel.SetColumnSpan(_txtHoTen, 2);
        _txtHoTen.Dock = DockStyle.Fill;
        panel.Controls.Add(_txtHoTen, 0, 1);

        panel.Controls.Add(new Label { Text = "Số điện thoại *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 2);
        panel.Controls.Add(new Label { Text = "Số CCCD / CMND", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 8, 0, 0) }, 1, 2);
        _txtSDT.Dock = DockStyle.Fill;
        _txtCCCD.Dock = DockStyle.Fill;
        _txtCCCD.Margin = new Padding(8, 3, 0, 3);
        panel.Controls.Add(_txtSDT, 0, 3);
        panel.Controls.Add(_txtCCCD, 1, 3);

        panel.Controls.Add(new Label { Text = "Email", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 4);
        panel.SetColumnSpan(_txtEmail, 2);
        _txtEmail.Dock = DockStyle.Fill;
        panel.Controls.Add(_txtEmail, 0, 5);

        panel.Controls.Add(new Label { Text = "Địa chỉ", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 6);
        panel.SetColumnSpan(_txtDiaChi, 2);
        _txtDiaChi.Dock = DockStyle.Fill;
        panel.Controls.Add(_txtDiaChi, 0, 7);

        panel.Controls.Add(new Label { Text = "Ghi chú", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 8);
        panel.SetColumnSpan(_txtGhiChu, 2);
        _txtGhiChu.Dock = DockStyle.Fill;
        panel.Controls.Add(_txtGhiChu, 0, 9);

        var btnFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 14, 0, 0)
        };
        var btnSave = UiTheme.CreateButton("💾 Lưu khách hàng", ButtonKind.Primary, 150, 36);
        var btnCancel = UiTheme.CreateButton("Hủy", ButtonKind.Outline, 90, 36);
        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => Close();
        btnFlow.Controls.AddRange([btnCancel, btnSave]);
        panel.SetColumnSpan(btnFlow, 2);
        panel.Controls.Add(btnFlow, 0, 10);

        Controls.Add(panel);
        AcceptButton = btnSave;
    }

    private void LoadData()
    {
        _txtHoTen.Text = _dto.HoTen;
        _txtSDT.Text = _dto.SoDienThoai;
        _txtEmail.Text = _dto.Email ?? "";
        _txtCCCD.Text = _dto.CCCD ?? "";
        _txtDiaChi.Text = _dto.DiaChi ?? "";
        _txtGhiChu.Text = _dto.GhiChu ?? "";
    }

    private void Save()
    {
        UiTheme.RunSafe(() =>
        {
            _dto.HoTen = _txtHoTen.Text;
            _dto.SoDienThoai = _txtSDT.Text;
            _dto.Email = _txtEmail.Text;
            _dto.CCCD = _txtCCCD.Text;
            _dto.DiaChi = _txtDiaChi.Text;
            _dto.GhiChu = _txtGhiChu.Text;
            SavedMaKH = _bll.Save(_dto);
            DialogResult = DialogResult.OK;
            Close();
        });
    }
}
