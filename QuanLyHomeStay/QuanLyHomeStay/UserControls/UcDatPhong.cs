using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Forms;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.UserControls;

public class UcDatPhong : UserControl
{
    private readonly DatPhongBLL _bll = new();
    private readonly TextBox _txtSearch = new() { PlaceholderText = "Tìm mã phiếu, khách hàng, SĐT, phòng..." };
    private readonly ComboBox _cboTrangThai = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DataGridView _dgv = new();
    private List<DatPhongDto> _items = [];

    public UcDatPhong()
    {
        BackColor = UiTheme.PageBg;
        Font = UiTheme.FontBody;
        Dock = DockStyle.Fill;
        BuildUi();
        LoadFilters();
        RefreshData();
    }

    private void BuildUi()
    {
        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 1,
            RowCount = 2
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 66));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var toolbar = UiTheme.CreateCard(new Padding(12));
        toolbar.Dock = DockStyle.Fill;

        var flowLeft = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        _txtSearch.Width = 240;
        _cboTrangThai.Width = 160;
        var btnSearch = UiTheme.CreateButton("🔍 Lọc", ButtonKind.Secondary, 85, 32);
        btnSearch.Click += (_, _) => RefreshData();
        _txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) RefreshData(); };
        _cboTrangThai.SelectedIndexChanged += (_, _) => RefreshData();
        flowLeft.Controls.AddRange([_txtSearch, _cboTrangThai, btnSearch]);

        var flowRight = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        var btnCreate = UiTheme.CreateButton("+ Tạo đặt phòng", ButtonKind.Primary, 145, 32);
        var btnCheckIn = UiTheme.CreateButton("🔑 Nhận phòng", ButtonKind.Success, 130, 32);
        var btnCancel = UiTheme.CreateButton("✖ Hủy đặt", ButtonKind.Danger, 105, 32);

        btnCreate.Click += (_, _) => CreateBooking();
        btnCheckIn.Click += (_, _) => CheckInSelected();
        btnCancel.Click += (_, _) => CancelSelected();

        flowRight.Controls.AddRange([btnCreate, btnCheckIn, btnCancel]);
        toolbar.Controls.AddRange([flowLeft, flowRight]);

        var gridCard = UiTheme.CreateCard(new Padding(12));
        gridCard.Dock = DockStyle.Fill;
        gridCard.Margin = new Padding(0);
        _dgv.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgv);
        gridCard.Controls.Add(_dgv);

        root.Controls.Add(toolbar, 0, 0);
        root.Controls.Add(gridCard, 0, 1);
        Controls.Add(root);
    }

    private void LoadFilters()
    {
        _cboTrangThai.Items.Clear();
        _cboTrangThai.Items.Add("-- Tất cả trạng thái --");
        _cboTrangThai.Items.AddRange(AppConstants.TrangThaiDatPhong.TatCa);
        _cboTrangThai.SelectedIndex = 0;
    }

    public void RefreshData()
    {
        UiTheme.RunSafe(() =>
        {
            string? status = _cboTrangThai.SelectedIndex > 0 ? _cboTrangThai.SelectedItem?.ToString() : null;
            _items = _bll.GetAll(_txtSearch.Text, status);

            _dgv.DataSource = _items.Select(x => new
            {
                x.MaDatPhong,
                x.MaPhieu,
                x.TenKhachHang,
                x.SoDienThoaiKhach,
                x.DanhSachPhong,
                NhanDuKien = x.NgayNhanDuKien.ToString("dd/MM/yyyy HH:mm"),
                TraDuKien = x.NgayTraDuKien.ToString("dd/MM/yyyy HH:mm"),
                x.HinhThucThue,
                TienCoc = UiTheme.FormatVnd(x.TienCoc),
                x.TrangThai,
                x.GhiChu
            }).ToList();

            UiTheme.SetGridHeaders(_dgv,
                ("MaDatPhong", "Mã", false),
                ("MaPhieu", "Mã phiếu", true),
                ("TenKhachHang", "Khách hàng", true),
                ("SoDienThoaiKhach", "Số ĐT", true),
                ("DanhSachPhong", "Phòng", true),
                ("NhanDuKien", "Nhận dự kiến", true),
                ("TraDuKien", "Trả dự kiến", true),
                ("HinhThucThue", "Hình thức", true),
                ("TienCoc", "Tiền cọc", true),
                ("TrangThai", "Trạng thái", true),
                ("GhiChu", "Ghi chú", true));
        });
    }

    private DatPhongDto? GetSelected()
    {
        if (_dgv.CurrentRow is null)
            return null;
        int id = Convert.ToInt32(_dgv.CurrentRow.Cells["MaDatPhong"].Value);
        return _items.FirstOrDefault(x => x.MaDatPhong == id);
    }

    private void CreateBooking()
    {
        using var frm = new FrmDatPhongCreate();
        if (frm.ShowDialog(FindForm()) == DialogResult.OK)
            RefreshData();
    }

    private void CheckInSelected()
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn phiếu đặt phòng cần nhận phòng.");
            return;
        }
        if (!UiTheme.Confirm($"Xác nhận khách '{item.TenKhachHang}' nhận phòng ({item.DanhSachPhong}) ngay bây giờ?"))
            return;

        if (UiTheme.RunSafe(() => _bll.CheckIn(item.MaDatPhong)))
        {
            UiTheme.ShowSuccess("Nhận phòng thành công!");
            RefreshData();
        }
    }

    private void CancelSelected()
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn phiếu đặt phòng cần hủy.");
            return;
        }
        if (!UiTheme.Confirm($"Bạn có chắc muốn hủy phiếu '{item.MaPhieu}' của khách '{item.TenKhachHang}'?"))
            return;

        if (UiTheme.RunSafe(() => _bll.CancelBooking(item.MaDatPhong, "Khách yêu cầu hủy")))
        {
            UiTheme.ShowSuccess("Đã hủy phiếu đặt phòng.");
            RefreshData();
        }
    }
}
