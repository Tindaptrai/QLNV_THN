using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


namespace ClientStaffManager
{
    public partial class btnExportAllExcel : Form
    {
        private const string BASE_URL_API = "http://localhost:5095/";
        private static readonly HttpClient _httpClient = new HttpClient();
        private string _token = ""; // sẽ gán token thật sau
        public btnExportAllExcel()
        {
            InitializeComponent();
            _token = GlobalState.AccessToken;
            InitStatisticTypes();
            InitDefaultDateRange();
        }

        // ====== KHỞI TẠO COMBOBOX VÀ NGÀY MẶC ĐỊNH ======
        private void InitStatisticTypes()
        {
            cboStatisticType.Items.Clear();
            cboStatisticType.Items.Add("Lương theo tháng");
            cboStatisticType.Items.Add("Số ca làm việc");
            cboStatisticType.Items.Add("Số email cảnh báo");

            if (cboStatisticType.Items.Count > 0)
                cboStatisticType.SelectedIndex = 0;
        }

        private void InitDefaultDateRange()
        {
            var today = DateTime.Today;
            dtpTo.Value = today;
            dtpFrom.Value = today.AddDays(-30);
        }

        // ====== SỰ KIỆN NÚT LỌC VÀ CHỌN LOẠI THỐNG KÊ ======

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            LoadStatistics();
        }

