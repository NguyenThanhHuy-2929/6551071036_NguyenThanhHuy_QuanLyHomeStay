using System.Text.Json;
using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;

namespace QuanLyHomeStay.Helpers;

public enum ButtonKind
{
    Primary,
    Secondary,
    Success,
    Warning,
    Danger,
    Outline
}

public record HomestaySettings(string TenHomestay, string DiaChi, string SoDienThoai, string Email);

public static class UiTheme
{
    public static readonly Color Primary = Color.FromArgb(15, 118, 110);       // #0F766E
    public static readonly Color PrimaryDark = Color.FromArgb(17, 94, 89);    // #115E59
    public static readonly Color PrimarySoft = Color.FromArgb(204, 251, 241); // #CCFBF1
    public static readonly Color SidebarBg = Color.FromArgb(30, 41, 59);      // #1E293B
    public static readonly Color SidebarHover = Color.FromArgb(51, 65, 85);   // #334155
    public static readonly Color PageBg = Color.FromArgb(241, 245, 249);      // #F1F5F9
    public static readonly Color CardBg = Color.White;
    public static readonly Color BorderColor = Color.FromArgb(226, 232, 240); // #E2E8F0
    public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);    // #0F172A
    public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);   // #64748B

    public static readonly Color Success = Color.FromArgb(16, 185, 129);
    public static readonly Color Warning = Color.FromArgb(245, 158, 11);
    public static readonly Color Danger = Color.FromArgb(239, 68, 68);
    public static readonly Color Info = Color.FromArgb(14, 165, 233);
    public static readonly Color Neutral = Color.FromArgb(100, 116, 139);

    public static readonly Font FontTitle = new("Segoe UI", 16f, FontStyle.Bold);
    public static readonly Font FontSubtitle = new("Segoe UI", 11.5f, FontStyle.Bold);
    public static readonly Font FontBody = new("Segoe UI", 9.5f, FontStyle.Regular);
    public static readonly Font FontBodyBold = new("Segoe UI", 9.5f, FontStyle.Bold);
    public static readonly Font FontSmall = new("Segoe UI", 8.5f, FontStyle.Regular);

    public static (Color Back, Color Fore, Color Accent) GetRoomStatusColors(string status) => status switch
    {
        AppConstants.TrangThaiPhong.Trong => (Color.FromArgb(209, 250, 229), Color.FromArgb(6, 95, 70), Success),
        AppConstants.TrangThaiPhong.DangSuDung => (Color.FromArgb(254, 226, 226), Color.FromArgb(153, 27, 27), Danger),
        AppConstants.TrangThaiPhong.DaDatTruoc => (Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14), Warning),
        AppConstants.TrangThaiPhong.DangDonDep => (Color.FromArgb(224, 242, 254), Color.FromArgb(7, 89, 133), Info),
        AppConstants.TrangThaiPhong.BaoTri => (Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85), Neutral),
        _ => (Color.White, TextPrimary, Neutral)
    };

    public static Button CreateButton(string text, ButtonKind kind = ButtonKind.Primary, int width = 120, int height = 36)
    {
        var btn = new Button
        {
            Text = text,
            Width = width,
            Height = height,
            FlatStyle = FlatStyle.Flat,
            Font = FontBodyBold,
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter
        };
        StyleButton(btn, kind);
        return btn;
    }

    public static void StyleButton(Button btn, ButtonKind kind)
    {
        btn.FlatStyle = FlatStyle.Flat;
        btn.Font = FontBodyBold;
        btn.Cursor = Cursors.Hand;
        btn.FlatAppearance.BorderSize = kind == ButtonKind.Outline ? 1 : 0;

        switch (kind)
        {
            case ButtonKind.Primary:
                btn.BackColor = Primary;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = PrimaryDark;
                break;
            case ButtonKind.Secondary:
                btn.BackColor = SidebarBg;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = SidebarHover;
                break;
            case ButtonKind.Success:
                btn.BackColor = Success;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(5, 150, 105);
                break;
            case ButtonKind.Warning:
                btn.BackColor = Warning;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 119, 6);
                break;
            case ButtonKind.Danger:
                btn.BackColor = Danger;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 38, 38);
                break;
            case ButtonKind.Outline:
                btn.BackColor = Color.White;
                btn.ForeColor = TextPrimary;
                btn.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
                btn.FlatAppearance.MouseOverBackColor = PageBg;
                break;
        }
    }

    public static void StyleDataGridView(DataGridView dgv)
    {
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.GridColor = BorderColor;
        dgv.RowHeadersVisible = false;
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AllowUserToResizeRows = false;
        dgv.ReadOnly = true;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.EnableHeadersVisualStyles = false;
        dgv.RowTemplate.Height = 36;
        dgv.ColumnHeadersHeight = 40;
        dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

        dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = SidebarBg,
            ForeColor = Color.White,
            Font = FontBodyBold,
            Padding = new Padding(8, 0, 8, 0),
            Alignment = DataGridViewContentAlignment.MiddleLeft
        };

        dgv.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = TextPrimary,
            Font = FontBody,
            Padding = new Padding(8, 4, 8, 4),
            SelectionBackColor = PrimarySoft,
            SelectionForeColor = TextPrimary
        };

        dgv.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(248, 250, 252),
            ForeColor = TextPrimary,
            Font = FontBody,
            Padding = new Padding(8, 4, 8, 4),
            SelectionBackColor = PrimarySoft,
            SelectionForeColor = TextPrimary
        };
    }

    public static Panel CreateCard(Padding? padding = null) => new()
    {
        BackColor = CardBg,
        Padding = padding ?? new Padding(16),
        Margin = new Padding(0, 0, 0, 12)
    };

    public static void ShowSuccess(string message, string title = "Thành công") =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void ShowWarning(string message, string title = "Thông báo") =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void ShowError(string message, string title = "Lỗi hệ thống") =>
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static bool Confirm(string message, string title = "Xác nhận") =>
        MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static bool RunSafe(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (BusinessException ex)
        {
            ShowWarning(ex.Message, "Kiểm tra nghiệp vụ");
            return false;
        }
        catch (Exception ex)
        {
            ShowError($"Đã xảy ra lỗi: {ex.Message}");
            return false;
        }
    }

    public static string FormatVnd(decimal amount) => $"{amount:N0} đ";

    public static void SetGridHeaders(DataGridView dgv, params (string Name, string Header, bool Visible)[] columns)
    {
        foreach (var (name, header, visible) in columns)
        {
            var col = dgv.Columns[name];
            if (col is null) continue;
            col.HeaderText = header;
            col.Visible = visible;
        }
    }

    public static HomestaySettings LoadHomestaySettings()
    {
        var fallback = new HomestaySettings(
            "AN NHIÊN HOMESTAY",
            "128 Đường Hoa Anh Đào, Phường 3, TP. Đà Lạt",
            "0901 234 567",
            "lienhe@annhienhomestay.vn");

        try
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(path))
                return fallback;

            using var doc = JsonDocument.Parse(File.ReadAllText(path));
            if (doc.RootElement.TryGetProperty("HomestayInfo", out var info))
            {
                return new HomestaySettings(
                    info.TryGetProperty("TenHomestay", out var ten) ? ten.GetString() ?? fallback.TenHomestay : fallback.TenHomestay,
                    info.TryGetProperty("DiaChi", out var dc) ? dc.GetString() ?? fallback.DiaChi : fallback.DiaChi,
                    info.TryGetProperty("SoDienThoai", out var sdt) ? sdt.GetString() ?? fallback.SoDienThoai : fallback.SoDienThoai,
                    info.TryGetProperty("Email", out var email) ? email.GetString() ?? fallback.Email : fallback.Email);
            }
        }
        catch
        {
            // Return fallback
        }

        return fallback;
    }
}
