using QuanLyHomeStay.BLL;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmDoiMatKhau : Form
{
    private readonly TaiKhoanBLL _bll = new();
    private readonly TextBox _txtOld = new() { UseSystemPasswordChar = true };
    private readonly TextBox _txtNew = new() { UseSystemPasswordChar = true };
    private readonly TextBox _txtConfirm = new() { UseSystemPasswordChar = true };

    public FrmDoiMatKhau()
    {
        Text = "Đổi mật khẩu";
        Size = new Size(420, 310);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = UiTheme.FontBody;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 1,
            RowCount = 7
        };

        layout.Controls.Add(new Label { Text = "Mật khẩu hiện tại", Font = UiTheme.FontBodyBold, AutoSize = true });
        _txtOld.Dock = DockStyle.Fill;
        layout.Controls.Add(_txtOld);

        layout.Controls.Add(new Label { Text = "Mật khẩu mới (tối thiểu 6 ký tự)", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) });
        _txtNew.Dock = DockStyle.Fill;
        layout.Controls.Add(_txtNew);

        layout.Controls.Add(new Label { Text = "Xác nhận mật khẩu mới", Font = UiTheme.FontBodyBold, AutoSize = true, Margin = new Padding(0, 8, 0, 0) });
        _txtConfirm.Dock = DockStyle.Fill;
        layout.Controls.Add(_txtConfirm);

        var btnPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 12, 0, 0)
        };
        var btnSave = UiTheme.CreateButton("💾 Lưu mật khẩu", ButtonKind.Primary, 140, 36);
        var btnCancel = UiTheme.CreateButton("Hủy", ButtonKind.Outline, 90, 36);
        btnSave.Click += (_, _) => SavePassword();
        btnCancel.Click += (_, _) => Close();
        btnPanel.Controls.AddRange([btnCancel, btnSave]);
        layout.Controls.Add(btnPanel);

        Controls.Add(layout);
        AcceptButton = btnSave;
    }

    private void SavePassword()
    {
        UiTheme.RunSafe(() =>
        {
            var user = SessionContext.RequireLogin();
            _bll.ChangePassword(user.MaTK, _txtOld.Text, _txtNew.Text, _txtConfirm.Text);
            UiTheme.ShowSuccess("Đổi mật khẩu thành công!");
            DialogResult = DialogResult.OK;
            Close();
        });
    }
}
