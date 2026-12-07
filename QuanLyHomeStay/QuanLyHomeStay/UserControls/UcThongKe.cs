using QuanLyHomeStay.BLL;
using QuanLyHomeStay.DTO;
using QuanLyHomeStay.Helpers;

namespace QuanLyHomeStay.UserControls;

public class UcThongKe : UserControl
{
    private readonly ThongKeBLL _bll = new();

    private readonly ComboBox _cboMode = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly DateTimePicker _dtpTuNgay = new() { Format = DateTimePickerFormat.Short };
    private readonly DateTimePicker _dtpDenNgay = new() { Format = DateTimePickerFormat.Short };
    private readonly NumericUpDown _numNam = new() { Minimum = 2020, Maximum = 2099, Value = DateTime.Now.Year };

    private readonly Label _lblTongDoanhThu = new();
    private readonly Label _lblSoHoaDon = new();
    private readonly Label _lblSoLuotDat = new();
    private readonly Label _lblTongKhach = new();

    private readonly RevenueChartPanel _chartPanel = new();
    private readonly DataGridView _dgvRoomStatus = new();
    private readonly DataGridView _dgvTopRooms = new();
    private readonly DataGridView _dgvTopServices = new();

    public UcThongKe()
    {
        BackColor = UiTheme.PageBg;
        Font = UiTheme.FontBody;
        Dock = DockStyle.Fill;
        _dtpTuNgay.Value = DateTime.Today.AddDays(-30);
        _dtpDenNgay.Value = DateTime.Today;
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
            RowCount = 4
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50f));

        // 1. Filter bar
        var filterCard = UiTheme.CreateCard(new Padding(10));
        filterCard.Dock = DockStyle.Fill;
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
        _cboMode.Items.AddRange(["Theo ngày", "Theo tháng (trong năm)", "Theo năm"]);
        _cboMode.SelectedIndex = 0;
        _cboMode.Width = 170;
        _cboMode.SelectedIndexChanged += (_, _) => UpdateFilterInputs();
        _dtpTuNgay.Width = 115;
        _dtpDenNgay.Width = 115;
        _numNam.Width = 80;
        _numNam.Enabled = false;
        var btnApply = UiTheme.CreateButton("📊 Thống kê", ButtonKind.Primary, 120, 32);
        btnApply.Click += (_, _) => RefreshData();

        flow.Controls.AddRange([
            new Label { Text = "Chế độ:", AutoSize = true, Margin = new Padding(0, 7, 4, 0), Font = UiTheme.FontBodyBold },
            _cboMode,
            new Label { Text = "Từ ngày:", AutoSize = true, Margin = new Padding(10, 7, 4, 0) },
            _dtpTuNgay,
            new Label { Text = "Đến ngày:", AutoSize = true, Margin = new Padding(8, 7, 4, 0) },
            _dtpDenNgay,
            new Label { Text = "Năm:", AutoSize = true, Margin = new Padding(10, 7, 4, 0) },
            _numNam,
            btnApply
        ]);
        filterCard.Controls.Add(flow);

        // 2. Summary cards
        var kpiGrid = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1, Margin = new Padding(0, 0, 0, 10) };
        for (int i = 0; i < 4; i++)
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        kpiGrid.Controls.Add(CreateStatCard("DOANH THU KỲ CHỌN", UiTheme.Primary, _lblTongDoanhThu), 0, 0);
        kpiGrid.Controls.Add(CreateStatCard("SỐ HÓA ĐƠN", UiTheme.Info, _lblSoHoaDon), 1, 0);
        kpiGrid.Controls.Add(CreateStatCard("SỐ LƯỢT ĐẶT PHÒNG", UiTheme.Warning, _lblSoLuotDat), 2, 0);
        kpiGrid.Controls.Add(CreateStatCard("TỔNG LƯỢT KHÁCH", UiTheme.Success, _lblTongKhach), 3, 0);

        // 3. Chart + Room status
        var midSplit = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0, 0, 0, 10) };
        midSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68f));
        midSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32f));

        var chartCard = UiTheme.CreateCard(new Padding(12));
        chartCard.Dock = DockStyle.Fill;
        chartCard.Margin = new Padding(0, 0, 10, 0);
        var lblChart = new Label { Text = "Biểu đồ doanh thu trực quan", Font = UiTheme.FontSubtitle, Dock = DockStyle.Top, Height = 26 };
        _chartPanel.Dock = DockStyle.Fill;
        chartCard.Controls.Add(_chartPanel);
        chartCard.Controls.Add(lblChart);

        var statusCard = UiTheme.CreateCard(new Padding(12));
        statusCard.Dock = DockStyle.Fill;
        statusCard.Margin = new Padding(0);
        var lblStatus = new Label { Text = "Thống kê tình trạng phòng", Font = UiTheme.FontSubtitle, Dock = DockStyle.Top, Height = 26 };
        _dgvRoomStatus.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgvRoomStatus);
        statusCard.Controls.Add(_dgvRoomStatus);
        statusCard.Controls.Add(lblStatus);

        midSplit.Controls.Add(chartCard, 0, 0);
        midSplit.Controls.Add(statusCard, 1, 0);

        // 4. Top rooms + Top services
        var botSplit = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
        botSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        botSplit.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));

        var topRoomCard = UiTheme.CreateCard(new Padding(12));
        topRoomCard.Dock = DockStyle.Fill;
        topRoomCard.Margin = new Padding(0, 0, 10, 0);
        var lblTopR = new Label { Text = "Top phòng được sử dụng nhiều nhất", Font = UiTheme.FontSubtitle, Dock = DockStyle.Top, Height = 26 };
        _dgvTopRooms.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgvTopRooms);
        topRoomCard.Controls.Add(_dgvTopRooms);
        topRoomCard.Controls.Add(lblTopR);

        var topSvcCard = UiTheme.CreateCard(new Padding(12));
        topSvcCard.Dock = DockStyle.Fill;
        topSvcCard.Margin = new Padding(0);
        var lblTopS = new Label { Text = "Top dịch vụ được sử dụng nhiều nhất", Font = UiTheme.FontSubtitle, Dock = DockStyle.Top, Height = 26 };
        _dgvTopServices.Dock = DockStyle.Fill;
        UiTheme.StyleDataGridView(_dgvTopServices);
        topSvcCard.Controls.Add(_dgvTopServices);
        topSvcCard.Controls.Add(lblTopS);

        botSplit.Controls.Add(topRoomCard, 0, 0);
        botSplit.Controls.Add(topSvcCard, 1, 0);

        root.Controls.Add(filterCard, 0, 0);
        root.Controls.Add(kpiGrid, 0, 1);
        root.Controls.Add(midSplit, 0, 2);
        root.Controls.Add(botSplit, 0, 3);
        Controls.Add(root);
    }

    private void UpdateFilterInputs()
    {
        bool byDay = _cboMode.SelectedIndex == 0;
        bool byMonth = _cboMode.SelectedIndex == 1;
        _dtpTuNgay.Enabled = byDay;
        _dtpDenNgay.Enabled = byDay;
        _numNam.Enabled = byMonth;
    }

    private static Panel CreateStatCard(string title, Color accent, Label lblValue)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 10, 0),
            Padding = new Padding(14, 10, 14, 10)
        };
        var bar = new Panel { Dock = DockStyle.Top, Height = 4, BackColor = accent };
        var lblTitle = new Label { Text = title, Font = UiTheme.FontSmall, ForeColor = UiTheme.TextMuted, Location = new Point(12, 12), AutoSize = true };
        lblValue.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
        lblValue.ForeColor = UiTheme.TextPrimary;
        lblValue.Location = new Point(12, 36);
        lblValue.AutoSize = true;
        lblValue.Text = "0";
        card.Controls.AddRange([lblTitle, lblValue, bar]);
        return card;
    }

    public void RefreshData()
    {
        UiTheme.RunSafe(() =>
        {
            DateTime tu = _dtpTuNgay.Value.Date;
            DateTime den = _dtpDenNgay.Value.Date;
            if (_cboMode.SelectedIndex == 1)
            {
                int year = (int)_numNam.Value;
                tu = new DateTime(year, 1, 1);
                den = new DateTime(year, 12, 31);
            }
            else if (_cboMode.SelectedIndex == 2)
            {
                tu = new DateTime(2000, 1, 1);
                den = new DateTime(2099, 12, 31);
            }

            List<RevenueStatDto> revenueStats = _cboMode.SelectedIndex switch
            {
                1 => _bll.GetRevenueByMonth((int)_numNam.Value),
                2 => _bll.GetRevenueByYear(),
                _ => _bll.GetRevenueByDay(tu, den)
            };

            _chartPanel.SetData(revenueStats);
            _lblTongDoanhThu.Text = UiTheme.FormatVnd(revenueStats.Sum(x => x.DoanhThu));
            _lblSoHoaDon.Text = revenueStats.Sum(x => x.SoHoaDon).ToString("N0");

            var (soLuotDat, tongKhach) = _bll.GetGuestStats(tu, den);
            _lblSoLuotDat.Text = soLuotDat.ToString("N0");
            _lblTongKhach.Text = tongKhach.ToString("N0");

            var roomStats = _bll.GetRoomStatusStats();
            _dgvRoomStatus.DataSource = roomStats;
            UiTheme.SetGridHeaders(_dgvRoomStatus,
                ("TrangThai", "Trạng thái", true),
                ("SoLuong", "Số phòng", true));

            var topRooms = _bll.GetTopRooms(tu, den);
            _dgvTopRooms.DataSource = topRooms.Select(x => new
            {
                x.SoPhong,
                x.TenPhong,
                x.TenLoai,
                x.SoLuotThue,
                DoanhThu = UiTheme.FormatVnd(x.TongDoanhThu)
            }).ToList();
            UiTheme.SetGridHeaders(_dgvTopRooms,
                ("SoPhong", "Mã phòng", true),
                ("TenPhong", "Tên phòng", true),
                ("TenLoai", "Loại", true),
                ("SoLuotThue", "Lượt thuê", true),
                ("DoanhThu", "Doanh thu", true));

            var topServices = _bll.GetTopServices(tu, den);
            _dgvTopServices.DataSource = topServices.Select(x => new
            {
                x.TenDV,
                x.LoaiDV,
                x.TongSoLuong,
                DoanhThu = UiTheme.FormatVnd(x.TongThanhTien)
            }).ToList();
            UiTheme.SetGridHeaders(_dgvTopServices,
                ("TenDV", "Tên dịch vụ", true),
                ("LoaiDV", "Loại", true),
                ("TongSoLuong", "Số lượng", true),
                ("DoanhThu", "Doanh thu", true));
        });
    }

    private sealed class RevenueChartPanel : Panel
    {
        private List<RevenueStatDto> _data = [];

        public RevenueChartPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
            Resize += (_, _) => Invalidate();
        }

        public void SetData(List<RevenueStatDto> data)
        {
            _data = data;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (_data.Count == 0)
            {
                using var emptyBrush = new SolidBrush(UiTheme.TextMuted);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Chưa có dữ liệu doanh thu trong khoảng thời gian đã chọn", UiTheme.FontBody, emptyBrush, ClientRectangle, sf);
                return;
            }

            int padLeft = 74;
            int padRight = 20;
            int padTop = 26;
            int padBottom = 38;
            var plot = new Rectangle(padLeft, padTop, Math.Max(40, Width - padLeft - padRight), Math.Max(40, Height - padTop - padBottom));

            decimal maxVal = Math.Max(1m, _data.Max(x => x.DoanhThu));
            using var gridPen = new Pen(UiTheme.BorderColor, 1);
            using var axisPen = new Pen(UiTheme.TextMuted, 1);
            using var labelBrush = new SolidBrush(UiTheme.TextMuted);
            using var valueBrush = new SolidBrush(UiTheme.PrimaryDark);
            using var barBrush = new SolidBrush(UiTheme.Primary);

            // Gridlines (4 steps)
            for (int i = 0; i <= 4; i++)
            {
                float y = plot.Bottom - (plot.Height * i / 4f);
                g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                decimal tickVal = maxVal * i / 4m;
                string tickText = tickVal >= 1_000_000 ? $"{tickVal / 1_000_000m:0.##}M" : $"{tickVal:N0}";
                var tickSize = g.MeasureString(tickText, UiTheme.FontSmall);
                g.DrawString(tickText, UiTheme.FontSmall, labelBrush, plot.Left - tickSize.Width - 6, y - tickSize.Height / 2f);
            }

            g.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);
            g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

            int count = _data.Count;
            float slotWidth = (float)plot.Width / count;
            float barWidth = Math.Min(48f, Math.Max(14f, slotWidth * 0.56f));

            for (int i = 0; i < count; i++)
            {
                var item = _data[i];
                float ratio = (float)(item.DoanhThu / maxVal);
                float barHeight = Math.Max(2f, ratio * plot.Height);
                float x = plot.Left + i * slotWidth + (slotWidth - barWidth) / 2f;
                float y = plot.Bottom - barHeight;

                g.FillRectangle(barBrush, x, y, barWidth, barHeight);

                string valText = item.DoanhThu >= 1_000_000 ? $"{item.DoanhThu / 1_000_000m:0.##}tr" : $"{item.DoanhThu / 1_000m:0.#}k";
                var valSize = g.MeasureString(valText, UiTheme.FontSmall);
                g.DrawString(valText, UiTheme.FontSmall, valueBrush, x + (barWidth - valSize.Width) / 2f, y - valSize.Height - 2);

                var xSize = g.MeasureString(item.NhanThoiGian, UiTheme.FontSmall);
                g.DrawString(item.NhanThoiGian, UiTheme.FontSmall, labelBrush, x + (barWidth - xSize.Width) / 2f, plot.Bottom + 6);
            }
        }
    }
}
