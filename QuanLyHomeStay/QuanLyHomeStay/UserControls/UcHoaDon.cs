using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Forms;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.UserControls;

public class UcHoaDon : UserControl
{
    private readonly HoaDonBLL _bll = new();
    private readonly TextBox _txtSearch = new() { PlaceholderText = "Tìm số hóa đơn, mã phiếu, khách hàng..." };
    private readonly ComboBox _cboTrangThai = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DataGridView _dgvHoaDon = new();
    private readonly DataGridView _dgvThanhToan = new();
    private List<HoaDonDto> _invoices = [];

    public UcHoaDon()
    {
        BackColor = UiTheme.PageBg;
        Font = UiTheme.FontBody;
        Dock = DockStyle.Fill;
        BuildUi();
        RefreshData();
    }

    private void BuildUi()
    {
        var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(14, 6) };
        var tabInvoices = new TabPage("🧾 Danh sách hóa đơn") { BackColor = UiTheme.PageBg, Padding = new Padding(12) };
        var tabPayments = new TabPage("💳 Lịch sử thanh toán") { BackColor = UiTheme.PageBg, Padding = new Padding(12) };

        // Tab 1: Invoices
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var toolbar = UiTheme.CreateCard(new Padding(10));
        toolbar.Dock = DockStyle.Fill;
        var left = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        _txtSearch.Width = 240;
        _cboTrangThai.Width = 175;
        _cboTrangThai.Items.AddRange([
            "-- Tất cả trạng thái --",
            AppConstants.TrangThaiHoaDon.ChuaThanhToan,
            AppConstants.TrangThaiHoaDon.ThanhToanMotPhan,
            AppConstants.TrangThaiHoaDon.DaThanhToan
        ]);
        _cboTrangThai.SelectedIndex = 0;
        _cboTrangThai.SelectedIndexChanged += (_, _) => LoadInvoices();
        var btnSearch = UiTheme.CreateButton("🔍 Lọc", ButtonKind.Secondary, 85, 32);
        btnSearch.Click += (_, _) => LoadInvoices();
        _txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) LoadInvoices(); };
        left.Controls.AddRange([_txtSearch, _cboTrangThai, btnSearch]);

        var right = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        var btnPay = UiTheme.CreateButton("💳 Thanh toán", ButtonKind.Success, 130, 32);
        var btnPrint = UiTheme.CreateButton("🖨 Xem / In hóa đơn", ButtonKind.Primary, 160, 32);
        btnPay.Click += (_, _) => PaySelected();
        btnPrint.Click += (_, _) => PrintSelected();
        right.Controls.AddRange([btnPay, btnPrint]);
        toolbar.Controls.AddRange([left, right]);

        var gridCard = UiTheme.CreateCard(new Padding(10));
        gridCard.Dock = DockStyle.Fill;
        gridCard.Margin = new Padding(0);
        _dgvHoaDon.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgvHoaDon);
        _dgvHoaDon.CellDoubleClick += (_, _) => PrintSelected();
        gridCard.Controls.Add(_dgvHoaDon);

        layout.Controls.Add(toolbar, 0, 0);
        layout.Controls.Add(gridCard, 0, 1);
        tabInvoices.Controls.Add(layout);

        // Tab 2: Payment history
        var payCard = UiTheme.CreateCard(new Padding(12));
        payCard.Dock = DockStyle.Fill;
        _dgvThanhToan.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgvThanhToan);
        payCard.Controls.Add(_dgvThanhToan);
        tabPayments.Controls.Add(payCard);

        tabs.TabPages.AddRange([tabInvoices, tabPayments]);
        Controls.Add(tabs);
    }

    public void RefreshData()
    {
        LoadInvoices();
        LoadPayments();
    }

    private void LoadInvoices()
    {
        UiTheme.RunSafe(() =>
        {
            string? status = _cboTrangThai.SelectedIndex > 0 ? _cboTrangThai.SelectedItem?.ToString() : null;
            _invoices = _bll.GetAll(_txtSearch.Text, status);

            _dgvHoaDon.DataSource = _invoices.Select(x => new
            {
                x.MaHD,
                x.SoHoaDon,
                x.MaPhieuDat,
                x.TenKhachHang,
                NgayLap = x.NgayLap.ToString("dd/MM/yyyy HH:mm"),
                TienPhong = UiTheme.FormatVnd(x.TongTienPhong),
                TienDichVu = UiTheme.FormatVnd(x.TongTienDichVu),
                TongTT = UiTheme.FormatVnd(x.TongThanhToan),
                DaTra = UiTheme.FormatVnd(x.DaThanhToan),
                ConLai = UiTheme.FormatVnd(x.ConLai),
                x.TrangThai
            }).ToList();

            UiTheme.SetGridHeaders(_dgvHoaDon,
                ("MaHD", "Mã", false),
                ("SoHoaDon", "Số hóa đơn", true),
                ("MaPhieuDat", "Mã phiếu", true),
                ("TenKhachHang", "Khách hàng", true),
                ("NgayLap", "Ngày lập", true),
                ("TienPhong", "Tiền phòng", true),
                ("TienDichVu", "Tiền dịch vụ", true),
                ("TongTT", "Tổng thanh toán", true),
                ("DaTra", "Đã trả", true),
                ("ConLai", "Còn lại", true),
                ("TrangThai", "Trạng thái", true));
        });
    }

    private void LoadPayments()
    {
        UiTheme.RunSafe(() =>
        {
            var payments = _bll.GetAllThanhToan();
            _dgvThanhToan.DataSource = payments.Select(x => new
            {
                x.MaTT,
                x.SoHoaDon,
                NgayThanhToan = x.NgayThanhToan.ToString("dd/MM/yyyy HH:mm"),
                SoTien = UiTheme.FormatVnd(x.SoTien),
                x.PhuongThuc,
                x.MaGiaoDich,
                x.TenNhanVien,
                x.GhiChu
            }).ToList();

            UiTheme.SetGridHeaders(_dgvThanhToan,
                ("MaTT", "Mã", false),
                ("SoHoaDon", "Số hóa đơn", true),
                ("NgayThanhToan", "Thời gian", true),
                ("SoTien", "Số tiền", true),
                ("PhuongThuc", "Phương thức", true),
                ("MaGiaoDich", "Mã giao dịch", true),
                ("TenNhanVien", "Nhân viên thu", true),
                ("GhiChu", "Ghi chú", true));
        });
    }

    private HoaDonDto? GetSelected()
    {
        if (_dgvHoaDon.CurrentRow is null)
            return null;
        int id = Convert.ToInt32(_dgvHoaDon.CurrentRow.Cells["MaHD"].Value);
        return _invoices.FirstOrDefault(x => x.MaHD == id);
    }

    private void PaySelected()
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn hóa đơn cần thanh toán.");
            return;
        }
        if (item.ConLai <= 0)
        {
            UiTheme.ShowWarning("Hóa đơn này đã thanh toán đủ.");
            return;
        }

        using var frm = new FrmThanhToan(item);
        if (frm.ShowDialog(FindForm()) == DialogResult.OK)
            RefreshData();
    }

    private void PrintSelected()
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn hóa đơn để xem / in.");
            return;
        }
        using var frm = new FrmInHoaDon(item.MaHD);
        frm.ShowDialog(FindForm());
    }
}