        private void cboStatisticType_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Khi đổi loại thống kê, nếu đã nhập mã NV thì tự load
            if (!string.IsNullOrWhiteSpace(txtEmployeeId.Text))
            {
                LoadStatistics();
            }
        }

        private void btnToday_Click(object sender, EventArgs e)
        {
            var today = DateTime.Today;
            dtpFrom.Value = today;
            dtpTo.Value = today;
            LoadStatistics();
        }

        private void btnLast7Days_Click(object sender, EventArgs e)
        {
            var today = DateTime.Today;
            dtpTo.Value = today;
            dtpFrom.Value = today.AddDays(-6);
            LoadStatistics();
        }

        private void btnLast30Days_Click(object sender, EventArgs e)
        {
            var today = DateTime.Today;
            dtpTo.Value = today;
            dtpFrom.Value = today.AddDays(-29);
            LoadStatistics();
        }

        private void btnThisMonth_Click(object sender, EventArgs e)
        {
            var today = DateTime.Today;
            var first = new DateTime(today.Year, today.Month, 1);
            dtpFrom.Value = first;
            dtpTo.Value = first.AddMonths(1).AddDays(-1);
            LoadStatistics();
        }

        // ====== HÀM PHỤ: ĐẢM BẢO SERIES TỒN TẠI ======

        private Series EnsureSeries(Chart chart, string seriesName, SeriesChartType chartType)
        {
            Series s = null;

            if (chart.Series.IndexOf(seriesName) >= 0)
            {
                s = chart.Series[seriesName];
            }
            else if (chart.Series.Count > 0)
            {
                s = chart.Series[0];
                s.Name = seriesName;
                s.ChartType = chartType;
            }
            else
            {
                s = new Series(seriesName);
                s.ChartType = chartType;
                chart.Series.Add(s);
            }

            return s;
        }

        // ====== HÀM CHÍNH: LOAD THỐNG KÊ ======

        private void LoadStatistics()
        {
            // 1. Lấy và kiểm tra mã nhân viên TRƯỚC khi động vào chart
            string textMaNv = txtEmployeeId.Text.Trim();

            if (string.IsNullOrWhiteSpace(textMaNv))
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                lblTotalSummary.Text = "Vui lòng nhập mã nhân viên.";
                return;
            }

            if (!int.TryParse(textMaNv, out int maNhanVien))
            {
                MessageBox.Show("Mã nhân viên không hợp lệ (phải là số).",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                lblTotalSummary.Text = "Mã nhân viên không hợp lệ.";
                return;
            }

            if (cboStatisticType.SelectedItem == null)
            {
                lblTotalSummary.Text = "Vui lòng chọn loại thống kê.";
                return;
            }

            string loai = cboStatisticType.SelectedItem.ToString();
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;

            // 2. Đảm bảo Series tồn tại rồi mới clear
            var barSeries = EnsureSeries(chartBar, "Series1", SeriesChartType.Column);
            var pieSeries = EnsureSeries(chartPie, "Series1", SeriesChartType.Pie);

            barSeries.Points.Clear();
            pieSeries.Points.Clear();

            // 3. Lấy data giả lập (sau này thay bằng API thật)
            List<(string Label, double Value)> data = null;

            if (loai == "Lương theo tháng")
            {
                data = GenerateFakeSalaryData(maNhanVien, from, to);
                BindDataToCharts(data, "Lương theo tháng", "Tỷ lệ lương");
            }
            else if (loai == "Số ca làm việc")
            {
                data = GenerateFakeShiftData(maNhanVien, from, to);
                BindDataToCharts(data, "Số ca làm việc", "Tỷ lệ ca làm");
            }
            else if (loai == "Số email cảnh báo")
            {
                data = GenerateFakeEmailData(maNhanVien, from, to);
                BindDataToCharts(data, "Số email cảnh báo", "Tỷ lệ email");
            }

            UpdateTotalPanelFromChart();
        }

        // ====== HÀM BIND DỮ LIỆU LÊN 2 BIỂU ĐỒ ======

        private void BindDataToCharts(List<(string Label, double Value)> data,
                                      string barTitle,
                                      string pieTitle)
        {
            var barSeries = EnsureSeries(chartBar, "Series1", SeriesChartType.Column);
            var pieSeries = EnsureSeries(chartPie, "Series1", SeriesChartType.Pie);

            barSeries.Points.Clear();
            pieSeries.Points.Clear();

            foreach (var item in data)
            {
                barSeries.Points.AddXY(item.Label, item.Value);
                pieSeries.Points.AddXY(item.Label, item.Value);
            }

            chartBar.Titles.Clear();
            chartBar.Titles.Add(barTitle);

            chartPie.Titles.Clear();
            chartPie.Titles.Add(pieTitle);
        }

        // ====== CONVERT DATA TỪ CHART SANG TEXT (PANEL TOTAL) ======

        private void UpdateTotalPanelFromChart()
        {
            var barSeries = EnsureSeries(chartBar, "Series1", SeriesChartType.Column);

            if (barSeries.Points.Count == 0)
            {
                lblTotalSummary.Text = "Chưa có dữ liệu để thống kê.";
                return;
            }

            double sum = 0;
            double max = double.MinValue;
            double min = double.MaxValue;
            string labelMax = "";
            string labelMin = "";

            foreach (var pt in barSeries.Points)
            {
                double v = pt.YValues[0];
                sum += v;

                if (v > max)
                {
                    max = v;
                    labelMax = pt.AxisLabel;
                }

                if (v < min)
                {
                    min = v;
                    labelMin = pt.AxisLabel;
                }
            }

            double avg = sum / barSeries.Points.Count;

            var sb = new StringBuilder();
            sb.AppendLine($"Mã nhân viên: {txtEmployeeId.Text.Trim()}");
            sb.AppendLine($"Loại thống kê: {cboStatisticType.SelectedItem}");
            sb.AppendLine($"Khoảng thời gian: {dtpFrom.Value:dd/MM/yyyy} - {dtpTo.Value:dd/MM/yyyy}");
            sb.AppendLine();
            sb.AppendLine($"Số điểm dữ liệu: {barSeries.Points.Count}");
            sb.AppendLine($"Tổng giá trị: {sum:N0}");
            sb.AppendLine($"Giá trị trung bình: {avg:N0}");
            sb.AppendLine($"Lớn nhất: {max:N0} ({labelMax})");
            sb.AppendLine($"Nhỏ nhất: {min:N0} ({labelMin})");

            lblTotalSummary.Text = sb.ToString();
        }

        // ====== DỮ LIỆU GIẢ LẬP (FAKE) ======

        private List<(string Label, double Value)> GenerateFakeSalaryData(
            int maNhanVien, DateTime from, DateTime to)
        {
            var result = new List<(string Label, double Value)>();

            // Thống kê theo tháng
            var current = new DateTime(from.Year, from.Month, 1);
            var lastMonth = new DateTime(to.Year, to.Month, 1);

            int monthIndex = 0;
            while (current <= lastMonth)
            {
                // Ví dụ: lương cơ bản theo mã NV + tăng dần theo tháng
                double baseSalary = 8000000 + (maNhanVien % 5) * 500000;
                double salary = baseSalary + monthIndex * 200000;

                result.Add(($"{current:MM/yyyy}", salary));

                current = current.AddMonths(1);
                monthIndex++;
            }

            if (result.Count == 0)
            {
                result.Add(("Không có dữ liệu", 0));
            }

            return result;
        }

        private List<(string Label, double Value)> GenerateFakeShiftData(
            int maNhanVien, DateTime from, DateTime to)
        {
            var result = new List<(string Label, double Value)>();

            // Thống kê theo tuần
            var current = from;
            int weekIndex = 1;
            while (current <= to)
            {
                var weekEnd = current.AddDays(6);
                if (weekEnd > to) weekEnd = to;

                // Ví dụ: số ca làm việc trong tuần = 5 hoặc 6
                double shifts = 5 + (maNhanVien + weekIndex) % 2;

                result.Add(($"Tuần {weekIndex}", shifts));

                current = weekEnd.AddDays(1);
                weekIndex++;
            }

            if (result.Count == 0)
            {
                result.Add(("Không có dữ liệu", 0));
            }

            return result;
        }

        private List<(string Label, double Value)> GenerateFakeEmailData(
            int maNhanVien, DateTime from, DateTime to)
        {
            var result = new List<(string Label, double Value)>();

            // Thống kê số email cảnh báo theo tuần
            var current = from;
            int weekIndex = 1;
            while (current <= to)
            {
                var weekEnd = current.AddDays(6);
                if (weekEnd > to) weekEnd = to;

                // Ví dụ: 0–3 email cảnh báo trong tuần
                double emails = (maNhanVien + weekIndex) % 4;

                result.Add(($"Tuần {weekIndex}", emails));

                current = weekEnd.AddDays(1);
                weekIndex++;
            }

            if (result.Count == 0)
            {
                result.Add(("Không có dữ liệu", 0));
            }

            return result;
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {

        }

        private void chartPie_Click(object sender, EventArgs e)
        {

        }
        private async Task<bool> CallTinhLuongRangeAsync(int maNhanVien, int nam, int tuThang, int denThang)
        {
            var reqObj = new BangLuongTinhLuongRangeRequest
            {
                MaNhanVien = maNhanVien,
                Nam = nam,
                TuThang = tuThang,
                DenThang = denThang
            };

            var json = JsonSerializer.Serialize(reqObj);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var url = $"{BASE_URL_API}api/BangLuong/tinh-range";

            // Bearer token (bắt buộc vì API có Authorize)
            if (string.IsNullOrWhiteSpace(_token))
            {
                MessageBox.Show("Chưa có token. Vui lòng đăng nhập lại.");
                return false;
            }

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);

            using (var resp = await _httpClient.PostAsync(url, content))
            {
                if (!resp.IsSuccessStatusCode)
                {
                    var msg = await resp.Content.ReadAsStringAsync();
                    MessageBox.Show($"Tính lương thất bại: {(int)resp.StatusCode}\n{msg}");
                    return false;
                }
            }

            return true;
        }
        private async Task<bool> CallTinhLuongRangeAllAsync(int nam, int tuThang, int denThang)
        {
            if (string.IsNullOrWhiteSpace(_token))
            {
                MessageBox.Show("Chưa có token. Vui lòng đăng nhập lại.");
                return false;
            }

            var reqObj = new BangLuongTinhLuongRangeAllRequest
            {
                Nam = nam,
                TuThang = tuThang,
                DenThang = denThang
            };

            var json = JsonSerializer.Serialize(reqObj);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _token);

            using (var resp = await _httpClient.PostAsync($"{BASE_URL_API}api/BangLuong/tinh-range-all", content))
            {
                if (!resp.IsSuccessStatusCode)
                {
                    var msg = await resp.Content.ReadAsStringAsync();
                    MessageBox.Show($"Tính lương ALL thất bại: {(int)resp.StatusCode}\n{msg}");
                    return false;
                }
            }

            return true;
        }

        private async void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                // Chỉ xuất Excel cho thống kê lương
                if (cboStatisticType.SelectedItem == null || cboStatisticType.SelectedItem.ToString() != "Lương theo tháng")
                {
                    MessageBox.Show("Hiện tại chỉ hỗ trợ Xuất Excel cho 'Lương theo tháng'.");
                    return;
                }

                // Mã NV bắt buộc
                string textMaNv = txtEmployeeId.Text.Trim();
                if (string.IsNullOrWhiteSpace(textMaNv) || !int.TryParse(textMaNv, out int maNhanVien))
                {
                    MessageBox.Show("Vui lòng nhập mã nhân viên hợp lệ (số).");
                    return;
                }

                DateTime from = dtpFrom.Value.Date;
                DateTime to = dtpTo.Value.Date;

                if (from > to)
                {
                    MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
                    return;
                }

                // ===========================
                // 1) TÍNH LƯƠNG TRƯỚC (đổ vào BangLuongs)
                // ===========================
                // Nếu cùng năm: gọi tinh-range 1 lần
                // Nếu khác năm: gọi tinh-range theo từng năm
                if (from.Year == to.Year)
                {
                    bool ok = await CallTinhLuongRangeAsync(maNhanVien, from.Year, from.Month, to.Month);
                    if (!ok) return;
                }
                else
                {
                    // Năm đầu: từ from.Month -> 12
                    bool ok1 = await CallTinhLuongRangeAsync(maNhanVien, from.Year, from.Month, 12);
                    if (!ok1) return;

                    // Các năm giữa (nếu có)
                    for (int y = from.Year + 1; y <= to.Year - 1; y++)
                    {
                        bool okMid = await CallTinhLuongRangeAsync(maNhanVien, y, 1, 12);
                        if (!okMid) return;
                    }

                    // Năm cuối: 1 -> to.Month
                    bool ok2 = await CallTinhLuongRangeAsync(maNhanVien, to.Year, 1, to.Month);
                    if (!ok2) return;
                }

                // ===========================
                // 2) EXPORT EXCEL
                // ===========================
                // Quy ước export:
                // - Nếu from/to cùng 1 tháng => export theo tháng đó
                // - Nếu khác tháng => export theo năm (năm của from)
                int namExport = from.Year;
                int? thangExport = null;

                bool sameMonth = (from.Year == to.Year) && (from.Month == to.Month);
                if (sameMonth) thangExport = from.Month;

                string urlExport = $"{BASE_URL_API}api/BangLuong/export?nam={namExport}&maNhanVien={maNhanVien}";
                if (thangExport.HasValue) urlExport += $"&thang={thangExport.Value}";

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);

                using (var resp = await _httpClient.GetAsync(urlExport))
                {
                    if (!resp.IsSuccessStatusCode)
                    {
                        var msg = await resp.Content.ReadAsStringAsync();

                        if ((int)resp.StatusCode == 401 || (int)resp.StatusCode == 403)
                            MessageBox.Show("Bạn không có quyền hoặc token hết hạn (401/403). Vui lòng đăng nhập lại.\n" + msg);
                        else
                            MessageBox.Show($"Xuất Excel thất bại: {(int)resp.StatusCode}\n{msg}");

                        return;
                    }

                    var bytes = await resp.Content.ReadAsByteArrayAsync();

                    using (var sfd = new SaveFileDialog
                    {
                        Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                        FileName = thangExport.HasValue
                            ? $"Luong_{namExport}_{thangExport.Value:00}_NV{maNhanVien}.xlsx"
                            : $"Luong_{namExport}_NV{maNhanVien}.xlsx"
                    })
                    {
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            File.WriteAllBytes(sfd.FileName, bytes);
                            MessageBox.Show("Xuất Excel thành công!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }

        private async void btnExportAllExcel_Click(object sender, EventArgs e)
        {
            try
            {
                // (Tuỳ bạn) chỉ cho xuất ở thống kê lương
                if (cboStatisticType.SelectedItem == null || cboStatisticType.SelectedItem.ToString() != "Lương theo tháng")
                {
                    MessageBox.Show("Chỉ hỗ trợ Xuất Excel ALL cho 'Lương theo tháng'.");
                    return;
                }

                DateTime from = dtpFrom.Value.Date;
                DateTime to = dtpTo.Value.Date;

                if (from > to)
                {
                    MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
                    return;
                }

                // 1) TÍNH LƯƠNG ALL theo khoảng tháng (đổ vào BangLuongs)
                // Nếu cùng năm: gọi 1 lần
                if (from.Year == to.Year)
                {
                    bool ok = await CallTinhLuongRangeAllAsync(from.Year, from.Month, to.Month);
                    if (!ok) return;
                }
                else
                {
                    // Năm đầu
                    bool ok1 = await CallTinhLuongRangeAllAsync(from.Year, from.Month, 12);
                    if (!ok1) return;

                    // Các năm giữa
                    for (int y = from.Year + 1; y <= to.Year - 1; y++)
                    {
                        bool okMid = await CallTinhLuongRangeAllAsync(y, 1, 12);
                        if (!okMid) return;
                    }

                    // Năm cuối
                    bool ok2 = await CallTinhLuongRangeAllAsync(to.Year, 1, to.Month);
                    if (!ok2) return;
                }

                // 2) EXPORT EXCEL ALL
                // Quy ước giống nút export của bạn:
                // - Nếu from/to cùng 1 tháng => export theo THÁNG
                // - Nếu khác tháng => export theo NĂM (năm của from)
                int namExport = from.Year;
                int? thangExport = null;

                bool sameMonth = (from.Year == to.Year) && (from.Month == to.Month);
                if (sameMonth) thangExport = from.Month;

                string urlExport = $"{BASE_URL_API}api/BangLuong/export?nam={namExport}";
                if (thangExport.HasValue) urlExport += $"&thang={thangExport.Value}";
                // ✅ Không truyền maNhanVien => ALL nhân viên

                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _token);

                using (var resp = await _httpClient.GetAsync(urlExport))
                {
                    if (!resp.IsSuccessStatusCode)
                    {
                        var msg = await resp.Content.ReadAsStringAsync();
                        MessageBox.Show($"Xuất Excel ALL thất bại: {(int)resp.StatusCode}\n{msg}");
                        return;
                    }

                    var bytes = await resp.Content.ReadAsByteArrayAsync();

                    using (var sfd = new SaveFileDialog
                    {
                        Filter = "Excel Workbook (*.xlsx)|*.xlsx",
                        FileName = thangExport.HasValue
                            ? $"Luong_ALL_{namExport}_{thangExport.Value:00}.xlsx"
                            : $"Luong_ALL_{namExport}.xlsx"
                    })
                    {
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            File.WriteAllBytes(sfd.FileName, bytes);
                            MessageBox.Show("Xuất Excel (Tất cả NV) thành công!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel ALL: " + ex.Message);
            }
        }

    }

    // Add this class definition at the end of the file or in a separate file if you prefer
    public class BangLuongTinhLuongRangeRequest
    {
        public int MaNhanVien { get; set; }
        public int Nam { get; set; }
        public int TuThang { get; set; }
        public int DenThang { get; set; }
    }

    // Add this class definition at the end of the file or in a separate file if you prefer
    public class BangLuongTinhLuongRangeAllRequest
    {
        public int Nam { get; set; }
        public int TuThang { get; set; }
        public int DenThang { get; set; }
    }
}