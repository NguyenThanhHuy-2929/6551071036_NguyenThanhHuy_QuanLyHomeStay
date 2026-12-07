using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Forms;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.UserControls;

public class UcTaiKhoan : UserControl
{
    private readonly TaiKhoanBLL _bll = new();
    private readonly TextBox _txtSearch = new() { PlaceholderText = "Tìm tên đăng nhập, họ tên, SĐT..." };
    private readonly DataGridView _dgv = new();
    private List<TaiKhoanDto> _items = [];

    public UcTaiKhoan()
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

        var left = new FlowLayoutPanel { Dock = DockStyle.Left, AutoSize = true, WrapContents = false };
        _txtSearch.Width = 240;
        var btnSearch = UiTheme.CreateButton("🔍 Tìm", ButtonKind.Secondary, 85, 32);
        btnSearch.Click += (_, _) => RefreshData();
        _txtSearch.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) RefreshData(); };
        left.Controls.AddRange([_txtSearch, btnSearch]);

        var right = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        var btnAdd = UiTheme.CreateButton("+ Thêm nhân viên", ButtonKind.Primary, 145, 32);
        var btnEdit = UiTheme.CreateButton("✏ Sửa", ButtonKind.Warning, 85, 32);
        var btnReset = UiTheme.CreateButton("🔑 Đặt lại MK", ButtonKind.Outline, 125, 32);
        var btnToggle = UiTheme.CreateButton("🔒 Khóa/Mở", ButtonKind.Danger, 115, 32);

        btnAdd.Click += (_, _) =>
        {
            using var frm = new FrmTaiKhoanEdit();
            if (frm.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
        };
        btnEdit.Click += (_, _) => EditSelected();
        btnReset.Click += (_, _) => ResetPasswordSelected();
        btnToggle.Click += (_, _) => ToggleStatusSelected();

        right.Controls.AddRange([btnAdd, btnEdit, btnReset, btnToggle]);
        toolbar.Controls.AddRange([left, right]);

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
            _items = _bll.GetAllAccounts(_txtSearch.Text);
            _dgv.DataSource = _items.Select(x => new
            {
                x.MaTK,
                x.TenDangNhap,
                x.HoTenNhanVien,
                x.ChucVu,
                x.SoDienThoai,
                x.VaiTro,
                TrangThai = x.TrangThai ? "Hoạt động" : "Đang khóa",
                LanDangNhapCuoi = x.LanDangNhapCuoi?.ToString("dd/MM/yyyy HH:mm") ?? "Chưa đăng nhập"
            }).ToList();

            UiTheme.SetGridHeaders(_dgv,
                ("MaTK", "Mã", false),
                ("TenDangNhap", "Tên đăng nhập", true),
                ("HoTenNhanVien", "Họ tên nhân viên", true),
                ("ChucVu", "Chức vụ", true),
                ("SoDienThoai", "Số điện thoại", true),
                ("VaiTro", "Phân quyền", true),
                ("TrangThai", "Trạng thái TK", true),
                ("LanDangNhapCuoi", "Đăng nhập cuối", true));
        });
    }

    private TaiKhoanDto? GetSelected()
    {
        if (_dgv.CurrentRow is null)
            return null;
        int id = Convert.ToInt32(_dgv.CurrentRow.Cells["MaTK"].Value);
        return _items.FirstOrDefault(x => x.MaTK == id);
    }

    private void EditSelected()
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn tài khoản cần sửa.");
            return;
        }
        using var frm = new FrmTaiKhoanEdit(item);
        if (frm.ShowDialog(FindForm()) == DialogResult.OK)
            RefreshData();
    }

    private void ResetPasswordSelected()
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn tài khoản cần đặt lại mật khẩu.");
            return;
        }
        using var frm = new FrmDatLaiMatKhau(item);
        frm.ShowDialog(FindForm());
    }

    private void ToggleStatusSelected()
    {
        var item = GetSelected();
        if (item is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn tài khoản.");
            return;
        }
        bool nextStatus = !item.TrangThai;
        string actionText = nextStatus ? "mở khóa" : "khóa";
        if (!UiTheme.Confirm($"Bạn có chắc muốn {actionText} tài khoản '{item.TenDangNhap}'?"))
            return;

        if (UiTheme.RunSafe(() => _bll.ToggleAccountStatus(item.MaTK, nextStatus)))
        {
            UiTheme.ShowSuccess($"Đã {actionText} tài khoản thành công.");
            RefreshData();
        }
    }
}
