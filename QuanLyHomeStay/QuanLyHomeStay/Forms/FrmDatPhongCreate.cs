using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmDatPhongCreate : Form
{
    private readonly DatPhongBLL _datPhongBll = new();
    private readonly KhachHangBLL _khachHangBll = new();
    private readonly PhongBLL _phongBll = new();

    private readonly ComboBox _cboKhachHang = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker _dtpNhan = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm" };
    private readonly DateTimePicker _dtpTra = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm" };
    private readonly ComboBox _cboHinhThuc = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _numSoKhach = new() { Minimum = 1, Maximum = 30, Value = 2 };
    private readonly NumericUpDown _numTienCoc = new() { Maximum = 100_000_000, Increment = 50_000, ThousandsSeparator = true };
    private readonly TextBox _txtGhiChu = new();
    private readonly CheckBox _chkNhanNgay = new() { Text = "Nhận phòng ngay (Check-in trực tiếp)", AutoSize = true };
    private readonly CheckedListBox _clbPhong = new() { CheckOnClick = true };
    private readonly Label _lblTamTinh = new();

    private List<PhongDto> _availableRooms = [];

    public FrmDatPhongCreate()
    {
        Text = "Tạo phiếu đặt phòng mới";
        Size = new Size(680, 610);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = UiTheme.FontBody;

        BuildUi();
        LoadCustomers();
        _dtpNhan.Value = DateTime.Today.AddHours(14);
        _dtpTra.Value = DateTime.Today.AddDays(1).AddHours(12);
        CheckAvailableRooms();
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

        // Customer row
        root.Controls.Add(new Label { Text = "Khách hàng *", Font = UiTheme.FontBodyBold, AutoSize = true }, 0, 0);
        var custPanel = new Panel { Dock = DockStyle.Fill, Height = 32 };
        var btnAddCust = UiTheme.CreateButton("+ Khách mới", ButtonKind.Outline, 105, 28);
        btnAddCust.Dock = DockStyle.Right;
        btnAddCust.Click += (_, _) =>
        {
            using var frm = new FrmKhachHangEdit();
            if (frm.ShowDialog(this) == DialogResult.OK)
                LoadCustomers(frm.SavedMaKH);
        };
        _cboKhachHang.Dock = DockStyle.Fill;
        custPanel.Controls.Add(_cboKhachHang);
        custPanel.Controls.Add(btnAddCust);
        root.SetColumnSpan(custPanel, 2);
        root.Controls.Add(custPanel, 0, 1);

        // Dates row
        root.Controls.Add(new Label { Text = "Ngày nhận dự kiến *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 2);
        root.Controls.Add(new Label { Text = "Ngày trả dự kiến *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 8, 0, 0) }, 1, 2);
        _dtpNhan.Dock = DockStyle.Fill;
        _dtpTra.Dock = DockStyle.Fill;
        _dtpTra.Margin = new Padding(8, 3, 0, 3);
        _dtpNhan.ValueChanged += (_, _) => CheckAvailableRooms();
        _dtpTra.ValueChanged += (_, _) => CheckAvailableRooms();
        root.Controls.Add(_dtpNhan, 0, 3);
        root.Controls.Add(_dtpTra, 1, 3);

        // Mode & Guests
        root.Controls.Add(new Label { Text = "Hình thức thuê", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 4);
        root.Controls.Add(new Label { Text = "Số lượng khách", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 8, 0, 0) }, 1, 4);
        _cboHinhThuc.Items.AddRange(AppConstants.HinhThucThue.TatCa);
        _cboHinhThuc.SelectedIndex = 0;
        _cboHinhThuc.Dock = DockStyle.Fill;
        _cboHinhThuc.SelectedIndexChanged += (_, _) => CheckAvailableRooms();
        _numSoKhach.Dock = DockStyle.Fill;
        _numSoKhach.Margin = new Padding(8, 3, 0, 3);
        root.Controls.Add(_cboHinhThuc, 0, 5);
        root.Controls.Add(_numSoKhach, 1, 5);

        // Available rooms header + button
        var roomLblPanel = new Panel { Dock = DockStyle.Fill, Height = 30, Margin = new Padding(0, 8, 0, 0) };
        var lblRooms = new Label { Text = "Chọn phòng trống phù hợp thời gian *", Font = UiTheme.FontBodyBold, Dock = DockStyle.Left, AutoSize = true };
        var btnCheck = UiTheme.CreateButton("🔄 Kiểm tra phòng trống", ButtonKind.Secondary, 165, 28);
        btnCheck.Dock = DockStyle.Right;
        btnCheck.Click += (_, _) => CheckAvailableRooms();
        roomLblPanel.Controls.AddRange([lblRooms, btnCheck]);
        root.SetColumnSpan(roomLblPanel, 2);
        root.Controls.Add(roomLblPanel, 0, 6);

        _clbPhong.Dock = DockStyle.Fill;
        _clbPhong.Height = 145;
        _clbPhong.ItemCheck += (_, e) => BeginInvoke(UpdateEstimatedPrice);
        root.SetColumnSpan(_clbPhong, 2);
        root.Controls.Add(_clbPhong, 0, 7);

        // Deposit & Note
        root.Controls.Add(new Label { Text = "Tiền cọc (VNĐ)", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 8);
        root.Controls.Add(new Label { Text = "Ghi chú đặt phòng", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 8, 0, 0) }, 1, 8);
        _numTienCoc.Dock = DockStyle.Fill;
        _txtGhiChu.Dock = DockStyle.Fill;
        _txtGhiChu.Margin = new Padding(8, 3, 0, 3);
        root.Controls.Add(_numTienCoc, 0, 9);
        root.Controls.Add(_txtGhiChu, 1, 9);

        // Check-in immediately + estimate
        _chkNhanNgay.Margin = new Padding(0, 10, 0, 4);
        _lblTamTinh.Font = UiTheme.FontBodyBold;
        _lblTamTinh.ForeColor = UiTheme.Primary;
        _lblTamTinh.AutoSize = true;
        _lblTamTinh.Margin = new Padding(8, 10, 0, 4);
        root.Controls.Add(_chkNhanNgay, 0, 10);
        root.Controls.Add(_lblTamTinh, 1, 10);

        // Buttons
        var btnFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 10, 0, 0)
        };
        var btnSave = UiTheme.CreateButton("✔ Xác nhận đặt phòng", ButtonKind.Primary, 175, 38);
        var btnCancel = UiTheme.CreateButton("Đóng", ButtonKind.Outline, 90, 38);
        btnSave.Click += (_, _) => SaveBooking();
        btnCancel.Click += (_, _) => Close();
        btnFlow.Controls.AddRange([btnCancel, btnSave]);
        root.SetColumnSpan(btnFlow, 2);
        root.Controls.Add(btnFlow, 0, 11);

        Controls.Add(root);
    }

    private void LoadCustomers(int? selectMaKH = null)
    {
        var customers = _khachHangBll.GetAll();
        var display = customers.Select(c => new
        {
            c.MaKH,
            Display = $"{c.HoTen} ({c.SoDienThoai})"
        }).ToList();

        _cboKhachHang.DataSource = display;
        _cboKhachHang.DisplayMember = "Display";
        _cboKhachHang.ValueMember = "MaKH";

        if (selectMaKH.HasValue)
            _cboKhachHang.SelectedValue = selectMaKH.Value;
    }

    private void CheckAvailableRooms()
    {
        if (_dtpTra.Value <= _dtpNhan.Value)
        {
            _clbPhong.Items.Clear();
            _lblTamTinh.Text = "Ngày trả phải sau ngày nhận";
            return;
        }

        UiTheme.RunSafe(() =>
        {
            _availableRooms = _phongBll.GetAvailableRooms(_dtpNhan.Value, _dtpTra.Value);
            bool theoGio = _cboHinhThuc.SelectedItem?.ToString() == AppConstants.HinhThucThue.TheoGio;
            _clbPhong.Items.Clear();
            foreach (var r in _availableRooms)
            {
                decimal price = theoGio ? r.GiaTheoGio : r.GiaPhong;
                string unit = theoGio ? "giờ" : "ngày";
                _clbPhong.Items.Add($"{r.SoPhong} - {r.TenPhong} ({r.TenLoai}) | {UiTheme.FormatVnd(price)}/{unit} | Tối đa {r.SoKhachToiDa} khách");
            }
            UpdateEstimatedPrice();
        });
    }

    private void UpdateEstimatedPrice()
    {
        if (_dtpTra.Value <= _dtpNhan.Value || _clbPhong.CheckedIndices.Count == 0)
        {
            _lblTamTinh.Text = "Ước tính tiền phòng: 0 đ";
            return;
        }

        bool theoGio = _cboHinhThuc.SelectedItem?.ToString() == AppConstants.HinhThucThue.TheoGio;
        var span = _dtpTra.Value - _dtpNhan.Value;
        decimal units = theoGio
            ? Math.Max(1m, (decimal)Math.Ceiling(span.TotalMinutes / 60.0))
            : Math.Max(1m, (decimal)Math.Ceiling(span.TotalHours / 24.0));

        decimal total = 0;
        foreach (int idx in _clbPhong.CheckedIndices)
        {
            var r = _availableRooms[idx];
            total += units * (theoGio ? r.GiaTheoGio : r.GiaPhong);
        }
        _lblTamTinh.Text = $"Ước tính ({units:N0} {(theoGio ? "giờ" : "ngày")}): {UiTheme.FormatVnd(total)}";
    }

    private void SaveBooking()
    {
        UiTheme.RunSafe(() =>
        {
            bool theoGio = _cboHinhThuc.SelectedItem?.ToString() == AppConstants.HinhThucThue.TheoGio;
            var chiTiets = new List<ChiTietDatPhongDto>();
            foreach (int idx in _clbPhong.CheckedIndices)
            {
                var r = _availableRooms[idx];
                chiTiets.Add(new ChiTietDatPhongDto
                {
                    MaPhong = r.MaPhong,
                    SoPhong = r.SoPhong,
                    DonGiaApDung = theoGio ? r.GiaTheoGio : r.GiaPhong
                });
            }

            var dto = new DatPhongDto
            {
                MaKH = _cboKhachHang.SelectedValue is int id ? id : 0,
                NgayNhanDuKien = _dtpNhan.Value,
                NgayTraDuKien = _dtpTra.Value,
                HinhThucThue = _cboHinhThuc.SelectedItem?.ToString() ?? AppConstants.HinhThucThue.TheoNgay,
                SoKhach = (int)_numSoKhach.Value,
                TienCoc = _numTienCoc.Value,
                GhiChu = _txtGhiChu.Text,
                ChiTietPhongs = chiTiets
            };

            _datPhongBll.CreateBooking(dto, _chkNhanNgay.Checked);
            UiTheme.ShowSuccess(_chkNhanNgay.Checked
                ? "Tạo phiếu và nhận phòng thành công!"
                : "Tạo phiếu đặt phòng thành công!");
            DialogResult = DialogResult.OK;
            Close();
        });
    }
}
