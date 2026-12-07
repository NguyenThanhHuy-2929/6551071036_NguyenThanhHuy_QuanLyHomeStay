using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmDatLaiMatKhau : Form
{
    private readonly TaiKhoanBLL _bll = new();
    private readonly TaiKhoanDto _tk;
    private readonly TextBox _txtNew = new() { UseSystemPasswordChar = true };
    private readonly TextBox _txtConfirm = new() { UseSystemPasswordChar = true };

    public FrmDatLaiMatKhau(TaiKhoanDto tk)
    {
        _tk = tk;
        Text = $"Đặt lại mật khẩu - {tk.TenDangNhap}";
        Size = new Size(400, 250);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = UiTheme.FontBody;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(20), ColumnCount = 1 };
        layout.Controls.Add(new Label { Text = $"Tài khoản: {tk.TenDangNhap} ({tk.HoTenNhanVien})", Font = UiTheme.FontBodyBold, ForeColor = UiTheme.Primary, AutoSize = true });
        layout.Controls.Add(new Label { Text = "Mật khẩu mới (>= 6 ký tự)", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 10, 0, 0) });
        _txtNew.Dock = DockStyle.Fill;
        layout.Controls.Add(_txtNew);
        layout.Controls.Add(new Label { Text = "Xác nhận mật khẩu mới", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) });
        _txtConfirm.Dock = DockStyle.Fill;
        layout.Controls.Add(_txtConfirm);

        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 12, 0, 0) };
        var btnSave = UiTheme.CreateButton("🔑 Đặt lại", ButtonKind.Primary, 115, 34);
        var btnCancel = UiTheme.CreateButton("Hủy", ButtonKind.Outline, 85, 34);
        btnSave.Click += (_, _) =>
        {
            if (_txtNew.Text != _txtConfirm.Text)
            {
                UiTheme.ShowWarning("Xác nhận mật khẩu không khớp.");
                return;
            }
            if (UiTheme.RunSafe(() => _bll.ResetPassword(_tk.MaTK, _txtNew.Text)))
            {
                UiTheme.ShowSuccess("Đặt lại mật khẩu thành công!");
                DialogResult = DialogResult.OK;
                Close();
            }
        };
        btnCancel.Click += (_, _) => Close();
        flow.Controls.AddRange([btnCancel, btnSave]);
        layout.Controls.Add(flow);
        Controls.Add(layout);
    }
}
