using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Forms;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.UserControls;

public class UcPhong : UserControl
{
    private readonly PhongBLL _bll = new();
    private readonly LoaiPhongBLL _loaiPhongBll = new();

    private readonly TextBox _txtSearch = new() { PlaceholderText = "Tìm mã phòng hoặc tên phòng..." };
    private readonly ComboBox _cboTrangThai = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboLoaiPhong = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DataGridView _dgv = new();
    private List<PhongDto> _items = [];

    public UcPhong()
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
        _txtSearch.Width = 200;
        _cboTrangThai.Width = 150;
        _cboLoaiPhong.Width = 170;
        var btnFilter = UiTheme.CreateButton("🔍 Lọc", ButtonKind.Secondary, 85, 32);
        btnFilter.Click += (_, _) => RefreshData();
        _txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) RefreshData(); };
        _cboTrangThai.SelectedIndexChanged += (_, _) => RefreshData();
        _cboLoaiPhong.SelectedIndexChanged += (_, _) => RefreshData();
        flowLeft.Controls.AddRange([_txtSearch, _cboTrangThai, _cboLoaiPhong, btnFilter]);

        var flowRight = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        var btnAdd = UiTheme.CreateButton("+ Thêm phòng", ButtonKind.Primary, 130, 32);
        var btnEdit = UiTheme.CreateButton("✏ Sửa", ButtonKind.Warning, 85, 32);
        var btnStatus = UiTheme.CreateButton("🔄 Đổi trạng thái", ButtonKind.Outline, 140, 32);
        var btnDelete = UiTheme.CreateButton("🗑 Xóa", ButtonKind.Danger, 85, 32);

        btnAdd.Click += (_, _) => AddItem();
        btnEdit.Click += (_, _) => EditSelected();
        btnDelete.Click += (_, _) => DeleteSelected();
        btnStatus.Click += (_, _) => ShowQuickStatusMenu(btnStatus);

        flowRight.Controls.AddRange([btnAdd, btnEdit, btnStatus, btnDelete]);
        toolbar.Controls.AddRange([flowLeft, flowRight]);

        var gridCard = UiTheme.CreateCard(new Padding(12));
        gridCard.Dock = DockStyle.Fill;
        gridCard.Margin = new Padding(0);
        _dgv.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgv);
        _dgv.CellDoubleClick += (_, _) => EditSelected();
        _dgv.CellFormatting += Dgv_CellFormatting;
        gridCard.Controls.Add(_dgv);

        root.Controls.Add(toolbar, 0, 0);
        root.Controls.Add(gridCard, 0, 1);
        Controls.Add(root);
    }

    private void LoadFilters()
    {
        _cboTrangThai.Items.Clear();
        _cboTrangThai.Items.Add("-- Tất cả trạng thái --");
        _cboTrangThai.Items.AddRange(AppConstants.TrangThaiPhong.TatCa);
        _cboTrangThai.SelectedIndex = 0;

        var loaiList = new List<LoaiPhongDto> { new() { MaLoai = 0, TenLoai = "-- Tất cả loại phòng --" } };
        loaiList.AddRange(_loaiPhongBll.GetAll());
        _cboLoaiPhong.DataSource = loaiList;
        _cboLoaiPhong.DisplayMember = "TenLoai";
        _cboLoaiPhong.ValueMember = "MaLoai";
    }

    public void RefreshData()
    {
        UiTheme.RunSafe(() =>
        {
            string? trangThai = _cboTrangThai.SelectedIndex > 0 ? _cboTrangThai.SelectedItem?.ToString() : null;
            int? maLoai = _cboLoaiPhong.SelectedValue is int id && id > 0 ? id : null;
            _items = _bll.GetAll(_txtSearch.Text, trangThai, maLoai);

            _dgv.DataSource = _items.Select(x => new
            {
                x.MaPhong,
                x.SoPhong,
                x.TenPhong,
                x.TenLoai,
                x.Tang,
                GiaPhong = UiTheme.FormatVnd(x.GiaPhong),
                x.SoKhachToiDa,
                x.TrangThai,
                x.GhiChu
            }).ToList();

            UiTheme.SetGridHeaders(_dgv,
                ("MaPhong", "Mã", false),
                ("SoPhong", "Mã phòng", true),
                ("TenPhong", "Tên phòng", true),
                ("TenLoai", "Loại phòng", true),
                ("Tang", "Tầng", true),
                ("GiaPhong", "Giá ngày", true),
                ("SoKhachToiDa", "Khách tối đa", true),
                ("TrangThai", "Trạng thái", true),
                ("GhiChu", "Ghi chú", true));
        });
    }

    private void Dgv_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (_dgv.Columns[e.ColumnIndex].Name == "TrangThai" && e.Value is string status)
        {
            var (back, fore, _) = UiTheme.GetRoomStatusColors(status);
            e.CellStyle!.BackColor = back;
            e.CellStyle.ForeColor = fore;
            e.CellStyle.Font = UiTheme.FontBodyBold;
        }
    }

    private PhongDto? GetSelected()
    {
        if (_dgv.CurrentRow is null)
            return null;
        var id = Convert.ToInt32(_dgv.CurrentRow.Cells["MaPhong"].Value);
        return _items.FirstOrDefault(x => x.MaPhong == id);
    }

    private void AddItem()
    {
        using var frm = new FrmPhongEdit();
        if (frm.ShowDialog(FindForm()) == DialogResult.OK)
            RefreshData();
    }

    private void EditSelected()
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn phòng cần sửa.");
            return;
        }
        using var frm = new FrmPhongEdit(item);
        if (frm.ShowDialog(FindForm()) == DialogResult.OK)
            RefreshData();
    }

    private void ShowQuickStatusMenu(Control anchor)
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn phòng cần đổi trạng thái.");
            return;
        }

        var menu = new ContextMenuStrip();
        foreach (var status in AppConstants.TrangThaiPhong.TatCa)
        {
            var target = status;
            menu.Items.Add(target, null, (_, _) =>
            {
                if (UiTheme.RunSafe(() => _bll.UpdateStatus(item.MaPhong, target)))
                    RefreshData();
            });
        }
        menu.Show(anchor, new Point(0, anchor.Height));
    }

    private void DeleteSelected()
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn phòng cần xóa.");
            return;
        }
        if (!UiTheme.Confirm($"Bạn có chắc muốn xóa phòng '{item.SoPhong} - {item.TenPhong}'?"))
            return;

        if (UiTheme.RunSafe(() => _bll.Delete(item.MaPhong)))
        {
            UiTheme.ShowSuccess("Đã xóa phòng.");
            RefreshData();
        }
    }
}
