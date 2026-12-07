using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmLoaiPhongEdit : Form
{
    private readonly LoaiPhongBLL _bll = new();
    private readonly LoaiPhongDto _dto;

    private readonly TextBox _txtTenLoai = new();
    private readonly NumericUpDown _numGiaNgay = new() { Maximum = 100_000_000, Increment = 50_000, ThousandsSeparator = true };
    private readonly NumericUpDown _numGiaGio = new() { Maximum = 50_000_000, Increment = 20_000, ThousandsSeparator = true };
    private readonly NumericUpDown _numSucChua = new() { Minimum = 1, Maximum = 30, Value = 2 };
    private readonly TextBox _txtTienNghi = new() { Multiline = true, Height = 56 };
    private readonly TextBox _txtMoTa = new() { Multiline = true, Height = 56 };

    public FrmLoaiPhongEdit(LoaiPhongDto? dto = null)
    {
        _dto = dto ?? new LoaiPhongDto { SucChuaToiDa = 2, GiaTheoNgay = 500000, GiaTheoGio = 120000 };
        Text = _dto.MaLoai > 0 ? "Cập nhật loại phòng" : "Thêm loại phòng mới";
        Size = new Size(480, 460);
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

        panel.Controls.Add(new Label { Text = "Tên loại phòng *", Font = UiTheme.FontBodyBold, AutoSize = true }, 0, 0);
        panel.SetColumnSpan(_txtTenLoai, 2);
        _txtTenLoai.Dock = DockStyle.Fill;
        panel.Controls.Add(_txtTenLoai, 0, 1);

        panel.Controls.Add(new Label { Text = "Giá theo ngày (VNĐ)", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 2);
        panel.Controls.Add(new Label { Text = "Giá theo giờ (VNĐ)", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 8, 0, 0) }, 1, 2);
        _numGiaNgay.Dock = DockStyle.Fill;
        _numGiaGio.Dock = DockStyle.Fill;
        _numGiaGio.Margin = new Padding(8, 3, 0, 3);
        panel.Controls.Add(_numGiaNgay, 0, 3);
        panel.Controls.Add(_numGiaGio, 1, 3);

        panel.Controls.Add(new Label { Text = "Sức chứa tối đa (khách)", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 4);
        _numSucChua.Dock = DockStyle.Fill;
        panel.Controls.Add(_numSucChua, 0, 5);

        panel.Controls.Add(new Label { Text = "Tiện nghi", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 6);
        panel.SetColumnSpan(_txtTienNghi, 2);
        _txtTienNghi.Dock = DockStyle.Fill;
        panel.Controls.Add(_txtTienNghi, 0, 7);

        panel.Controls.Add(new Label { Text = "Mô tả", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 8);
        panel.SetColumnSpan(_txtMoTa, 2);
        _txtMoTa.Dock = DockStyle.Fill;
        panel.Controls.Add(_txtMoTa, 0, 9);

        var btnFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 12, 0, 0)
        };
        var btnSave = UiTheme.CreateButton("💾 Lưu", ButtonKind.Primary, 110, 36);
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
        _txtTenLoai.Text = _dto.TenLoai;
        _numGiaNgay.Value = Math.Clamp(_dto.GiaTheoNgay, _numGiaNgay.Minimum, _numGiaNgay.Maximum);
        _numGiaGio.Value = Math.Clamp(_dto.GiaTheoGio, _numGiaGio.Minimum, _numGiaGio.Maximum);
        _numSucChua.Value = Math.Clamp(_dto.SucChuaToiDa, 1, 30);
        _txtTienNghi.Text = _dto.TienNghi ?? "";
        _txtMoTa.Text = _dto.MoTa ?? "";
    }

    private void Save()
    {
        UiTheme.RunSafe(() =>
        {
            _dto.TenLoai = _txtTenLoai.Text;
            _dto.GiaTheoNgay = _numGiaNgay.Value;
            _dto.GiaTheoGio = _numGiaGio.Value;
            _dto.SucChuaToiDa = (int)_numSucChua.Value;
            _dto.TienNghi = _txtTienNghi.Text;
            _dto.MoTa = _txtMoTa.Text;
            _bll.Save(_dto);
            DialogResult = DialogResult.OK;
            Close();
        });
    }
}
