using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClientStaffManager
{
    public partial class Gmail : Form
    {
        // CHỈNH LẠI GIỐNG BASE URL Ở FORM LOGIN CỦA BẠN
        private const string BASE_URL_API = "http://localhost:5095/";

        // HttpClient dùng để gọi API
        private readonly HttpClient _httpClient;

        // Bộ nhớ tạm cho danh sách nhân viên
        private List<NhanVienItem> _dsNhanVien = new List<NhanVienItem>();

        // Bộ nhớ tạm cho danh sách email
        private List<EmailItem> _dsEmail = new List<EmailItem>();

        // ==== DTO ánh xạ với API ====
        private class NhanVienItem
        {
            public int MaNhanVien { get; set; }
            public string HoTen { get; set; } = "";
            public string Email { get; set; } = "";

            public string Display => $"{MaNhanVien:D4} - {HoTen}";
        }

        private class EmailItem
        {
            public int MaEmail { get; set; }
            public int? MaNhanVien { get; set; }
            public string EmailNhan { get; set; }
            public string TieuDe { get; set; }
            public string NoiDung { get; set; }
            public DateTime ThoiDiemGui { get; set; }
        }

        // Request gửi email (giống GuiEmailRequest trong EmailController)
        private class GuiEmailRequest
        {
            public int? MaNhanVien { get; set; }
            public string EmailNhan { get; set; }
            public string TieuDe { get; set; }
            public string NoiDung { get; set; }
            public bool IsHtml { get; set; }
        }

        public Gmail()
        {
            InitializeComponent();

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(BASE_URL_API)
            };

            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            // ==== DÙNG AuthSession.Token CỦA BẠN ====
            if (AuthSession.IsLoggedIn && !string.IsNullOrEmpty(AuthSession.Token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", AuthSession.Token);
            }

            dgvEmails.AutoGenerateColumns = true;
        }

        private async void Gmail_Load(object sender, EventArgs e)
        {
            // Nếu chưa login thì không cho dùng
            if (!AuthSession.IsLoggedIn)
            {
                MessageBox.Show("Bạn chưa đăng nhập hoặc phiên làm việc đã hết hạn.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            await LoadNhanVienAsync();
            await LoadEmailsAsync();
        }
        private string BuildFormattedBody(string rawBody, bool isHtml)
        {
            string body = rawBody ?? string.Empty;

            if (!isHtml)
            {
                return body;
            }

            string encoded = System.Net.WebUtility.HtmlEncode(body);
            encoded = encoded.Replace("\r\n", "<br/>").Replace("\n", "<br/>");

            return $"<div style='text-align:right; white-space:pre-line'>{encoded}</div>";
        }

        // Template don xin nghi viec
        private void ApplyTemplateResignation()
        {
            if (!(cboNhanVien.SelectedItem is NhanVienItem nv))
            {
                MessageBox.Show("Vui lòng chọn nhân viên trước khi dùng mẫu đơn nghỉ việc.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNhanVien.Focus();
                return;
            }

            var lastWorkingDay = DateTime.Today.AddDays(30);

            string subject = $"[Thông báo] Xác nhận đơn xin nghỉ việc - {nv.HoTen}";

            string body =
                $@"Kính gửi anh/chị {nv.HoTen},

                Phòng Nhân sự xin xác nhận đã tiếp nhận và xem xét đơn xin nghỉ việc của anh/chị.

                - Mã nhân viên: {nv.MaNhanVien:D4}
                - Ngày làm việc cuối cùng dự kiến: {lastWorkingDay:dd/MM/yyyy}

                Đề nghị anh/chị bàn giao đầy đủ công việc, tài sản và các hồ sơ liên quan trước ngày làm việc cuối cùng.

                Nếu có bất kỳ thắc mắc nào, anh/chị vui lòng liên hệ Phòng Nhân sự để được hỗ trợ.

                Trân trọng,

                [Phòng Nhân sự]
                [Tên công ty]";

            txtSubject.Text = subject;
            txtBody.Text = body;
        }

        // ================== TEMPLATE: THÔNG BÁO THĂNG CHỨC ==================
        private void ApplyTemplatePromotion()
        {
            if (!(cboNhanVien.SelectedItem is NhanVienItem nv))
            {
                MessageBox.Show("Vui lòng chọn nhân viên trước khi dùng mẫu thăng chức.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNhanVien.Focus();
                return;
            }

            var effectiveDate = DateTime.Today.AddDays(7);

            string subject = $"[Thông báo] Quyết định thăng chức - {nv.HoTen}";

            string body =
                $@"Kính gửi anh/chị {nv.HoTen},

                Ban lãnh đạo và Phòng Nhân sự xin chúc mừng anh/chị đã được xem xét và quyết định thăng chức.

                - Mã nhân viên: {nv.MaNhanVien:D4}
                - Chức vụ mới: [Ghi rõ chức vụ mới]
                - Thời gian hiệu lực dự kiến: {effectiveDate:dd/MM/yyyy}

                Đề nghị anh/chị phối hợp với quản lý trực tiếp và Phòng Nhân sự để hoàn tất các thủ tục liên quan,
                đồng thời tiếp nhận bàn giao công việc mới.

                Chúc anh/chị sẽ hoàn thành tốt nhiệm vụ trong cương vị mới.

                Trân trọng,

                [Ban lãnh đạo & Phòng Nhân sự]
                [Tên công ty]";

            txtSubject.Text = subject;
            txtBody.Text = body;
        }

        // Load nhan vien
        private async Task LoadNhanVienAsync()
        {
            try
            {
                lblStatus.Text = "Đang tải danh sách nhân viên...";

                // API: Get api/NhanVien?isActive
                string url = "api/NhanVien?isActive=true";

                var resp = await _httpClient.GetAsync(url);
                if (!resp.IsSuccessStatusCode)
                {
                    MessageBox.Show("Lỗi tải nhân viên: " + (int)resp.StatusCode + " - " + resp.StatusCode,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblStatus.Text = "Không tải được danh sách nhân viên.";
                    return;
                }

                var json = await resp.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var list = JsonSerializer.Deserialize<List<NhanVienItem>>(json, options);
                _dsNhanVien = list ?? new List<NhanVienItem>();

                cboNhanVien.DataSource = null;
                cboNhanVien.DisplayMember = "Display";
                cboNhanVien.ValueMember = "MaNhanVien";
                cboNhanVien.DataSource = _dsNhanVien;

                lblStatus.Text = $"Đã tải {_dsNhanVien.Count} nhân viên.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu nhân viên: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi tải nhân viên.";
            }
        }

        // Load lich su email da gui
        private async Task LoadEmailsAsync(int? maNhanVien = null)
        {
            try
            {
                lblStatus.Text = "Đang tải lịch sử email...";

                string url = "api/Email";
                if (maNhanVien.HasValue)
                {
                    url += $"?maNhanVien={maNhanVien.Value}";
                }

                var resp = await _httpClient.GetAsync(url);
                if (!resp.IsSuccessStatusCode)
                {
                    MessageBox.Show("Lỗi tải lịch sử email: " + (int)resp.StatusCode + " - " + resp.StatusCode,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblStatus.Text = "Không tải được lịch sử email.";
                    return;
                }

                var json = await resp.Content.ReadAsStringAsync();

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                var list = JsonSerializer.Deserialize<List<EmailItem>>(json, options);
                _dsEmail = list ?? new List<EmailItem>();

                dgvEmails.DataSource = null;
                dgvEmails.DataSource = _dsEmail;

                lblStatus.Text = $"Đã tải {_dsEmail.Count} email.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải lịch sử email: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi tải lịch sử email.";
            }
        }

        // Load va refresh button trong giao dien

        private async void btnReloadNhanVien_Click(object sender, EventArgs e)
        {
            await LoadNhanVienAsync();
        }

        private async void btnRefreshEmails_Click(object sender, EventArgs e)
        {
            int? maNv = null;
            if (chkLocTheoNhanVien.Checked && cboNhanVien.SelectedItem is NhanVienItem nv)
            {
                maNv = nv.MaNhanVien;
            }

            await LoadEmailsAsync(maNv);
        }

        private void cboNhanVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedItem is NhanVienItem nv)
            {
                txtToEmail.Text = nv.Email;
            }
        }

        // Gui email cho 1 nguoi
        private async void btnSend_Click(object sender, EventArgs e)
        {
            string emailNhan = txtToEmail.Text.Trim();
            string tieuDe = txtSubject.Text.Trim();
            string noiDung = txtBody.Text.Trim();

            if (string.IsNullOrWhiteSpace(emailNhan))
            {
                MessageBox.Show("Vui lòng nhập Email nhận.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtToEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(tieuDe))
            {
                MessageBox.Show("Vui lòng nhập Tiêu đề.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubject.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(noiDung))
            {
                var confirmEmpty = MessageBox.Show(
                    "Nội dung đang trống, bạn có chắc muốn gửi?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmEmpty == DialogResult.No) return;
            }

            int? maNv = null;
            if (cboNhanVien.SelectedItem is NhanVienItem nvSel)
            {
                maNv = nvSel.MaNhanVien;
            }

            string formattedBody = BuildFormattedBody(noiDung, chkIsHtml.Checked);

            var req = new GuiEmailRequest
            {
                MaNhanVien = maNv,
                EmailNhan = emailNhan,
                TieuDe = tieuDe,
                NoiDung = formattedBody,
                IsHtml = chkIsHtml.Checked
            };

            try
            {
                lblStatus.Text = "Đang gửi email...";

                var json = JsonSerializer.Serialize(req);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var resp = await _httpClient.PostAsync("api/Email/gui", content);
                if (!resp.IsSuccessStatusCode)
                {
                    var body = await resp.Content.ReadAsStringAsync();
                    MessageBox.Show("Gửi email thất bại: " + (int)resp.StatusCode + " - " + resp.StatusCode +
                                    "\n" + body,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    lblStatus.Text = "Gửi email thất bại.";
                    return;
                }

                MessageBox.Show("Gửi email thành công!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                lblStatus.Text = "Đã gửi email.";
                await LoadEmailsAsync(maNv);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi email: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi gửi email.";
            }
        }

        // Button gui email cho all nhan vien
        private async void btnSendAll_Click(object sender, EventArgs e)
        {
            string tieuDe = txtSubject.Text.Trim();
            string noiDung = txtBody.Text.Trim();

            if (string.IsNullOrWhiteSpace(tieuDe))
            {
                MessageBox.Show("Vui lòng nhập Tiêu đề trước khi gửi cho tất cả.",
                    "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSubject.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(noiDung))
            {
                var confirmEmpty = MessageBox.Show(
                    "Nội dung đang trống, bạn có chắc vẫn muốn gửi cho tất cả nhân viên?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirmEmpty == DialogResult.No) return;
            }

            if (_dsNhanVien == null || _dsNhanVien.Count == 0)
            {
                MessageBox.Show("Danh sách nhân viên đang trống. Vui lòng tải lại nhân viên.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var dsCoEmail = _dsNhanVien.FindAll(nv => !string.IsNullOrWhiteSpace(nv.Email));
            if (dsCoEmail.Count == 0)
            {
                MessageBox.Show("Không có nhân viên nào có email để gửi.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirmAll = MessageBox.Show(
                $"Bạn có chắc chắn muốn gửi email này cho TẤT CẢ {dsCoEmail.Count} nhân viên có email?",
                "Xác nhận gửi cho tất cả",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmAll != DialogResult.Yes)
            {
                return;
            }

            int success = 0;
            int fail = 0;

            btnSendAll.Enabled = false;
            btnSend.Enabled = false;
            lblStatus.Text = "Đang gửi email cho tất cả nhân viên...";

            string formattedBody = BuildFormattedBody(noiDung, chkIsHtml.Checked);

            try
            {
                foreach (var nv in dsCoEmail)
                {
                    var req = new GuiEmailRequest
                    {
                        MaNhanVien = nv.MaNhanVien,
                        EmailNhan = nv.Email,
                        TieuDe = tieuDe,
                        NoiDung = formattedBody,
                        IsHtml = chkIsHtml.Checked
                    };

                    try
                    {
                        var json = JsonSerializer.Serialize(req);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");

                        var resp = await _httpClient.PostAsync("api/Email/gui", content);
                        if (resp.IsSuccessStatusCode)
                        {
                            success++;
                        }
                        else
                        {
                            fail++;
                        }
                    }
                    catch
                    {
                        fail++;
                    }
                }

                lblStatus.Text = $"Đã gửi xong. Thành công: {success}, thất bại: {fail}.";
                MessageBox.Show(
                    $"Đã gửi xong.\nThành công: {success}\nThất bại: {fail}",
                    "Kết quả gửi email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                await LoadEmailsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi email cho tất cả: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Lỗi gửi email cho tất cả.";
            }
            finally
            {
                btnSendAll.Enabled = true;
                btnSend.Enabled = true;
            }
        }

        // Button template sa thai
        private void btnTemplateResign_Click(object sender, EventArgs e)
        {
            ApplyTemplateResignation();
        }

        private void btnTemplatePromotion_Click(object sender, EventArgs e)
        {
            ApplyTemplatePromotion();
        }

        // Clear form

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtToEmail.Clear();
            txtSubject.Clear();
            txtBody.Clear();
            chkIsHtml.Checked = false;
            lblStatus.Text = "Đã xóa nội dung.";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
