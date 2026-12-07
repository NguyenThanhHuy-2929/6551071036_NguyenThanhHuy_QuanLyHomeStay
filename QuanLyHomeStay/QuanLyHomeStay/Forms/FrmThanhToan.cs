using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmThanhToan : Form
{
    private readonly HoaDonBLL _bll = new();
    private readonly HoaDonDto _hoaDon;

    private readonly NumericUpDown _numSoTien = new() { Maximum = 500_000_000, Increment = 50_000, ThousandsSeparator = true };
    private readonly ComboBox _cboPhuongThuc = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtMaGiaoDich = new();
    private readonly TextBox _txtGhiChu = new();

    public FrmThanhToan(HoaDonDto hoaDon)
    {
        _hoaDon = hoaDon;
        Text = $"Thanh toán hóa đơn {hoaDon.SoHoaDon}";
        Size = new Size(440, 360);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = UiTheme.FontBody;

        BuildUi();
    }

    private void BuildUi()
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 1
        };

        panel.Controls.Add(new Label
        {
            Text = $"Khách hàng: {_hoaDon.TenKhachHang}\nTổng hóa đơn: {UiTheme.FormatVnd(_hoaDon.TongThanhToan)}  |  Còn lại: {UiTheme.FormatVnd(_hoaDon.ConLai)}",
            Font = UiTheme.FontBodyBold,
            ForeColor = UiTheme.Primary,
            AutoSize = true,
            Margin = new Padding(0, 0, 0, 10)
        });

        panel.Controls.Add(new Label { Text = "Số tiền thanh toán (VNĐ) *", Font = UiTheme.FontBodyBold, AutoSize = true });
        _numSoTien.Dock = DockStyle.Fill;
        _numSoTien.Value = Math.Clamp(_hoaDon.ConLai, 0, _numSoTien.Maximum);
        panel.Controls.Add(_numSoTien);

        panel.Controls.Add(new Label { Text = "Phương thức thanh toán *", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) });
        _cboPhuongThuc.Items.AddRange(AppConstants.PhuongThucThanhToan.TatCa);
        _cboPhuongThuc.SelectedIndex = 0;
        _cboPhuongThuc.Dock = DockStyle.Fill;
        panel.Controls.Add(_cboPhuongThuc);

        panel.Controls.Add(new Label { Text = "Mã giao dịch (nếu chuyển khoản / thẻ)", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) });
        _txtMaGiaoDich.Dock = DockStyle.Fill;
        panel.Controls.Add(_txtMaGiaoDich);

        panel.Controls.Add(new Label { Text = "Ghi chú", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) });
        _txtGhiChu.Dock = DockStyle.Fill;
        panel.Controls.Add(_txtGhiChu);

        var btnFlow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 14, 0, 0)
        };
        var btnSave = UiTheme.CreateButton("💳 Xác nhận thu tiền", ButtonKind.Success, 165, 36);
        var btnCancel = UiTheme.CreateButton("Hủy", ButtonKind.Outline, 90, 36);
        btnSave.Click += (_, _) => SavePayment();
        btnCancel.Click += (_, _) => Close();
        btnFlow.Controls.AddRange([btnCancel, btnSave]);
        panel.Controls.Add(btnFlow);

        Controls.Add(panel);
    }

    private void SavePayment()
    {
        UiTheme.RunSafe(() =>
        {
            string phuongThuc = _cboPhuongThuc.SelectedItem?.ToString() ?? AppConstants.PhuongThucThanhToan.TienMat;
            _bll.AddThanhToan(_hoaDon.MaHD, _numSoTien.Value, phuongThuc, _txtMaGiaoDich.Text, _txtGhiChu.Text);
            UiTheme.ShowSuccess("Ghi nhận thanh toán thành công!");
            DialogResult = DialogResult.OK;
            Close();
        });
    }
}
