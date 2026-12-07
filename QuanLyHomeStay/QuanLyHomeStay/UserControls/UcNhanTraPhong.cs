using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Forms;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.UserControls;

public class UcNhanTraPhong : UserControl
{
    private readonly DatPhongBLL _bll = new();
    private readonly DataGridView _dgvCheckIn = new();
    private readonly DataGridView _dgvCheckOut = new();
    private List<DatPhongDto> _waitingList = [];
    private List<DatPhongDto> _stayingList = [];

    public UcNhanTraPhong()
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
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 48f));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 52f));

        // Top: Waiting for Check-in
        var checkInCard = UiTheme.CreateCard(new Padding(12));
        checkInCard.Dock = DockStyle.Fill;

        var topHeader = new Panel { Dock = DockStyle.Top, Height = 40 };
        var lblTop = new Label
        {
            Text = "📥 Phiếu đặt trước chờ nhận phòng (Check-in)",
            Font = UiTheme.FontSubtitle,
            ForeColor = UiTheme.Primary,
            Dock = DockStyle.Left,
            AutoSize = true
        };
        var topBtns = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        var btnNewWalkIn = UiTheme.CreateButton("+ Đặt & Nhận phòng", ButtonKind.Outline, 155, 32);
        var btnCheckIn = UiTheme.CreateButton("🔑 Xác nhận nhận phòng", ButtonKind.Success, 175, 32);
        btnNewWalkIn.Click += (_, _) =>
        {
            using var frm = new FrmDatPhongCreate();
            if (frm.ShowDialog(FindForm()) == DialogResult.OK) RefreshData();
        };
        btnCheckIn.Click += (_, _) => CheckInSelected();
        topBtns.Controls.AddRange([btnNewWalkIn, btnCheckIn]);
        topHeader.Controls.AddRange([lblTop, topBtns]);

        _dgvCheckIn.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgvCheckIn);
        checkInCard.Controls.Add(_dgvCheckIn);
        checkInCard.Controls.Add(topHeader);

        // Bottom: Staying (Check-out & Services)
        var checkOutCard = UiTheme.CreateCard(new Padding(12));
        checkOutCard.Dock = DockStyle.Fill;
        checkOutCard.Margin = new Padding(0);

        var botHeader = new Panel { Dock = DockStyle.Top, Height = 40 };
        var lblBot = new Label
        {
            Text = "🛎 Khách đang lưu trú — Ghi nhận dịch vụ & Trả phòng (Check-out)",
            Font = UiTheme.FontSubtitle,
            ForeColor = UiTheme.Danger,
            Dock = DockStyle.Left,
            AutoSize = true
        };
        var botBtns = new FlowLayoutPanel { Dock = DockStyle.Right, AutoSize = true, WrapContents = false };
        var btnAddService = UiTheme.CreateButton("🍽 Thêm dịch vụ", ButtonKind.Secondary, 135, 32);
        var btnCheckOut = UiTheme.CreateButton("🧾 Trả phòng & Lập hóa đơn", ButtonKind.Primary, 195, 32);
        btnAddService.Click += (_, _) => AddServiceForStaying();
        btnCheckOut.Click += (_, _) => CheckOutSelected();
        botBtns.Controls.AddRange([btnAddService, btnCheckOut]);
        botHeader.Controls.AddRange([lblBot, botBtns]);

        _dgvCheckOut.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgvCheckOut);
        checkOutCard.Controls.Add(_dgvCheckOut);
        checkOutCard.Controls.Add(botHeader);

        root.Controls.Add(checkInCard, 0, 0);
        root.Controls.Add(checkOutCard, 0, 1);
        Controls.Add(root);
    }

    public void RefreshData()
    {
        UiTheme.RunSafe(() =>
        {
            _waitingList = _bll.GetAll(null, AppConstants.TrangThaiDatPhong.DaDat);
            _dgvCheckIn.DataSource = _waitingList.Select(x => new
            {
                x.MaDatPhong,
                x.MaPhieu,
                x.TenKhachHang,
                x.SoDienThoaiKhach,
                x.DanhSachPhong,
                NhanDuKien = x.NgayNhanDuKien.ToString("dd/MM/yyyy HH:mm"),
                TraDuKien = x.NgayTraDuKien.ToString("dd/MM/yyyy HH:mm"),
                x.HinhThucThue,
                TienCoc = UiTheme.FormatVnd(x.TienCoc)
            }).ToList();

            UiTheme.SetGridHeaders(_dgvCheckIn,
                ("MaDatPhong", "Mã", false),
                ("MaPhieu", "Mã phiếu", true),
                ("TenKhachHang", "Khách hàng", true),
                ("SoDienThoaiKhach", "SĐT", true),
                ("DanhSachPhong", "Phòng", true),
                ("NhanDuKien", "Nhận dự kiến", true),
                ("TraDuKien", "Trả dự kiến", true),
                ("HinhThucThue", "Hình thức", true),
                ("TienCoc", "Tiền cọc", true));

            _stayingList = _bll.GetAll(null, AppConstants.TrangThaiDatPhong.DaNhanPhong);
            _dgvCheckOut.DataSource = _stayingList.Select(x => new
            {
                x.MaDatPhong,
                x.MaPhieu,
                x.TenKhachHang,
                x.SoDienThoaiKhach,
                x.DanhSachPhong,
                NhanThucTe = (x.NgayNhanThucTe ?? x.NgayNhanDuKien).ToString("dd/MM/yyyy HH:mm"),
                TraDuKien = x.NgayTraDuKien.ToString("dd/MM/yyyy HH:mm"),
                x.HinhThucThue,
                TienDichVu = UiTheme.FormatVnd(x.TongTienDichVu),
                TienCoc = UiTheme.FormatVnd(x.TienCoc)
            }).ToList();

            UiTheme.SetGridHeaders(_dgvCheckOut,
                ("MaDatPhong", "Mã", false),
                ("MaPhieu", "Mã phiếu", true),
                ("TenKhachHang", "Khách hàng", true),
                ("SoDienThoaiKhach", "SĐT", true),
                ("DanhSachPhong", "Phòng đang ở", true),
                ("NhanThucTe", "Nhận thực tế", true),
                ("TraDuKien", "Trả dự kiến", true),
                ("HinhThucThue", "Hình thức", true),
                ("TienDichVu", "Tiền dịch vụ", true),
                ("TienCoc", "Tiền cọc", true));
        });
    }

    private void CheckInSelected()
    {
        if (_dgvCheckIn.CurrentRow is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn phiếu đặt phòng cần nhận phòng.");
            return;
        }
        int id = Convert.ToInt32(_dgvCheckIn.CurrentRow.Cells["MaDatPhong"].Value);
        var item = _waitingList.FirstOrDefault(x => x.MaDatPhong == id);
        if (item is null) return;

        if (!UiTheme.Confirm($"Xác nhận khách '{item.TenKhachHang}' nhận phòng ({item.DanhSachPhong})?"))
            return;

        if (UiTheme.RunSafe(() => _bll.CheckIn(id)))
        {
            UiTheme.ShowSuccess("Nhận phòng thành công! Trạng thái phòng đã chuyển sang 'Đang sử dụng'.");
            RefreshData();
        }
    }

    private void AddServiceForStaying()
    {
        if (_dgvCheckOut.CurrentRow is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn khách đang ở để ghi nhận dịch vụ.");
            return;
        }
        int id = Convert.ToInt32(_dgvCheckOut.CurrentRow.Cells["MaDatPhong"].Value);
        using var frm = new FrmGhiNhanDichVu(id);
        if (frm.ShowDialog(FindForm()) == DialogResult.OK)
            RefreshData();
    }

    private void CheckOutSelected()
    {
        if (_dgvCheckOut.CurrentRow is null)
        {
            UiTheme.ShowWarning("Vui lòng chọn khách đang ở cần trả phòng.");
            return;
        }
        int id = Convert.ToInt32(_dgvCheckOut.CurrentRow.Cells["MaDatPhong"].Value);
        using var frm = new FrmCheckOut(id);
        if (frm.ShowDialog(FindForm()) == DialogResult.OK)
            RefreshData();
    }
}
