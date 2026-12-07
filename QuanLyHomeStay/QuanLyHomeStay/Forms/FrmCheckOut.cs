using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmCheckOut : Form
{
    private readonly DatPhongBLL _datPhongBll = new();
    private readonly DichVuBLL _dichVuBll = new();
    private readonly DatPhongDto _booking;
    private readonly List<SuDungDichVuDto> _services;

    private readonly DateTimePicker _dtpTraThucTe = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm" };
    private readonly ComboBox _cboTrangThaiPhong = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _numPhuPhi = new() { Maximum = 100_000_000, Increment = 20_000, ThousandsSeparator = true };
    private readonly NumericUpDown _numGiamGia = new() { Maximum = 100_000_000, Increment = 20_000, ThousandsSeparator = true };
    private readonly TextBox _txtGhiChu = new();
    private readonly CheckBox _chkThanhToanNgay = new() { Text = "Thanh toán ngay khi trả phòng", Checked = true, AutoSize = true };
    private readonly NumericUpDown _numSoTienTra = new() { Maximum = 500_000_000, Increment = 50_000, ThousandsSeparator = true };
    private readonly ComboBox _cboPhuongThuc = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtMaGiaoDich = new();

    private readonly DataGridView _dgvDetails = new();
    private readonly Label _lblSummary = new();

    private decimal _tongTienPhong;
    private decimal _tongTienDichVu;
    private decimal _tongThanhToan;

    public int CreatedMaHD { get; private set; }

    public FrmCheckOut(int maDatPhong)
    {
        _booking = _datPhongBll.GetById(maDatPhong);
        _services = _dichVuBll.GetSuDungByDatPhong(maDatPhong);
        _tongTienDichVu = _services.Sum(x => x.ThanhTien);

        Text = $"Trả phòng & Lập hóa đơn - {_booking.MaPhieu}";
        Size = new Size(760, 660);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = UiTheme.FontBody;

        _dtpTraThucTe.Value = DateTime.Now;
        BuildUi();
        Recalculate();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 2
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

        var infoLabel = new Label
        {
            Text = $"Khách hàng: {_booking.TenKhachHang} ({_booking.SoDienThoaiKhach})  |  Phòng: {_booking.DanhSachPhong}\nNhận thực tế: {(_booking.NgayNhanThucTe ?? _booking.NgayNhanDuKien):dd/MM/yyyy HH:mm}  |  Hình thức: {_booking.HinhThucThue}  |  Tiền cọc: {UiTheme.FormatVnd(_booking.TienCoc)}",
            Font = UiTheme.FontBodyBold,
            ForeColor = UiTheme.Primary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 8)
        };
        root.SetColumnSpan(infoLabel, 2);
        root.Controls.Add(infoLabel, 0, 0);

        root.Controls.Add(new Label { Text = "Thời gian trả phòng thực tế", Font = UiTheme.FontBodyBold, AutoSize = true }, 0, 1);
        root.Controls.Add(new Label { Text = "Trạng thái phòng sau trả", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 0, 0, 0) }, 1, 1);
        _dtpTraThucTe.Dock = DockStyle.Fill;
        _dtpTraThucTe.ValueChanged += (_, _) => Recalculate();
        _cboTrangThaiPhong.Items.AddRange([AppConstants.TrangThaiPhong.DangDonDep, AppConstants.TrangThaiPhong.Trong]);
        _cboTrangThaiPhong.SelectedIndex = 0;
        _cboTrangThaiPhong.Dock = DockStyle.Fill;
        _cboTrangThaiPhong.Margin = new Padding(8, 3, 0, 3);
        root.Controls.Add(_dtpTraThucTe, 0, 2);
        root.Controls.Add(_cboTrangThaiPhong, 1, 2);

        _dgvDetails.Dock = DockStyle.Fill;
        _dgvDetails.Height = 185;
        UiTheme.StyleDataGridView(_dgvDetails);
        root.SetColumnSpan(_dgvDetails, 2);
        root.Controls.Add(_dgvDetails, 0, 3);

        root.Controls.Add(new Label { Text = "Phụ phí (VNĐ)", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 4);
        root.Controls.Add(new Label { Text = "Giảm giá (VNĐ)", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 8, 0, 0) }, 1, 4);
        _numPhuPhi.Dock = DockStyle.Fill;
        _numGiamGia.Dock = DockStyle.Fill;
        _numGiamGia.Margin = new Padding(8, 3, 0, 3);
        _numPhuPhi.ValueChanged += (_, _) => Recalculate();
        _numGiamGia.ValueChanged += (_, _) => Recalculate();
        root.Controls.Add(_numPhuPhi, 0, 5);
        root.Controls.Add(_numGiamGia, 1, 5);

        root.Controls.Add(new Label { Text = "Ghi chú hóa đơn", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 6);
        root.SetColumnSpan(_txtGhiChu, 2);
        _txtGhiChu.Dock = DockStyle.Fill;
        root.Controls.Add(_txtGhiChu, 0, 7);

        _lblSummary.Font = UiTheme.FontSubtitle;
        _lblSummary.ForeColor = UiTheme.Danger;
        _lblSummary.AutoSize = true;
        _lblSummary.Margin = new Padding(0, 10, 0, 6);
        root.SetColumnSpan(_lblSummary, 2);
        root.Controls.Add(_lblSummary, 0, 8);

        _chkThanhToanNgay.CheckedChanged += (_, _) =>
        {
            _numSoTienTra.Enabled = _chkThanhToanNgay.Checked;
            _cboPhuongThuc.Enabled = _chkThanhToanNgay.Checked;
            _txtMaGiaoDich.Enabled = _chkThanhToanNgay.Checked;
        };
        root.SetColumnSpan(_chkThanhToanNgay, 2);
        root.Controls.Add(_chkThanhToanNgay, 0, 9);

        root.Controls.Add(new Label { Text = "Số tiền khách trả ngay", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 6, 0, 0) }, 0, 10);
        root.Controls.Add(new Label { Text = "Phương thức & Mã GD", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 6, 0, 0) }, 1, 10);
        _numSoTienTra.Dock = DockStyle.Fill;

        var payRight = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Margin = new Padding(8, 0, 0, 0) };
        payRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        payRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        _cboPhuongThuc.Items.AddRange(AppConstants.PhuongThucThanhToan.TatCa);
        _cboPhuongThuc.SelectedIndex = 0;
        _cboPhuongThuc.Dock = DockStyle.Fill;
        _txtMaGiaoDich.Dock = DockStyle.Fill;
        _txtMaGiaoDich.PlaceholderText = "Mã giao dịch...";
        payRight.Controls.Add(_cboPhuongThuc, 0, 0);
        payRight.Controls.Add(_txtMaGiaoDich, 1, 0);

        root.Controls.Add(_numSoTienTra, 0, 11);
        root.Controls.Add(payRight, 1, 11);

        var btnFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 12, 0, 0)
        };
        var btnConfirm = UiTheme.CreateButton("✔ Trả phòng & Xuất hóa đơn", ButtonKind.Primary, 210, 38);
        var btnCancel = UiTheme.CreateButton("Hủy", ButtonKind.Outline, 90, 38);
        btnConfirm.Click += (_, _) => ConfirmCheckOut();
        btnCancel.Click += (_, _) => Close();
        btnFlow.Controls.AddRange([btnCancel, btnConfirm]);
        root.SetColumnSpan(btnFlow, 2);
        root.Controls.Add(btnFlow, 0, 12);

        Controls.Add(root);
    }

    private void Recalculate()
    {
        var (tongPhong, roomLines, _) = _datPhongBll.TinhTienPhong(_booking, _dtpTraThucTe.Value);
        _tongTienPhong = tongPhong;

        var previewRows = roomLines.Select(x => new
        {
            x.LoaiKhoan,
            x.NoiDung,
            SoLuong = x.SoLuong.ToString("N0"),
            DonGia = UiTheme.FormatVnd(x.DonGia),
            ThanhTien = UiTheme.FormatVnd(x.ThanhTien)
        }).ToList();

        foreach (var dv in _services)
        {
            previewRows.Add(new
            {
                LoaiKhoan = "Dịch vụ",
                NoiDung = $"{dv.TenDV} ({dv.DonViTinh})",
                SoLuong = dv.SoLuong.ToString("N0"),
                DonGia = UiTheme.FormatVnd(dv.DonGia),
                ThanhTien = UiTheme.FormatVnd(dv.ThanhTien)
            });
        }

        _dgvDetails.DataSource = previewRows;
        UiTheme.SetGridHeaders(_dgvDetails,
            ("LoaiKhoan", "Khoản", true),
            ("NoiDung", "Nội dung", true),
            ("SoLuong", "SL", true),
            ("DonGia", "Đơn giá", true),
            ("ThanhTien", "Thành tiền", true));

        decimal truocCoc = Math.Max(0, _tongTienPhong + _tongTienDichVu + _numPhuPhi.Value - _numGiamGia.Value);
        decimal cocTru = Math.Min(_booking.TienCoc, truocCoc);
        _tongThanhToan = Math.Max(0, truocCoc - cocTru);

        _lblSummary.Text =
            $"Tiền phòng: {UiTheme.FormatVnd(_tongTienPhong)}  +  Dịch vụ: {UiTheme.FormatVnd(_tongTienDichVu)}  +  Phụ phí: {UiTheme.FormatVnd(_numPhuPhi.Value)}  -  Giảm: {UiTheme.FormatVnd(_numGiamGia.Value)}  -  Cọc: {UiTheme.FormatVnd(cocTru)}  =  CẦN THANH TOÁN: {UiTheme.FormatVnd(_tongThanhToan)}";
        _numSoTienTra.Value = Math.Clamp(_tongThanhToan, 0, _numSoTienTra.Maximum);
    }

    private void ConfirmCheckOut()
    {
        UiTheme.RunSafe(() =>
        {
            string trangThaiPhong = _cboTrangThaiPhong.SelectedItem?.ToString() ?? AppConstants.TrangThaiPhong.DangDonDep;
            decimal soTienTra = _chkThanhToanNgay.Checked ? _numSoTienTra.Value : 0;
            string? phuongThuc = _cboPhuongThuc.SelectedItem?.ToString();

            CreatedMaHD = _datPhongBll.CheckOutAndCreateInvoice(
                _booking.MaDatPhong,
                _dtpTraThucTe.Value,
                trangThaiPhong,
                _numPhuPhi.Value,
                _numGiamGia.Value,
                _txtGhiChu.Text,
                soTienTra,
                phuongThuc,
                _txtMaGiaoDich.Text);

            UiTheme.ShowSuccess("Trả phòng và lập hóa đơn thành công!");
            using var frmIn = new FrmInHoaDon(CreatedMaHD);
            frmIn.ShowDialog(this);

            DialogResult = DialogResult.OK;
            Close();
        });
    }
}
