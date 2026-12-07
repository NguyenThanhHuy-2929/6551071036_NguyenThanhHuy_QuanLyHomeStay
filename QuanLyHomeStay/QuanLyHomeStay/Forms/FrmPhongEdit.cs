using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmPhongEdit : Form
{
    private readonly PhongBLL _bll = new();
    private readonly LoaiPhongBLL _loaiPhongBll = new();
    private readonly PhongDto _dto;
    private List<LoaiPhongDto> _loaiPhongs = [];

    private readonly TextBox _txtSoPhong = new();
    private readonly TextBox _txtTenPhong = new();
    private readonly ComboBox _cboLoaiPhong = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _numTang = new() { Minimum = 1, Maximum = 50, Value = 1 };
    private readonly NumericUpDown _numGiaPhong = new() { Maximum = 100_000_000, Increment = 50_000, ThousandsSeparator = true };
    private readonly NumericUpDown _numSoKhach = new() { Minimum = 1, Maximum = 30, Value = 2 };
    private readonly ComboBox _cboTrangThai = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtGhiChu = new() { Multiline = true, Height = 54 };

    public FrmPhongEdit(PhongDto? dto = null)
    {
        _dto = dto ?? new PhongDto { Tang = 1, SoKhachToiDa = 2, TrangThai = AppConstants.TrangThaiPhong.Trong };
        Text = _dto.MaPhong > 0 ? "Cập nhật thông tin phòng" : "Thêm phòng mới";
        Size = new Size(490, 450);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = UiTheme.FontBody;

        BuildUi();
        LoadDropdowns();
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

        panel.Controls.Add(new Label { Text = "Mã / Số phòng *", Font = UiTheme.FontBodyBold, AutoSize = true }, 0, 0);
        panel.Controls.Add(new Label { Text = "Tên phòng *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 0, 0, 0) }, 1, 0);
        _txtSoPhong.Dock = DockStyle.Fill;
        _txtTenPhong.Dock = DockStyle.Fill;
        _txtTenPhong.Margin = new Padding(8, 3, 0, 3);
        panel.Controls.Add(_txtSoPhong, 0, 1);
        panel.Controls.Add(_txtTenPhong, 1, 1);

        panel.Controls.Add(new Label { Text = "Loại phòng *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 2);
        panel.Controls.Add(new Label { Text = "Tầng", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 8, 0, 0) }, 1, 2);
        _cboLoaiPhong.Dock = DockStyle.Fill;
        _numTang.Dock = DockStyle.Fill;
        _numTang.Margin = new Padding(8, 3, 0, 3);
        _cboLoaiPhong.SelectedIndexChanged += (_, _) =>
        {
            if (_dto.MaPhong == 0 && _cboLoaiPhong.SelectedItem is LoaiPhongDto lp)
            {
                _numGiaPhong.Value = Math.Clamp(lp.GiaTheoNgay, _numGiaPhong.Minimum, _numGiaPhong.Maximum);
                _numSoKhach.Value = Math.Clamp(lp.SucChuaToiDa, 1, 30);
            }
        };
        panel.Controls.Add(_cboLoaiPhong, 0, 3);
        panel.Controls.Add(_numTang, 1, 3);

        panel.Controls.Add(new Label { Text = "Giá phòng theo ngày (VNĐ)", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 4);
        panel.Controls.Add(new Label { Text = "Số khách tối đa", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 8, 0, 0) }, 1, 4);
        _numGiaPhong.Dock = DockStyle.Fill;
        _numSoKhach.Dock = DockStyle.Fill;
        _numSoKhach.Margin = new Padding(8, 3, 0, 3);
        panel.Controls.Add(_numGiaPhong, 0, 5);
        panel.Controls.Add(_numSoKhach, 1, 5);

        panel.Controls.Add(new Label { Text = "Trạng thái phòng", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 6);
        panel.SetColumnSpan(_cboTrangThai, 2);
        _cboTrangThai.Dock = DockStyle.Fill;
        panel.Controls.Add(_cboTrangThai, 0, 7);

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
        var btnSave = UiTheme.CreateButton("💾 Lưu phòng", ButtonKind.Primary, 120, 36);
        var btnCancel = UiTheme.CreateButton("Hủy", ButtonKind.Outline, 90, 36);
        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => Close();
        btnFlow.Controls.AddRange([btnCancel, btnSave]);
        panel.SetColumnSpan(btnFlow, 2);
        panel.Controls.Add(btnFlow, 0, 10);

        Controls.Add(panel);
        AcceptButton = btnSave;
    }

    private void LoadDropdowns()
    {
        _loaiPhongs = _loaiPhongBll.GetAll();
        _cboLoaiPhong.DataSource = _loaiPhongs;
        _cboLoaiPhong.DisplayMember = "TenLoai";
        _cboLoaiPhong.ValueMember = "MaLoai";

        _cboTrangThai.Items.AddRange(AppConstants.TrangThaiPhong.TatCa);
    }

    private void LoadData()
    {
        _txtSoPhong.Text = _dto.SoPhong;
        _txtTenPhong.Text = _dto.TenPhong;
        if (_dto.MaLoai > 0)
            _cboLoaiPhong.SelectedValue = _dto.MaLoai;
        else if (_loaiPhongs.Count > 0)
        {
            _cboLoaiPhong.SelectedIndex = 0;
            _dto.GiaPhong = _loaiPhongs[0].GiaTheoNgay;
            _dto.SoKhachToiDa = _loaiPhongs[0].SucChuaToiDa;
        }
        _numTang.Value = Math.Clamp(_dto.Tang, 1, 50);
        _numGiaPhong.Value = Math.Clamp(_dto.GiaPhong, _numGiaPhong.Minimum, _numGiaPhong.Maximum);
        _numSoKhach.Value = Math.Clamp(_dto.SoKhachToiDa, 1, 30);
        _cboTrangThai.SelectedItem = _dto.TrangThai;
        if (_cboTrangThai.SelectedIndex < 0)
            _cboTrangThai.SelectedIndex = 0;
        _txtGhiChu.Text = _dto.GhiChu ?? "";
    }

    private void Save()
    {
        UiTheme.RunSafe(() =>
        {
            _dto.SoPhong = _txtSoPhong.Text;
            _dto.TenPhong = _txtTenPhong.Text;
            _dto.MaLoai = _cboLoaiPhong.SelectedValue is int id ? id : 0;
            _dto.Tang = (int)_numTang.Value;
            _dto.GiaPhong = _numGiaPhong.Value;
            _dto.SoKhachToiDa = (int)_numSoKhach.Value;
            _dto.TrangThai = _cboTrangThai.SelectedItem?.ToString() ?? AppConstants.TrangThaiPhong.Trong;
            _dto.GhiChu = _txtGhiChu.Text;

            _bll.Save(_dto);
            DialogResult = DialogResult.OK;
            Close();
        });
    }
}
