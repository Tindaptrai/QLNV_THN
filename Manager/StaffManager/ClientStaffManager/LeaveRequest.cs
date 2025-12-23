using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json; // dùng PostAsJsonAsync
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClientStaffManager
{
    public partial class LeaveRequest : Form
    {
        // ==== CẤU HÌNH API ====
        private const string BASE_URL_API = "http://localhost:5095/";

        private readonly HttpClient _httpClient;

        // DTO map với API Đơn nghỉ phép (dùng để hiển thị danh sách)
        private class DonNghiPhepItem
        {
            public int MaDon { get; set; }
            public int MaNhanVien { get; set; }
            public DateTime NgayBatDau { get; set; }
            public DateTime NgayKetThuc { get; set; }
            public string LyDo { get; set; }
            public string TrangThai { get; set; }
            public DateTime NgayTao { get; set; }
        }

        // DTO dùng để gửi request tạo đơn nghỉ phép
        private class DonNghiPhepCreateRequest
        {
            public int MaDon { get; set; }            // API sẽ bỏ qua nếu là identity
            public int MaNhanVien { get; set; }
            public DateTime NgayBatDau { get; set; }
            public DateTime NgayKetThuc { get; set; }
            public string LyDo { get; set; }
            public string TrangThai { get; set; }
            public DateTime NgayTao { get; set; }
            public int? AdminDuyetId { get; set; }
        }

        public LeaveRequest()
        {
            InitializeComponent();

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(BASE_URL_API)
            };
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            this.Load += LeaveRequest_Load;

            // =======================
            // GIỚI HẠN NHẬP LIỆU
            // =======================

            // Mã nhân viên: chỉ nhập số, tối đa 8 ký tự
            txtMaNhanVien.MaxLength = 8;
            txtMaNhanVien.KeyPress += txtMaNhanVien_KeyPress;

            // Lý do: tối đa 200 ký tự, không cho nhập số
            txtLyDo.MaxLength = 200;
            txtLyDo.KeyPress += txtLyDo_KeyPress;
        }

        private async void LeaveRequest_Load(object sender, EventArgs e)
        {
            // Cấu hình DataGridView
            dgvDonNghi.AutoGenerateColumns = true;
            dgvDonNghi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ✅ Mở form là load tất cả đơn (không cần nhập mã NV)
            await LoadDonNghiAsync(null);
        }

        // ================================
        // HÀM DÙNG CHUNG: LOAD ĐƠN (ALL hoặc theo NV)
        // ================================
        private async Task LoadDonNghiAsync(int? maNhanVien)
        {
            if (!AuthSession.IsLoggedIn)
            {
                MessageBox.Show("Bạn chưa đăng nhập hoặc phiên đăng nhập đã hết hạn.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", AuthSession.Token);

                // Nếu maNhanVien = null => lấy ALL
                string url = "api/DonNghiPheps";
                if (maNhanVien.HasValue)
                    url += $"?maNhanVien={maNhanVien.Value}";

                btnTaiDon.Enabled = false;
                btnTaiDon.Text = "Đang tải...";

                HttpResponseMessage response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                {
                    var status = (int)response.StatusCode;
                    string body = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        $"Lỗi khi tải danh sách đơn nghỉ phép (HTTP {status}).\n\n{body}",
                        "Lỗi API",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                string json = await response.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var list = JsonSerializer.Deserialize<List<DonNghiPhepItem>>(json, options)
                           ?? new List<DonNghiPhepItem>();

                dgvDonNghi.DataSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi gửi yêu cầu tới API Đơn nghỉ phép:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnTaiDon.Enabled = true;
                btnTaiDon.Text = "Tải đơn";
            }
        }

        // ================================
        // Nút "Tải đơn"
        // - Nếu txtMaNhanVien rỗng => tải ALL
        // - Nếu có mã => tải theo mã NV đó
        // ================================
        private async void btnTaiDon_Click(object sender, EventArgs e)
        {
            string text = txtMaNhanVien.Text.Trim();

            // ✅ Không nhập gì => load tất cả
            if (string.IsNullOrWhiteSpace(text))
            {
                await LoadDonNghiAsync(null);
                return;
            }

            // ✅ Có nhập => phải là số => load theo NV
            if (!int.TryParse(text, out int maNhanVien))
            {
                MessageBox.Show("Mã nhân viên không hợp lệ. Vui lòng nhập số nguyên.",
                    "Lỗi nhập liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtMaNhanVien.Focus();
                return;
            }

            await LoadDonNghiAsync(maNhanVien);
        }

        // ================================
        // Nút "Tạo đơn" -> POST /api/DonNghiPheps
        // ================================
        private async void btnTaoDon_Click(object sender, EventArgs e)
        {
            if (!AuthSession.IsLoggedIn)
            {
                MessageBox.Show("Bạn chưa đăng nhập hoặc phiên đăng nhập đã hết hạn.",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // Ở chức năng tạo đơn: bắt buộc nhập mã NV
            if (!int.TryParse(txtMaNhanVien.Text.Trim(), out int maNhanVien))
            {
                MessageBox.Show("Mã nhân viên không hợp lệ. Vui lòng nhập số nguyên.",
                    "Lỗi nhập liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtMaNhanVien.Focus();
                return;
            }

            DateTime ngayBatDau = dtpNgayBatDau.Value.Date;
            DateTime ngayKetThuc = dtpNgayKetThuc.Value.Date;

            if (ngayBatDau > ngayKetThuc)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.",
                    "Lỗi nhập liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            string lyDo = txtLyDo.Text.Trim();
            if (string.IsNullOrWhiteSpace(lyDo))
            {
                MessageBox.Show("Vui lòng nhập lý do nghỉ.",
                    "Lỗi nhập liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtLyDo.Focus();
                return;
            }

            var req = new DonNghiPhepCreateRequest
            {
                MaDon = 0,
                MaNhanVien = maNhanVien,
                NgayBatDau = ngayBatDau,
                NgayKetThuc = ngayKetThuc,
                LyDo = lyDo,
                TrangThai = "Chờ duyệt",
                NgayTao = DateTime.Now,
                AdminDuyetId = null
            };

            try
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", AuthSession.Token);

                btnTaoDon.Enabled = false;
                btnTaoDon.Text = "Đang gửi...";

                HttpResponseMessage response =
                    await _httpClient.PostAsJsonAsync("api/DonNghiPheps", req);

                if (!response.IsSuccessStatusCode)
                {
                    var status = (int)response.StatusCode;
                    string body = await response.Content.ReadAsStringAsync();

                    MessageBox.Show(
                        $"Gửi đơn nghỉ phép thất bại (HTTP {status}).\n" +
                        $"Lý do: {response.ReasonPhrase}\n\n" +
                        $"Chi tiết server trả về:\n{body}",
                        "Lỗi API",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Tạo đơn nghỉ phép thành công!",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // ✅ Tạo xong thì tải lại:
                // Nếu đang có mã NV -> load theo NV đó
                // Nếu trống -> load ALL
                string text = txtMaNhanVien.Text.Trim();
                if (int.TryParse(text, out int id))
                    await LoadDonNghiAsync(id);
                else
                    await LoadDonNghiAsync(null);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi khi gửi yêu cầu tới API Đơn nghỉ phép:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnTaoDon.Enabled = true;
                btnTaoDon.Text = "Tạo đơn";
            }
        }

        // ================================
        // GIỚI HẠN INPUT - EVENT HANDLERS
        // ================================

        // Chỉ cho txtMaNhanVien nhập số
        private void txtMaNhanVien_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (!char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        // Chặn không cho txtLyDo nhập số
        private void txtLyDo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
                return;

            if (char.IsLetter(e.KeyChar) || char.IsWhiteSpace(e.KeyChar) || char.IsPunctuation(e.KeyChar))
                return;

            e.Handled = true;
        }
    }
}
