using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Forms;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.UserControls;

public class UcKhachHang : UserControl
{
    private readonly KhachHangBLL _bll = new();
    private readonly TextBox _txtSearch = new() { PlaceholderText = "Tìm tên, SĐT, CCCD, email..." };
    private readonly DataGridView _dgv = new();
    private List<KhachHangDto> _items = [];

    public UcKhachHang()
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
        _txtSearch.Width = 270;
        var btnSearch = UiTheme.CreateButton("🔍 Tìm kiếm", ButtonKind.Secondary, 105, 32);
        btnSearch.Click += (_, _) => RefreshData();
        _txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) RefreshData(); };
        flowLeft.Controls.AddRange([_txtSearch, btnSearch]);

        var flowRight = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        var btnAdd = UiTheme.CreateButton("+ Thêm khách", ButtonKind.Primary, 125, 32);
        var btnEdit = UiTheme.CreateButton("✏ Sửa", ButtonKind.Warning, 85, 32);
        var btnHistory = UiTheme.CreateButton("📜 Lịch sử đặt", ButtonKind.Outline, 130, 32);
        var btnDelete = UiTheme.CreateButton("🗑 Xóa", ButtonKind.Danger, 85, 32);

        btnAdd.Click += (_, _) => AddItem();
        btnEdit.Click += (_, _) => EditSelected();
        btnHistory.Click += (_, _) => ViewHistory();
        btnDelete.Click += (_, _) => DeleteSelected();

        flowRight.Controls.AddRange([btnAdd, btnEdit, btnHistory, btnDelete]);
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
                x.MaKH,
                x.HoTen,
                x.SoDienThoai,
                x.CCCD,
                x.Email,
                x.DiaChi,
                x.SoLanDat,
                x.GhiChu
            }).ToList();

            UiTheme.SetGridHeaders(_dgv,
                ("MaKH", "Mã", false),
                ("HoTen", "Họ tên", true),
                ("SoDienThoai", "Số điện thoại", true),
                ("CCCD", "CCCD / CMND", true),
                ("Email", "Email", true),
                ("DiaChi", "Địa chỉ", true),
                ("SoLanDat", "Số lượt đặt", true),
                ("GhiChu", "Ghi chú", true));
        });
    }

    private KhachHangDto? GetSelected()
    {
        if (_dgv.CurrentRow is null)
            return null;
        var id = Convert.ToInt32(_dgv.CurrentRow.Cells["MaKH"].Value);
        return _items.FirstOrDefault(x => x.MaKH == id);
    }

    private void AddItem()
    {
        using var frm = new FrmKhachHangEdit();
        if (frm.ShowDialog(FindForm()) == DialogResult.OK)
            RefreshData();
    }

    private void EditSelected()
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn khách hàng cần sửa.");
            return;
        }
        using var frm = new FrmKhachHangEdit(item);
        if (frm.ShowDialog(FindForm()) == DialogResult.OK)
            RefreshData();
    }

    private void ViewHistory()
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn khách hàng để xem lịch sử.");
            return;
        }
        using var frm = new FrmLichSuKhachHang(item);
        frm.ShowDialog(FindForm());
    }

    private void DeleteSelected()
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn khách hàng cần xóa.");
            return;
        }
        if (!UiTheme.Confirm($"Bạn có chắc muốn xóa khách hàng '{item.HoTen}'?"))
            return;

        if (UiTheme.RunSafe(() => _bll.Delete(item.MaKH)))
        {
            UiTheme.ShowSuccess("Đã xóa khách hàng.");
            RefreshData();
        }
    }
}
