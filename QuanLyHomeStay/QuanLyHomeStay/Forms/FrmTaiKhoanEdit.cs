using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmTaiKhoanEdit : Form
{
    private readonly TaiKhoanBLL _bll = new();
    private readonly TaiKhoanDto? _existingTk;
    private readonly NhanVienDto _nv;

    private readonly TextBox _txtHoTen = new();
    private readonly ComboBox _cboGioiTinh = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker _dtpNgaySinh = new() { Format = DateTimePickerFormat.Short, ShowCheckBox = true };
    private readonly TextBox _txtSDT = new();
    private readonly TextBox _txtEmail = new();
    private readonly TextBox _txtCCCD = new();
    private readonly TextBox _txtDiaChi = new();
    private readonly TextBox _txtChucVu = new();
    private readonly TextBox _txtUsername = new();
    private readonly TextBox _txtPassword = new() { UseSystemPasswordChar = true };
    private readonly ComboBox _cboVaiTro = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly CheckBox _chkTrangThaiNV = new() { Text = "Nhân viên đang làm việc", Checked = true, AutoSize = true };
    private readonly CheckBox _chkTrangThaiTK = new() { Text = "Tài khoản đang hoạt động", Checked = true, AutoSize = true };

    public FrmTaiKhoanEdit(TaiKhoanDto? existingTk = null)
    {
        _existingTk = existingTk;
        _nv = existingTk is not null
            ? (_bll.GetNhanVienById(existingTk.MaNV) ?? new NhanVienDto { MaNV = existingTk.MaNV })
            : new NhanVienDto { GioiTinh = "Nam", ChucVu = "Lễ tân", TrangThai = true };

        Text = existingTk is not null ? $"Cập nhật nhân viên - {existingTk.TenDangNhap}" : "Thêm nhân viên & tài khoản mới";
        Size = new Size(560, 560);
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
            Padding = new Padding(18),
            ColumnCount = 2
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

        panel.Controls.Add(new Label { Text = "Họ tên nhân viên *", Font = UiTheme.FontBodyBold, AutoSize = true }, 0, 0);
        panel.Controls.Add(new Label { Text = "Giới tính", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 0, 0, 0) }, 1, 0);
        _txtHoTen.Dock = DockStyle.Fill;
        _cboGioiTinh.Items.AddRange(["Nam", "Nữ", "Khác"]);
        _cboGioiTinh.SelectedIndex = 0;
        _cboGioiTinh.Dock = DockStyle.Fill;
        _cboGioiTinh.Margin = new Padding(8, 3, 0, 3);
        panel.Controls.Add(_txtHoTen, 0, 1);
        panel.Controls.Add(_cboGioiTinh, 1, 1);

        panel.Controls.Add(new Label { Text = "Ngày sinh", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 2);
        panel.Controls.Add(new Label { Text = "Số điện thoại *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 8, 0, 0) }, 1, 2);
        _dtpNgaySinh.Dock = DockStyle.Fill;
        _txtSDT.Dock = DockStyle.Fill;
        _txtSDT.Margin = new Padding(8, 3, 0, 3);
        panel.Controls.Add(_dtpNgaySinh, 0, 3);
        panel.Controls.Add(_txtSDT, 1, 3);

        panel.Controls.Add(new Label { Text = "Email", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 4);
        panel.Controls.Add(new Label { Text = "CCCD / CMND", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 8, 0, 0) }, 1, 4);
        _txtEmail.Dock = DockStyle.Fill;
        _txtCCCD.Dock = DockStyle.Fill;
        _txtCCCD.Margin = new Padding(8, 3, 0, 3);
        panel.Controls.Add(_txtEmail, 0, 5);
        panel.Controls.Add(_txtCCCD, 1, 5);

        panel.Controls.Add(new Label { Text = "Chức vụ *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 6);
        panel.Controls.Add(new Label { Text = "Địa chỉ", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 8, 0, 0) }, 1, 6);
        _txtChucVu.Dock = DockStyle.Fill;
        _txtDiaChi.Dock = DockStyle.Fill;
        _txtDiaChi.Margin = new Padding(8, 3, 0, 3);
        panel.Controls.Add(_txtChucVu, 0, 7);
        panel.Controls.Add(_txtDiaChi, 1, 7);

        panel.Controls.Add(new Label { Text = "Tên đăng nhập *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 10, 0, 0) }, 0, 8);
        panel.Controls.Add(new Label { Text = "Phân quyền (Vai trò) *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 10, 0, 0) }, 1, 8);
        _txtUsername.Dock = DockStyle.Fill;
        _cboVaiTro.Items.AddRange([AppConstants.VaiTro.NhanVien, AppConstants.VaiTro.Admin]);
        _cboVaiTro.SelectedIndex = 0;
        _cboVaiTro.Dock = DockStyle.Fill;
        _cboVaiTro.Margin = new Padding(8, 3, 0, 3);
        panel.Controls.Add(_txtUsername, 0, 9);
        panel.Controls.Add(_cboVaiTro, 1, 9);

        if (_existingTk is null)
        {
            panel.Controls.Add(new Label { Text = "Mật khẩu khởi tạo (>= 6 ký tự) *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 10);
            panel.SetColumnSpan(_txtPassword, 2);
            _txtPassword.Dock = DockStyle.Fill;
            panel.Controls.Add(_txtPassword, 0, 11);
        }

        _chkTrangThaiNV.Margin = new Padding(0, 10, 0, 0);
        _chkTrangThaiTK.Margin = new Padding(8, 10, 0, 0);
        panel.Controls.Add(_chkTrangThaiNV, 0, 12);
        panel.Controls.Add(_chkTrangThaiTK, 1, 12);

        var btnFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 14, 0, 0)
        };
        var btnSave = UiTheme.CreateButton("💾 Lưu thông tin", ButtonKind.Primary, 145, 36);
        var btnCancel = UiTheme.CreateButton("Hủy", ButtonKind.Outline, 90, 36);
        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => Close();
        btnFlow.Controls.AddRange([btnCancel, btnSave]);
        panel.SetColumnSpan(btnFlow, 2);
        panel.Controls.Add(btnFlow, 0, 13);

        Controls.Add(panel);
    }

    private void LoadData()
    {
        _txtHoTen.Text = _nv.HoTen;
        _cboGioiTinh.SelectedItem = _nv.GioiTinh;
        if (_cboGioiTinh.SelectedIndex < 0) _cboGioiTinh.SelectedIndex = 0;
        if (_nv.NgaySinh.HasValue)
        {
            _dtpNgaySinh.Checked = true;
            _dtpNgaySinh.Value = _nv.NgaySinh.Value;
        }
        else
        {
            _dtpNgaySinh.Checked = false;
        }
        _txtSDT.Text = _nv.SoDienThoai;
        _txtEmail.Text = _nv.Email ?? "";
        _txtCCCD.Text = _nv.CCCD ?? "";
        _txtChucVu.Text = _nv.ChucVu;
        _txtDiaChi.Text = _nv.DiaChi ?? "";
        _chkTrangThaiNV.Checked = _nv.TrangThai;

        if (_existingTk is not null)
        {
            _txtUsername.Text = _existingTk.TenDangNhap;
            _txtUsername.ReadOnly = true;
            _cboVaiTro.SelectedItem = _existingTk.VaiTro;
            _chkTrangThaiTK.Checked = _existingTk.TrangThai;
        }
    }

    private void Save()
    {
        UiTheme.RunSafe(() =>
        {
            _nv.HoTen = _txtHoTen.Text;
            _nv.GioiTinh = _cboGioiTinh.SelectedItem?.ToString() ?? "Nam";
            _nv.NgaySinh = _dtpNgaySinh.Checked ? _dtpNgaySinh.Value.Date : null;
            _nv.SoDienThoai = _txtSDT.Text;
            _nv.Email = _txtEmail.Text;
            _nv.CCCD = _txtCCCD.Text;
            _nv.ChucVu = _txtChucVu.Text;
            _nv.DiaChi = _txtDiaChi.Text;
            _nv.TrangThai = _chkTrangThaiNV.Checked;

            string vaiTro = _cboVaiTro.SelectedItem?.ToString() ?? AppConstants.VaiTro.NhanVien;

            if (_existingTk is null)
            {
                _bll.CreateNhanVienVaTaiKhoan(_nv, _txtUsername.Text, _txtPassword.Text, vaiTro, _chkTrangThaiTK.Checked);
                UiTheme.ShowSuccess("Đã tạo nhân viên và tài khoản mới!");
            }
            else
            {
                _existingTk.VaiTro = vaiTro;
                _existingTk.TrangThai = _chkTrangThaiTK.Checked;
                _bll.UpdateNhanVienVaTaiKhoan(_nv, _existingTk);
                UiTheme.ShowSuccess("Đã cập nhật thông tin nhân viên & tài khoản!");
            }

            DialogResult = DialogResult.OK;
            Close();
        });
    }
}
