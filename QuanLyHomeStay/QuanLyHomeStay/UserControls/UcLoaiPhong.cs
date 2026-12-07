using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Forms;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.UserControls;

public class UcLoaiPhong : UserControl
{
    private readonly LoaiPhongBLL _bll = new();
    private readonly TextBox _txtSearch = new() { PlaceholderText = "Tìm theo tên loại phòng hoặc tiện nghi..." };
    private readonly DataGridView _dgv = new();
    private List<LoaiPhongDto> _items = [];

    public UcLoaiPhong()
    {
        BackColor = UiTheme.PageBg;
        Font = UiTheme.FontBody;
        Dock = DockStyle.Fill;
        BuildUi();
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
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        var toolbar = UiTheme.CreateCard(new Padding(12));
        toolbar.Dock = DockStyle.Fill;

        var flowLeft = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        _txtSearch.Width = 280;
        var btnSearch = UiTheme.CreateButton("🔍 Tìm", ButtonKind.Secondary, 90, 32);
        btnSearch.Click += (_, _) => RefreshData();
        _txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) RefreshData(); };
        flowLeft.Controls.AddRange([_txtSearch, btnSearch]);

        var flowRight = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        var btnAdd = UiTheme.CreateButton("+ Thêm loại phòng", ButtonKind.Primary, 150, 32);
        var btnEdit = UiTheme.CreateButton("✏ Sửa", ButtonKind.Warning, 90, 32);
        var btnDelete = UiTheme.CreateButton("🗑 Xóa", ButtonKind.Danger, 90, 32);

        btnAdd.Click += (_, _) => AddItem();
        btnEdit.Click += (_, _) => EditSelected();
        btnDelete.Click += (_, _) => DeleteSelected();

        flowRight.Controls.AddRange([btnAdd, btnEdit, btnDelete]);
        toolbar.Controls.AddRange([flowLeft, flowRight]);

        var gridCard = UiTheme.CreateCard(new Padding(12));
        gridCard.Dock = DockStyle.Fill;
        gridCard.Margin = new Padding(0);
        _dgv.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgv);
        _dgv.CellDoubleClick += (_, _) => EditSelected();
        gridCard.Controls.Add(_dgv);

        root.Controls.Add(toolbar, 0, 0);
        root.Controls.Add(gridCard, 0, 1);
        Controls.Add(root);
    }

    public void RefreshData()
    {
        UiTheme.RunSafe(() =>
        {
            _items = _bll.GetAll(_txtSearch.Text);
            _dgv.DataSource = _items.Select(x => new
            {
                x.MaLoai,
                x.TenLoai,
                GiaNgay = UiTheme.FormatVnd(x.GiaTheoNgay),
                GiaGio = UiTheme.FormatVnd(x.GiaTheoGio),
                x.SucChuaToiDa,
                x.SoPhongHienCo,
                x.TienNghi,
                x.MoTa
            }).ToList();

            UiTheme.SetGridHeaders(_dgv,
                ("MaLoai", "Mã", false),
                ("TenLoai", "Tên loại phòng", true),
                ("GiaNgay", "Giá theo ngày", true),
                ("GiaGio", "Giá theo giờ", true),
                ("SucChuaToiDa", "Sức chứa", true),
                ("SoPhongHienCo", "Số phòng", true),
                ("TienNghi", "Tiện nghi", true),
                ("MoTa", "Mô tả", true));
        });
    }

    private LoaiPhongDto? GetSelected()
    {
        if (_dgv.CurrentRow is null)
            return null;
        var id = Convert.ToInt32(_dgv.CurrentRow.Cells["MaLoai"].Value);
        return _items.FirstOrDefault(x => x.MaLoai == id);
    }

    private void AddItem()
    {
        using var frm = new FrmLoaiPhongEdit();
        if (frm.ShowDialog(FindForm()) == DialogResult.OK)
            RefreshData();
    }

    private void EditSelected()
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn loại phòng cần sửa.");
            return;
        }
        using var frm = new FrmLoaiPhongEdit(item);
        if (frm.ShowDialog(FindForm()) == DialogResult.OK)
            RefreshData();
    }

    private void DeleteSelected()
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn loại phòng cần xóa.");
            return;
        }
        if (!UiTheme.Confirm($"Bạn có chắc muốn xóa loại phòng '{item.TenLoai}'?"))
            return;

        if (UiTheme.RunSafe(() => _bll.Delete(item.MaLoai)))
        {
            UiTheme.ShowSuccess("Đã xóa loại phòng.");
            RefreshData();
        }
    }
}
