using System.Text.Json;
using System.Text.Json.Nodes;
using QuanLyHomeStay.DAL;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.Forms;

public class FrmCauHinhDb : Form
{
    private readonly TextBox _txtConn = new();
    private readonly Label _lblStatus = new();

    public FrmCauHinhDb()
    {
        Text = "Cấu hình kết nối SQL Server";
        Size = new Size(600, 290);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.White;
        Font = UiTheme.FontBody;

        var lblTitle = new Label
        {
            Text = "Chuỗi kết nối SQL Server (Connection String)",
            Font = UiTheme.FontSubtitle,
            ForeColor = UiTheme.TextPrimary,
            Location = new Point(20, 18),
            AutoSize = true
        };

        var lblHint = new Label
        {
            Text = "Ví dụ: Server=(localdb)\\MSSQLLocalDB;Database=QuanLyHomeStay;Integrated Security=True;TrustServerCertificate=True;",
            Font = UiTheme.FontSmall,
            ForeColor = UiTheme.TextMuted,
            Location = new Point(20, 46),
            AutoSize = true
        };

        _txtConn.Location = new Point(20, 74);
        _txtConn.Size = new Size(540, 68);
        _txtConn.Multiline = true;
        _txtConn.Font = new Font("Consolas", 9.5f);
        _txtConn.Text = DbHelper.ConnectionString;

        _lblStatus.Location = new Point(20, 152);
        _lblStatus.Size = new Size(540, 32);
        _lblStatus.Font = UiTheme.FontBodyBold;

        var btnTest = UiTheme.CreateButton("🔌 Kiểm tra kết nối", ButtonKind.Outline, 165, 36);
        btnTest.Location = new Point(20, 196);
        btnTest.Click += (_, _) => TestConn();

        var btnSave = UiTheme.CreateButton("💾 Lưu & Áp dụng", ButtonKind.Primary, 150, 36);
        btnSave.Location = new Point(304, 196);
        btnSave.Click += (_, _) => SaveConn();

        var btnClose = UiTheme.CreateButton("Đóng", ButtonKind.Secondary, 96, 36);
        btnClose.Location = new Point(464, 196);
        btnClose.Click += (_, _) => Close();

        Controls.AddRange([lblTitle, lblHint, _txtConn, _lblStatus, btnTest, btnSave, btnClose]);
    }

    private void TestConn()
    {
        var previous = DbHelper.ConnectionString;
        DbHelper.ConnectionString = _txtConn.Text.Trim();
        if (DbHelper.TestConnection(out var err))
        {
            _lblStatus.ForeColor = UiTheme.Success;
            _lblStatus.Text = "✔ Kết nối SQL Server thành công!";
        }
        else
        {
            DbHelper.ConnectionString = previous;
            _lblStatus.ForeColor = UiTheme.Danger;
            _lblStatus.Text = $"✖ Kết nối thất bại: {err}";
        }
    }

    private void SaveConn()
    {
        var conn = _txtConn.Text.Trim();
        if (string.IsNullOrWhiteSpace(conn))
        {
            UiTheme.ShowWarning("Chuỗi kết nối không được để trống.");
            return;
        }

        DbHelper.ConnectionString = conn;
        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            JsonNode? root = File.Exists(path) ? JsonNode.Parse(File.ReadAllText(path)) : new JsonObject();
            root ??= new JsonObject();
            root["ConnectionStrings"] ??= new JsonObject();
            root["ConnectionStrings"]!["DefaultConnection"] = conn;
            File.WriteAllText(path, root.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
            UiTheme.ShowSuccess("Đã lưu cấu hình kết nối thành công.");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            UiTheme.ShowError($"Không thể ghi file appsettings.json: {ex.Message}");
        }
    }
}
