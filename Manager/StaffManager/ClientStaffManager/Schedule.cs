using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClientStaffManager
{
    public partial class Schedule : Form
    {
        // ====== CHỈNH LẠI URL NÀY CHO GIỐNG Login.cs ======
        private const string BASE_URL_API = "http://localhost:5095/";

        private static readonly HttpClient _httpClient;

        // Bộ nhớ cache trên client
        private List<NhanVienItem> _nhanViens = new List<NhanVienItem>();
        private List<CaLamViecItem> _caLamViecs = new List<CaLamViecItem>();
        private List<LichLamViecItem> _lichLamViecs = new List<LichLamViecItem>();

        // ====== DTO map với API ======
        private class NhanVienItem
        {
            public int MaNhanVien { get; set; }
            public string HoTen { get; set; }
        }

        private class CaLamViecItem
        {
            public int MaCa { get; set; }
            public string TenCa { get; set; }
            public TimeSpan GioBatDau { get; set; }
            public TimeSpan GioKetThuc { get; set; }
        }

        private class LichLamViecItem
        {
            public int MaNhanVien { get; set; }
            public string HoTen { get; set; }          // thêm
            public DateTime NgayLamViec { get; set; }
            public int MaCa { get; set; }
            public string TenCa { get; set; }          // thêm
            public string GhiChu { get; set; }
        }



        // Khởi tạo HttpClient 1 lần cho cả form
        static Schedule()
        {
            var handler = new HttpClientHandler();

            // DEV LOCAL: bỏ kiểm tra SSL cho https://localhost
            handler.ServerCertificateCustomValidationCallback =
                (message, cert, chain, errors) => true;

            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(BASE_URL_API)
            };
        }

        public Schedule()
        {
            InitializeComponent();
            this.Load += Schedule_Load;
        }

        // ========== EVENT LOAD FORM ==========
        private async void Schedule_Load(object sender, EventArgs e)
        {
            try
            {
                ApplyAuthHeader();
                InitDataGridView();
                InitDateRange();
                await LoadCaLamViecAsync();
                await LoadNhanVienAsync();
                await LoadScheduleAsync();
            }
            catch (Exception ex)
            {
                SetStatus($"Lỗi khi tải dữ liệu: {ex.Message}");
            }
        }

        // Gắn header Authorization: Bearer <token>
        private void ApplyAuthHeader()
        {
            if (!string.IsNullOrEmpty(AuthSession.Token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", AuthSession.Token);
            }
        }

        // Cấu hình DataGridView
        private void InitDataGridView()
        {
            dgvSchedule.AutoGenerateColumns = false;
            dgvSchedule.Columns.Clear();
            dgvSchedule.AllowUserToAddRows = false;
            dgvSchedule.MultiSelect = false;
            dgvSchedule.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvSchedule.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Ngay",
                HeaderText = "Ngày",
                Width = 90
            });
            dgvSchedule.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Thu",
                HeaderText = "Thứ",
                Width = 100
            });
            dgvSchedule.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NhanVien",
                HeaderText = "Nhân viên",
                Width = 180
            });
            dgvSchedule.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Ca",
                HeaderText = "Ca làm việc",
                Width = 150
            });
            dgvSchedule.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "GioLam",
                HeaderText = "Giờ làm",
                Width = 150
            });
            dgvSchedule.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "GhiChu",
                HeaderText = "Ghi chú",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
        }

        // Khởi tạo khoảng ngày = tuần hiện tại
        private void InitDateRange()
        {
            var today = DateTime.Today;
            // Tính thứ 2 của tuần chứa today
            int diff = (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;
            var monday = today.AddDays(-1 * diff);
            var sunday = monday.AddDays(6);

            dtpFrom.Value = monday;
            dtpTo.Value = sunday;
            UpdateDateRangeLabel();
        }

        // Label hiển thị khoảng ngày
        private void UpdateDateRangeLabel()
        {
            lblDateRange.Text = $"{dtpFrom.Value:dd/MM/yyyy} - {dtpTo.Value:dd/MM/yyyy}";
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            UpdateDateRangeLabel();
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            UpdateDateRangeLabel();
        }

        private async void btnToday_Click(object sender, EventArgs e)
        {
            InitDateRange();
            await LoadScheduleAsync();
        }

        private async void btnLoad_Click(object sender, EventArgs e)
        {
            await LoadScheduleAsync();
        }

        // ========== CALL API ==========

        // Lấy danh sách ca làm việc (api/CaLamViec)
        private async Task LoadCaLamViecAsync()
        {
            var resp = await _httpClient.GetAsync("api/CaLamViec");
            if (!resp.IsSuccessStatusCode)
            {
                SetStatus($"Không tải được danh sách ca làm việc. ({(int)resp.StatusCode})");
                return;
            }

            var json = await resp.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _caLamViecs = JsonSerializer.Deserialize<List<CaLamViecItem>>(json, options)
                          ?? new List<CaLamViecItem>();
        }

        // Lấy danh sách nhân viên active (api/NhanVien?isActive=true)
        private async Task LoadNhanVienAsync()
        {
            var resp = await _httpClient.GetAsync("api/NhanVien?isActive=true");
            if (!resp.IsSuccessStatusCode)
            {
                SetStatus($"Không tải được danh sách nhân viên. ({(int)resp.StatusCode})");
                return;
            }

            var json = await resp.Content.ReadAsStringAsync();
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            _nhanViens = JsonSerializer.Deserialize<List<NhanVienItem>>(json, options)
                         ?? new List<NhanVienItem>();

            // Thêm dòng "Tất cả"
            var dataSource = new List<NhanVienItem>
            {
                new NhanVienItem { MaNhanVien = 0, HoTen = "-- Tất cả nhân viên --" }
            };
            dataSource.AddRange(_nhanViens);

            cboNhanVien.DataSource = dataSource;
            cboNhanVien.DisplayMember = "HoTen";
            cboNhanVien.ValueMember = "MaNhanVien";
        }

        // Lấy lịch làm việc theo khoảng ngày (api/LichLamViec?from=&to=)
        // Lấy lịch làm việc theo khoảng ngày (api/LichLamViec?from=&to=)
        private async Task LoadScheduleAsync()
        {
            try
            {
                SetStatus("Đang tải lịch làm việc...");

                // 1. Gọi API lấy lịch làm việc theo khoảng ngày
                var from = dtpFrom.Value.Date.ToString("yyyy-MM-dd");
                var to = dtpTo.Value.Date.ToString("yyyy-MM-dd");

                // Nếu muốn lấy TẤT CẢ, có thể dùng: var url = "api/LichLamViec";
                var url = $"api/LichLamViec?from={from}&to={to}";

                var resp = await _httpClient.GetAsync(url);
                if (!resp.IsSuccessStatusCode)
                {
                    SetStatus($"Không tải được lịch làm việc. ({(int)resp.StatusCode})");
                    dgvSchedule.DataSource = null;
                    return;
                }

                var json = await resp.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                _lichLamViecs = JsonSerializer.Deserialize<List<LichLamViecItem>>(json, options)
                                ?? new List<LichLamViecItem>();

                // 2. Lọc theo nhân viên được chọn trên combobox
                int selectedMaNv = 0;
                if (cboNhanVien.SelectedValue != null)
                    int.TryParse(cboNhanVien.SelectedValue.ToString(), out selectedMaNv);

                // 3. Dictionary ca để lấy giờ làm
                var caDict = new Dictionary<int, CaLamViecItem>();
                foreach (var ca in _caLamViecs)
                    caDict[ca.MaCa] = ca;

                // 4. Chuẩn bị dữ liệu bind lên DataGridView
                var culture = new CultureInfo("vi-VN");
                var viewData = new List<object>();

                foreach (var item in _lichLamViecs)
                {
                    // Lọc theo nhân viên (0 = tất cả)
                    if (selectedMaNv != 0 && item.MaNhanVien != selectedMaNv)
                        continue;

                    caDict.TryGetValue(item.MaCa, out var ca);

                    string thu = item.NgayLamViec.ToString("dddd", culture);
                    if (!string.IsNullOrEmpty(thu))
                        thu = char.ToUpper(thu[0]) + thu.Substring(1);

                    // Ưu tiên dùng TenCa từ DTO, nếu null thì lấy từ bảng Ca hoặc fallback
                    string caText =
                        !string.IsNullOrWhiteSpace(item.TenCa) ? item.TenCa :
                        ca != null ? ca.TenCa :
                        $"Ca {item.MaCa}";

                    string gioLam = ca != null
                        ? $"{ca.GioBatDau:hh\\:mm} - {ca.GioKetThuc:hh\\:mm}"
                        : "";

                    viewData.Add(new
                    {
                        Ngay = item.NgayLamViec.ToString("dd/MM/yyyy"),
                        Thu = thu,
                        NhanVien = item.HoTen,   // lấy trực tiếp từ DTO API
                        Ca = caText,
                        GioLam = gioLam,
                        GhiChu = item.GhiChu
                    });
                }

                dgvSchedule.DataSource = viewData;
                SetStatus($"Đã tải {viewData.Count} dòng lịch làm việc.");
            }
            catch (Exception ex)
            {
                SetStatus($"Lỗi khi tải lịch làm việc: {ex.Message}");
                dgvSchedule.DataSource = null;
            }
        }


        private void SetStatus(string text)
        {
            lblStatus.Text = text;
        }
    }
}
