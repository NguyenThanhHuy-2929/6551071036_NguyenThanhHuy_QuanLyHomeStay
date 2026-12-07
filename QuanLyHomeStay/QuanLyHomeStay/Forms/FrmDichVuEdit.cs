using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmDichVuEdit : Form
{
    private readonly DichVuBLL _bll = new();
    private readonly DichVuDto _dto;

    private readonly TextBox _txtTenDV = new();
    private readonly ComboBox _cboLoaiDV = new() { DropDownStyle = ComboBoxStyle.DropDown };
    private readonly TextBox _txtDonViTinh = new();
    private readonly NumericUpDown _numDonGia = new() { Maximum = 50_000_000, Increment = 5_000, ThousandsSeparator = true };
    private readonly CheckBox _chkTrangThai = new() { Text = "Đang kinh doanh", Checked = true, AutoSize = true };
    private readonly TextBox _txtMoTa = new() { Multiline = true, Height = 54 };

    public FrmDichVuEdit(DichVuDto? dto = null)
    {
        _dto = dto ?? new DichVuDto { LoaiDV = "Đồ uống", DonViTinh = "Ly", DonGia = 30000, TrangThai = true };
        Text = _dto.MaDV > 0 ? "Cập nhật dịch vụ" : "Thêm dịch vụ mới";
        Size = new Size(460, 420);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = UiTheme.FontBody;

        BuildUi();
        LoadData();
    }

    private void BuildUi()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 2
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

        panel.Controls.Add(new Label { Text = "Tên dịch vụ *", Font = UiTheme.FontBodyBold, AutoSize = true }, 0, 0);
        panel.SetColumnSpan(_txtTenDV, 2);
        _txtTenDV.Dock = DockStyle.Fill;
        panel.Controls.Add(_txtTenDV, 0, 1);

        panel.Controls.Add(new Label { Text = "Loại dịch vụ *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 2);
        panel.Controls.Add(new Label { Text = "Đơn vị tính *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(8, 8, 0, 0) }, 1, 2);
        _cboLoaiDV.Items.AddRange(["Đồ uống", "Đồ ăn", "Giặt ủi", "Thuê xe", "Khác"]);
        _cboLoaiDV.Dock = DockStyle.Fill;
        _txtDonViTinh.Dock = DockStyle.Fill;
        _txtDonViTinh.Margin = new Padding(8, 3, 0, 3);
        panel.Controls.Add(_cboLoaiDV, 0, 3);
        panel.Controls.Add(_txtDonViTinh, 1, 3);

        panel.Controls.Add(new Label { Text = "Đơn giá (VNĐ) *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 4);
        _numDonGia.Dock = DockStyle.Fill;
        _chkTrangThai.Margin = new Padding(8, 8, 0, 0);
        panel.Controls.Add(_numDonGia, 0, 5);
        panel.Controls.Add(_chkTrangThai, 1, 5);

        panel.Controls.Add(new Label { Text = "Mô tả", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) }, 0, 6);
        panel.SetColumnSpan(_txtMoTa, 2);
        _txtMoTa.Dock = DockStyle.Fill;
        panel.Controls.Add(_txtMoTa, 0, 7);

        var btnFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 14, 0, 0)
        };
        var btnSave = UiTheme.CreateButton("💾 Lưu dịch vụ", ButtonKind.Primary, 130, 36);
        var btnCancel = UiTheme.CreateButton("Hủy", ButtonKind.Outline, 90, 36);
        btnSave.Click += (_, _) => Save();
        btnCancel.Click += (_, _) => Close();
        btnFlow.Controls.AddRange([btnCancel, btnSave]);
        panel.SetColumnSpan(btnFlow, 2);
        panel.Controls.Add(btnFlow, 0, 8);

        Controls.Add(panel);
        AcceptButton = btnSave;
    }

    private void LoadData()
    {
        _txtTenDV.Text = _dto.TenDV;
        _cboLoaiDV.Text = _dto.LoaiDV;
        _txtDonViTinh.Text = _dto.DonViTinh;
        _numDonGia.Value = Math.Clamp(_dto.DonGia, _numDonGia.Minimum, _numDonGia.Maximum);
        _chkTrangThai.Checked = _dto.TrangThai;
        _txtMoTa.Text = _dto.MoTa ?? "";
    }

    private void Save()
    {
        UiTheme.RunSafe(() =>
        {
            _dto.TenDV = _txtTenDV.Text;
            _dto.LoaiDV = _cboLoaiDV.Text;
            _dto.DonViTinh = _txtDonViTinh.Text;
            _dto.DonGia = _numDonGia.Value;
            _dto.TrangThai = _chkTrangThai.Checked;
            _dto.MoTa = _txtMoTa.Text;
            _bll.Save(_dto);
            DialogResult = DialogResult.OK;
            Close();
        });
    }
}
