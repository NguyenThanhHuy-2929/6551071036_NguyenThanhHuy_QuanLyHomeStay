using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmGhiNhanDichVu : Form
{
    private readonly DichVuBLL _dichVuBll = new();
    private readonly DatPhongBLL _datPhongBll = new();

    private readonly ComboBox _cboBooking = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboPhong = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboDichVu = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _numSoLuong = new() { Minimum = 1, Maximum = 100, Value = 1 };
    private readonly TextBox _txtGhiChu = new();
    private readonly Label _lblThanhTien = new();

    private List<DatPhongDto> _activeBookings = [];
    private List<DichVuDto> _services = [];

    public FrmGhiNhanDichVu(int? preselectMaDatPhong = null)
    {
        Text = "Ghi nhận sử dụng dịch vụ";
        Size = new Size(490, 400);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = UiTheme.FontBody;

        BuildUi();
        LoadDropdowns(preselectMaDatPhong);
    }

    private void BuildUi()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 2
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55f));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45f));

        panel.Controls.Add(new Label { Text = "Phiếu đặt phòng đang ở *", Font = UiTheme.FontBodyBold, AutoSize = true }, 0, 0);
        panel.SetColumnSpan(_cboBooking, 2);
        _cboBooking.Dock = DockStyle.Fill;
        _cboBooking.SelectedIndexChanged += (_, _) => LoadRoomsOfBooking();
        panel.Controls.Add(_cboBooking, 0, 1);

        panel.Controls.Add(new Label { Text = "Phòng sử dụng", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 2);
        panel.SetColumnSpan(_cboPhong, 2);
        _cboPhong.Dock = DockStyle.Fill;
        panel.Controls.Add(_cboPhong, 0, 3);

        panel.Controls.Add(new Label { Text = "Dịch vụ *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 4);
        panel.Controls.Add(new Label { Text = "Số lượng *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 8, 0, 0) }, 1, 4);
        _cboDichVu.Dock = DockStyle.Fill;
        _numSoLuong.Dock = DockStyle.Fill;
        _numSoLuong.Margin = new Padding(8, 3, 0, 3);
        _cboDichVu.SelectedIndexChanged += (_, _) => UpdateTotal();
        _numSoLuong.ValueChanged += (_, _) => UpdateTotal();
        panel.Controls.Add(_cboDichVu, 0, 5);
        panel.Controls.Add(_numSoLuong, 1, 5);

        panel.Controls.Add(new Label { Text = "Ghi chú", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 6);
        panel.SetColumnSpan(_txtGhiChu, 2);
        _txtGhiChu.Dock = DockStyle.Fill;
        panel.Controls.Add(_txtGhiChu, 0, 7);

        _lblThanhTien.Font = UiTheme.FontSubtitle;
        _lblThanhTien.ForeColor = UiTheme.Primary;
        _lblThanhTien.AutoSize = true;
        _lblThanhTien.Margin = new Padding(0, 12, 0, 4);
        panel.SetColumnSpan(_lblThanhTien, 2);
        panel.Controls.Add(_lblThanhTien, 0, 8);

        var btnFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 10, 0, 0)
        };
        var btnSave = UiTheme.CreateButton("✔ Ghi nhận dịch vụ", ButtonKind.Primary, 160, 36);
        var btnCancel = UiTheme.CreateButton("Hủy", ButtonKind.Outline, 90, 36);
        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => Close();
        btnFlow.Controls.AddRange([btnCancel, btnSave]);
        panel.SetColumnSpan(btnFlow, 2);
        panel.Controls.Add(btnFlow, 0, 9);

        Controls.Add(panel);
    }

    private void LoadDropdowns(int? preselectMaDatPhong)
    {
        _activeBookings = _datPhongBll.GetAll(null, AppConstants.TrangThaiDatPhong.DaNhanPhong);
        _cboBooking.DataSource = _activeBookings.Select(b => new
        {
            b.MaDatPhong,
            Display = $"{b.MaPhieu} - {b.TenKhachHang} ({b.DanhSachPhong})"
        }).ToList();
        _cboBooking.DisplayMember = "Display";
        _cboBooking.ValueMember = "MaDatPhong";

        if (preselectMaDatPhong.HasValue)
            _cboBooking.SelectedValue = preselectMaDatPhong.Value;

        _services = _dichVuBll.GetAll(onlyActive: true);
        _cboDichVu.DataSource = _services.Select(s => new
        {
            s.MaDV,
            Display = $"{s.TenDV} ({UiTheme.FormatVnd(s.DonGia)}/{s.DonViTinh})"
        }).ToList();
        _cboDichVu.DisplayMember = "Display";
        _cboDichVu.ValueMember = "MaDV";

        LoadRoomsOfBooking();
        UpdateTotal();
    }

    private void LoadRoomsOfBooking()
    {
        if (_cboBooking.SelectedValue is not int maDatPhong)
        {
            _cboPhong.DataSource = null;
            return;
        }

        var detail = _datPhongBll.GetById(maDatPhong);
        _cboPhong.DataSource = detail.ChiTietPhongs.Select(r => new
        {
            r.MaPhong,
            Display = $"{r.SoPhong} - {r.TenPhong}"
        }).ToList();
        _cboPhong.DisplayMember = "Display";
        _cboPhong.ValueMember = "MaPhong";
    }

    private void UpdateTotal()
    {
        if (_cboDichVu.SelectedValue is not int maDV)
        {
            _lblThanhTien.Text = "Thành tiền: 0 đ";
            return;
        }
        var dv = _services.FirstOrDefault(x => x.MaDV == maDV);
        decimal total = (dv?.DonGia ?? 0) * _numSoLuong.Value;
        _lblThanhTien.Text = $"Thành tiền: {UiTheme.FormatVnd(total)}";
    }

    private void Save()
    {
        UiTheme.RunSafe(() =>
        {
            if (_cboBooking.SelectedValue is not int maDatPhong)
                throw new BusinessException("Không có phiếu đặt phòng đang ở để ghi nhận dịch vụ.");
            if (_cboDichVu.SelectedValue is not int maDV)
                throw new BusinessException("Vui lòng chọn dịch vụ.");

            var dv = _services.First(x => x.MaDV == maDV);
            int? maPhong = _cboPhong.SelectedValue is int pId ? pId : null;
            _dichVuBll.AddSuDungDichVu(maDatPhong, maPhong, maDV, (int)_numSoLuong.Value, dv.DonGia, _txtGhiChu.Text);
            UiTheme.ShowSuccess("Ghi nhận dịch vụ thành công!");
            DialogResult = DialogResult.OK;
            Close();
        });
    }
}
