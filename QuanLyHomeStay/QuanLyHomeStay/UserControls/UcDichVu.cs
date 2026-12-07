using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Forms;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.UserControls;

public class UcDichVu : UserControl
{
    private readonly DichVuBLL _bll = new();

    private readonly TextBox _txtSearchCatalog = new() { PlaceholderText = "Tìm tên dịch vụ..." };
    private readonly ComboBox _cboLoaiDV = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DataGridView _dgvCatalog = new();
    private List<DichVuDto> _catalog = [];

    private readonly TextBox _txtSearchUsage = new() { PlaceholderText = "Tìm mã phiếu, phòng, tên dịch vụ..." };
    private readonly DataGridView _dgvUsage = new();
    private List<SuDungDichVuDto> _usages = [];

    public UcDichVu()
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
        var tabCatalog = new TabPage("📋 Danh mục dịch vụ") { BackColor = UiTheme.PageBg, Padding = new Padding(12) };
        var tabUsage = new TabPage("🛎 Ghi nhận dịch vụ khách dùng") { BackColor = UiTheme.PageBg, Padding = new Padding(12) };

        // Tab 1: Catalog
        var catLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        catLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        catLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var catToolbar = UiTheme.CreateCard(new Padding(10));
        catToolbar.Dock = DockStyle.Fill;
        var catLeft = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        _txtSearchCatalog.Width = 220;
        _cboLoaiDV.Width = 150;
        _cboLoaiDV.Items.AddRange(["-- Tất cả loại --", "Đồ uống", "Đồ ăn", "Giặt ủi", "Thuê xe", "Khác"]);
        _cboLoaiDV.SelectedIndex = 0;
        _cboLoaiDV.SelectedIndexChanged += (_, _) => LoadCatalog();
        var btnSearchCat = UiTheme.CreateButton("🔍 Tìm", ButtonKind.Secondary, 85, 32);
        btnSearchCat.Click += (_, _) => LoadCatalog();
        _txtSearchCatalog.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) LoadCatalog(); };
        catLeft.Controls.AddRange([_txtSearchCatalog, _cboLoaiDV, btnSearchCat]);

        var catRight = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        var btnAdd = UiTheme.CreateButton("+ Thêm dịch vụ", ButtonKind.Primary, 135, 32);
        var btnEdit = UiTheme.CreateButton("✏ Sửa", ButtonKind.Warning, 85, 32);
        var btnDel = UiTheme.CreateButton("🗑 Xóa", ButtonKind.Danger, 85, 32);
        btnAdd.Click += (_, _) =>
        {
            using var frm = new FrmDichVuEdit();
            if (frm.ShowDialog(FindForm()) == DialogResult.OK) LoadCatalog();
        };
        btnEdit.Click += (_, _) => EditCatalog();
        btnDel.Click += (_, _) => DeleteCatalog();
        catRight.Controls.AddRange([btnAdd, btnEdit, btnDel]);
        catToolbar.Controls.AddRange([catLeft, catRight]);

        var catGridCard = UiTheme.CreateCard(new Padding(10));
        catGridCard.Dock = DockStyle.Fill;
        catGridCard.Margin = new Padding(0);
        _dgvCatalog.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgvCatalog);
        _dgvCatalog.CellDoubleClick += (_, _) => EditCatalog();
        catGridCard.Controls.Add(_dgvCatalog);
        catLayout.Controls.Add(catToolbar, 0, 0);
        catLayout.Controls.Add(catGridCard, 0, 1);
        tabCatalog.Controls.Add(catLayout);

        // Tab 2: Usage
        var useLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        useLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        useLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var useToolbar = UiTheme.CreateCard(new Padding(10));
        useToolbar.Dock = DockStyle.Fill;
        var useLeft = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        _txtSearchUsage.Width = 260;
        var btnSearchUse = UiTheme.CreateButton("🔍 Tìm", ButtonKind.Secondary, 85, 32);
        btnSearchUse.Click += (_, _) => LoadUsages();
        _txtSearchUsage.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) LoadUsages(); };
        useLeft.Controls.AddRange([_txtSearchUsage, btnSearchUse]);

        var useRight = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        var btnAddUse = UiTheme.CreateButton("+ Ghi nhận dịch vụ", ButtonKind.Primary, 160, 32);
        var btnDelUse = UiTheme.CreateButton("🗑 Xóa dòng", ButtonKind.Danger, 105, 32);
        btnAddUse.Click += (_, _) =>
        {
            using var frm = new FrmGhiNhanDichVu();
            if (frm.ShowDialog(FindForm()) == DialogResult.OK) LoadUsages();
        };
        btnDelUse.Click += (_, _) => DeleteUsage();
        useRight.Controls.AddRange([btnAddUse, btnDelUse]);
        useToolbar.Controls.AddRange([useLeft, useRight]);

        var useGridCard = UiTheme.CreateCard(new Padding(10));
        useGridCard.Dock = DockStyle.Fill;
        useGridCard.Margin = new Padding(0);
        _dgvUsage.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgvUsage);
        useGridCard.Controls.Add(_dgvUsage);
        useLayout.Controls.Add(useToolbar, 0, 0);
        useLayout.Controls.Add(useGridCard, 0, 1);
        tabUsage.Controls.Add(useLayout);

        tabs.TabPages.AddRange([tabCatalog, tabUsage]);
        Controls.Add(tabs);
    }

    public void RefreshData()
    {
        LoadCatalog();
        LoadUsages();
    }

    private void LoadCatalog()
    {
        UiTheme.RunSafe(() =>
        {
            string? loai = _cboLoaiDV.SelectedIndex > 0 ? _cboLoaiDV.SelectedItem?.ToString() : null;
            _catalog = _bll.GetAll(_txtSearchCatalog.Text, loai);
            _dgvCatalog.DataSource = _catalog.Select(x => new
            {
                x.MaDV,
                x.TenDV,
                x.LoaiDV,
                x.DonViTinh,
                DonGia = UiTheme.FormatVnd(x.DonGia),
                TrangThai = x.TrangThai ? "Đang kinh doanh" : "Ngừng bán",
                x.MoTa
            }).ToList();

            UiTheme.SetGridHeaders(_dgvCatalog,
                ("MaDV", "Mã", false),
                ("TenDV", "Tên dịch vụ", true),
                ("LoaiDV", "Loại", true),
                ("DonViTinh", "Đơn vị", true),
                ("DonGia", "Đơn giá", true),
                ("TrangThai", "Trạng thái", true),
                ("MoTa", "Mô tả", true));
        });
    }

    private void LoadUsages()
    {
        UiTheme.RunSafe(() =>
        {
            _usages = _bll.GetAllSuDung(_txtSearchUsage.Text);
            _dgvUsage.DataSource = _usages.Select(x => new
            {
                x.MaSDDV,
                x.MaPhieu,
                x.SoPhong,
                x.TenDV,
                x.SoLuong,
                x.DonViTinh,
                DonGia = UiTheme.FormatVnd(x.DonGia),
                ThanhTien = UiTheme.FormatVnd(x.ThanhTien),
                ThoiGian = x.ThoiGianSuDung.ToString("dd/MM/yyyy HH:mm"),
                x.TenNhanVien,
                x.GhiChu
            }).ToList();

            UiTheme.SetGridHeaders(_dgvUsage,
                ("MaSDDV", "Mã", false),
                ("MaPhieu", "Mã phiếu", true),
                ("SoPhong", "Phòng", true),
                ("TenDV", "Dịch vụ", true),
                ("SoLuong", "SL", true),
                ("DonViTinh", "ĐVT", true),
                ("DonGia", "Đơn giá", true),
                ("ThanhTien", "Thành tiền", true),
                ("ThoiGian", "Thời gian", true),
                ("TenNhanVien", "Nhân viên", true),
                ("GhiChu", "Ghi chú", true));
        });
    }

    private void EditCatalog()
    {
        if (_dgvCatalog.CurrentRow is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn dịch vụ cần sửa.");
            return;
        }
        int id = Convert.ToInt32(_dgvCatalog.CurrentRow.Cells["MaDV"].Value);
        var item = _catalog.FirstOrDefault(x => x.MaDV == id);
        if (item is null) return;

        using var frm = new FrmDichVuEdit(item);
        if (frm.ShowDialog(FindForm()) == DialogResult.OK)
            LoadCatalog();
    }

    private void DeleteCatalog()
    {
        if (_dgvCatalog.CurrentRow is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn dịch vụ cần xóa.");
            return;
        }
        int id = Convert.ToInt32(_dgvCatalog.CurrentRow.Cells["MaDV"].Value);
        var item = _catalog.FirstOrDefault(x => x.MaDV == id);
        if (item is null) return;

        if (!UiTheme.Confirm($"Bạn có chắc muốn xóa dịch vụ '{item.TenDV}'?"))
            return;

        if (UiTheme.RunSafe(() => _bll.Delete(id)))
        {
            UiTheme.ShowSuccess("Đã xóa dịch vụ.");
            LoadCatalog();
        }
    }

    private void DeleteUsage()
    {
        if (_dgvUsage.CurrentRow is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn dòng dịch vụ đã dùng cần xóa.");
            return;
        }
        int id = Convert.ToInt32(_dgvUsage.CurrentRow.Cells["MaSDDV"].Value);
        if (!UiTheme.Confirm("Bạn có chắc muốn xóa bản ghi sử dụng dịch vụ này?"))
            return;

        if (UiTheme.RunSafe(() => _bll.DeleteSuDungDichVu(id)))
        {
            UiTheme.ShowSuccess("Đã xóa bản ghi dịch vụ.");
            LoadUsages();
        }
    }
}
