using System;
using System.Net;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections.Generic;

namespace ClientStaffManager
{
    public partial class Staff : Form
    {
        // HttpClient dùng để gọi API
        private readonly HttpClient _httpClient;

        // Danh sách nhân viên đang hiển thị trên lưới
        private readonly BindingList<NhanVienViewModel> _dsNhanVien = new BindingList<NhanVienViewModel>();

        // Nhân viên đang được chọn để sửa / xóa
        private NhanVienViewModel _nhanVienDangChon = null;

        // Danh sách phòng ban / vai trò để bind cho ComboBox
        private List<PhongBanApiModel> _dsPhongBan = new List<PhongBanApiModel>();
        private List<VaiTroApiModel> _dsVaiTro = new List<VaiTroApiModel>();

        public Staff()
        {
            InitializeComponent();

            // Dùng chung BaseApiUrl đã set trong Login.cs
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(GlobalState.BaseApiUrl)
            };

            // ========== RÀNG BUỘC NHẬP SỐ + GIỚI HẠN KÝ TỰ ==========
            // Mã nhân viên: chỉ số, tối đa 6 ký tự (tùy bạn chỉnh)
            txtMaNhanVien.MaxLength = 6;
            txtMaNhanVien.KeyPress += TxtChiNhapSo_KeyPress;

            // Số điện thoại: chỉ số, tối đa 10 ký tự (tùy bạn chỉnh)
            txtSoDienThoai.MaxLength = 10;
            txtSoDienThoai.KeyPress += TxtChiNhapSo_KeyPress;

            // ComboBox phòng ban / vai trò: chỉ cho chọn, không cho gõ linh tinh
            cboPhongBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // Hàm dùng chung cho TextBox chỉ được nhập số
        private void TxtChiNhapSo_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Cho phép phím điều khiển (Backspace, Delete, mũi tên…)
            if (char.IsControl(e.KeyChar))
                return;

            // Nếu không phải số thì chặn
            if (!char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        // =============== SỰ KIỆN LOAD ===============
        private async void Staff_Load(object sender, EventArgs e)
        {
            dgvNhanVien.AutoGenerateColumns = false;

            colMaNhanVien.DataPropertyName = nameof(NhanVienViewModel.MaNhanVien);
            colHoTen.DataPropertyName = nameof(NhanVienViewModel.HoTen);
            colEmail.DataPropertyName = nameof(NhanVienViewModel.Email);
            colSoDienThoai.DataPropertyName = nameof(NhanVienViewModel.SoDienThoai);
            colPhongBan.DataPropertyName = nameof(NhanVienViewModel.PhongBan);
            colVaiTro.DataPropertyName = nameof(NhanVienViewModel.VaiTro);
            colLuongCoBan.DataPropertyName = nameof(NhanVienViewModel.LuongCoBan);

            dgvNhanVien.DataSource = _dsNhanVien;

            // ====== GỌI API LẤY DỮ LIỆU PHÒNG BAN / VAI TRÒ / NHÂN VIÊN ======
            await LoadPhongBanFromApiAsync();
            await LoadVaiTroFromApiAsync();
            await LoadNhanVienFromApiAsync();
        }

        // Helper: gắn token vào Authorization header
        private bool TrySetAuthHeader()
        {
            string token = GlobalState.AccessToken;
            if (string.IsNullOrEmpty(token))
                token = AuthSession.Token;

            if (string.IsNullOrEmpty(token))
            {
                MessageBox.Show("Chưa có token đăng nhập. Vui lòng login lại.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            return true;
        }

        // =============== LOAD PHÒNG BAN ===============
        private async Task LoadPhongBanFromApiAsync()
        {
            try
            {
                if (!TrySetAuthHeader())
                    return;

                var response = await _httpClient.GetAsync("api/PhongBan");

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    MessageBox.Show(
                        "Không được phép (401) khi tải phòng ban. Vui lòng đăng nhập lại.",
                        "Lỗi phân quyền",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    MessageBox.Show(
                        "Bạn không có quyền xem danh sách phòng ban (403).",
                        "Không có quyền truy cập",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(
                        $"Gọi API PhòngBan thất bại: {(int)response.StatusCode} {response.StatusCode}\n{body}",
                        "Lỗi API",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var ds = await response.Content.ReadFromJsonAsync<List<PhongBanApiModel>>();
                _dsPhongBan = ds ?? new List<PhongBanApiModel>();

                cboPhongBan.DataSource = _dsPhongBan;
                cboPhongBan.DisplayMember = nameof(PhongBanApiModel.TenPhongBan);
                cboPhongBan.ValueMember = nameof(PhongBanApiModel.MaPhongBan);
                cboPhongBan.SelectedIndex = -1; // chưa chọn
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải phòng ban: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =============== LOAD VAI TRÒ ===============
        private async Task LoadVaiTroFromApiAsync()
        {
            try
            {
                if (!TrySetAuthHeader())
                    return;

                var response = await _httpClient.GetAsync("api/VaiTro");

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    MessageBox.Show(
                        "Không được phép (401) khi tải vai trò. Vui lòng đăng nhập lại.",
                        "Lỗi phân quyền",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    MessageBox.Show(
                        "Bạn không có quyền xem danh sách vai trò (403).",
                        "Không có quyền truy cập",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(
                        $"Gọi API VaiTro thất bại: {(int)response.StatusCode} {response.StatusCode}\n{body}",
                        "Lỗi API",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var ds = await response.Content.ReadFromJsonAsync<List<VaiTroApiModel>>();
                _dsVaiTro = ds ?? new List<VaiTroApiModel>();

                cboVaiTro.DataSource = _dsVaiTro;
                cboVaiTro.DisplayMember = nameof(VaiTroApiModel.TenVaiTro);
                cboVaiTro.ValueMember = nameof(VaiTroApiModel.MaVaiTro);
                cboVaiTro.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải vai trò: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Gọi API GET /api/NhanVien?isActive=true
        private async Task LoadNhanVienFromApiAsync()
        {
            try
            {
                // 1. Gắn token
                if (!TrySetAuthHeader())
                    return;

                // 2. Gọi API
                var response = await _httpClient.GetAsync("api/NhanVien?isActive=true");

                // 3. Xử lý riêng theo StatusCode
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    MessageBox.Show(
                        "Không được phép (401). Token hết hạn hoặc không hợp lệ.\n" +
                        "Vui lòng đăng nhập lại.",
                        "Lỗi phân quyền",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (response.StatusCode == HttpStatusCode.Forbidden)
                {
                    MessageBox.Show(
                        "Bạn không có quyền xem danh sách nhân viên (403).\n" +
                        "Hãy đăng nhập bằng tài khoản Admin / HR có đủ quyền.",
                        "Không có quyền truy cập",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(
                        $"Gọi API thất bại: {(int)response.StatusCode} {response.StatusCode}\n{body}",
                        "Lỗi API",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 4. Đọc dữ liệu nếu thành công
                var dsApi = await response.Content.ReadFromJsonAsync<List<NhanVienApiModel>>();

                if (dsApi == null)
                {
                    MessageBox.Show("Không đọc được dữ liệu nhân viên từ API.", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _dsNhanVien.Clear();
                foreach (var nv in dsApi)
                {
                    // Tìm tên phòng ban theo MaPhongBan
                    string tenPhongBan = "";
                    var pb = _dsPhongBan.FirstOrDefault(p => p.MaPhongBan == nv.MaPhongBan);
                    if (pb != null)
                        tenPhongBan = pb.TenPhongBan;

                    // Tìm tên vai trò theo MaVaiTro
                    string tenVaiTro = "";
                    var vt = _dsVaiTro.FirstOrDefault(v => v.MaVaiTro == nv.MaVaiTro);
                    if (vt != null)
                        tenVaiTro = vt.TenVaiTro;

                    _dsNhanVien.Add(new NhanVienViewModel
                    {
                        MaNhanVien = nv.MaNhanVien,
                        HoTen = nv.HoTen,
                        Email = nv.Email,
                        SoDienThoai = nv.SoDienThoai,

                        PhongBan = tenPhongBan,
                        VaiTro = tenVaiTro,
                        MaPhongBan = nv.MaPhongBan,
                        MaVaiTro = nv.MaVaiTro,

                        LuongCoBan = nv.LuongCoBan
                    });
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gọi API: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtMaNhanVien.Clear();
            txtHoTen.Clear();
            txtEmail.Clear();
            txtSoDienThoai.Clear();
            txtLuongCoBan.Clear();
            txtSearchId.Clear();

            // Reset ComboBox
            if (cboPhongBan.DataSource != null)
                cboPhongBan.SelectedIndex = -1;
            if (cboVaiTro.DataSource != null)
                cboVaiTro.SelectedIndex = -1;

            _nhanVienDangChon = null;
            dgvNhanVien.ClearSelection();
        }

        private bool TryGetNhanVienFromForm(out NhanVienViewModel model)
        {
            model = null;

            // Mã nhân viên: số nguyên
            if (!int.TryParse(txtMaNhanVien.Text.Trim(), out int maNv))
            {
                MessageBox.Show("Mã nhân viên phải là số nguyên.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Họ tên không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Kiểm tra số điện thoại: chỉ số + độ dài
            string sdt = txtSoDienThoai.Text.Trim();
            if (string.IsNullOrWhiteSpace(sdt))
            {
                MessageBox.Show("Số điện thoại không được để trống.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!sdt.All(char.IsDigit))
            {
                MessageBox.Show("Số điện thoại chỉ được chứa chữ số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (sdt.Length < 9 || sdt.Length > 11)
            {
                MessageBox.Show("Số điện thoại phải từ 9 đến 11 chữ số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!decimal.TryParse(txtLuongCoBan.Text.Trim(), out decimal luong))
            {
                MessageBox.Show("Lương cơ bản phải là số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Lấy phòng ban / vai trò từ ComboBox
            var pb = cboPhongBan.SelectedItem as PhongBanApiModel;
            if (pb == null)
            {
                MessageBox.Show("Vui lòng chọn phòng ban.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            var vt = cboVaiTro.SelectedItem as VaiTroApiModel;
            if (vt == null)
            {
                MessageBox.Show("Vui lòng chọn vai trò.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            model = new NhanVienViewModel
            {
                MaNhanVien = maNv,
                HoTen = txtHoTen.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                SoDienThoai = sdt,
                PhongBan = pb.TenPhongBan,
                VaiTro = vt.TenVaiTro,
                MaPhongBan = pb.MaPhongBan,
                MaVaiTro = vt.MaVaiTro,
                LuongCoBan = luong
            };

            return true;
        }

        // =============== NÚT THÊM ===============
        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (!TryGetNhanVienFromForm(out var nvMoi))
                return;

            // Kiểm tra trùng ID trong list hiện tại (UI)
            if (_dsNhanVien.Any(x => x.MaNhanVien == nvMoi.MaNhanVien))
            {
                MessageBox.Show("Mã nhân viên đã tồn tại, vui lòng dùng mã khác.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TrySetAuthHeader())
                return;

            // Dùng đúng MaPhongBan / MaVaiTro từ ComboBox
            var req = new NhanVienCreateUpdateRequest
            {
                MaNhanVien = nvMoi.MaNhanVien,
                HoTen = nvMoi.HoTen,
                Email = nvMoi.Email,
                SoDienThoai = nvMoi.SoDienThoai,
                LuongCoBan = nvMoi.LuongCoBan,
                MaPhongBan = nvMoi.MaPhongBan,
                MaVaiTro = nvMoi.MaVaiTro,
                IsActive = true,
                NgayTuyenDung = DateTime.Now
            };

            var response = await _httpClient.PostAsJsonAsync("api/NhanVien", req);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Thêm nhân viên thất bại.\n{(int)response.StatusCode} {response.StatusCode}\n{body}",
                    "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Reload lại từ DB cho chắc
            await LoadNhanVienFromApiAsync();
            ClearForm();

            MessageBox.Show("Thêm nhân viên thành công (đã lưu DB).", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =============== NÚT SỬA ===============
        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (_nhanVienDangChon == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa trong danh sách.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TryGetNhanVienFromForm(out var nvForm))
                return;

            // Không cho đổi mã (ID) khác với nhân viên đang chọn
            if (nvForm.MaNhanVien != _nhanVienDangChon.MaNhanVien)
            {
                MessageBox.Show("Không được thay đổi Mã nhân viên khi sửa.\n" +
                                "Nếu muốn tạo nhân viên mới vui lòng dùng nút Thêm.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TrySetAuthHeader())
                return;

            // Dùng đúng MaPhongBan / MaVaiTro từ form
            var req = new NhanVienCreateUpdateRequest
            {
                MaNhanVien = nvForm.MaNhanVien,
                HoTen = nvForm.HoTen,
                Email = nvForm.Email,
                SoDienThoai = nvForm.SoDienThoai,
                LuongCoBan = nvForm.LuongCoBan,
                MaPhongBan = nvForm.MaPhongBan,
                MaVaiTro = nvForm.MaVaiTro,
                IsActive = true,
                NgayTuyenDung = DateTime.Now
            };

            var url = $"api/NhanVien/{req.MaNhanVien}";
            var response = await _httpClient.PutAsJsonAsync(url, req);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Cập nhật nhân viên thất bại.\n{(int)response.StatusCode} {response.StatusCode}\n{body}",
                    "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Reload lại danh sách từ DB
            await LoadNhanVienFromApiAsync();

            MessageBox.Show("Cập nhật nhân viên thành công (đã lưu DB).", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // =============== NÚT XÓA ===============
        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (_nhanVienDangChon == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa trong danh sách.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa nhân viên: {_nhanVienDangChon.HoTen} (ID={_nhanVienDangChon.MaNhanVien})?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            if (!TrySetAuthHeader())
                return;

            var url = $"api/NhanVien/{_nhanVienDangChon.MaNhanVien}";
            var response = await _httpClient.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                MessageBox.Show($"Xóa nhân viên thất bại.\n{(int)response.StatusCode} {response.StatusCode}\n{body}",
                    "Lỗi API", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // API Delete là soft delete (IsActive = false)
            await LoadNhanVienFromApiAsync();
            ClearForm();

            MessageBox.Show("Xóa nhân viên thành công (đã cập nhật DB).", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // =============== NÚT TÌM THEO ID ===============
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSearchId.Text.Trim(), out int searchId))
            {
                MessageBox.Show("ID cần tìm phải là số nguyên.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var nv = _dsNhanVien.FirstOrDefault(x => x.MaNhanVien == searchId);
            if (nv == null)
            {
                MessageBox.Show("Không tìm thấy nhân viên với ID đã nhập.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Chọn dòng tương ứng trên DataGridView
            foreach (DataGridViewRow row in dgvNhanVien.Rows)
            {
                if (row.DataBoundItem is NhanVienViewModel item && item.MaNhanVien == nv.MaNhanVien)
                {
                    row.Selected = true;
                    dgvNhanVien.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }

            FillFormFromNhanVien(nv);
            _nhanVienDangChon = nv;
        }

        private void dgvNhanVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null)
            {
                _nhanVienDangChon = null;
                return;
            }

            if (dgvNhanVien.CurrentRow.DataBoundItem is NhanVienViewModel nv)
            {
                _nhanVienDangChon = nv;
                FillFormFromNhanVien(nv);
            }
        }

        private void FillFormFromNhanVien(NhanVienViewModel nv)
        {
            txtMaNhanVien.Text = nv.MaNhanVien.ToString();
            txtHoTen.Text = nv.HoTen;
            txtEmail.Text = nv.Email;
            txtSoDienThoai.Text = nv.SoDienThoai;
            txtLuongCoBan.Text = nv.LuongCoBan.ToString("0");

            // Chọn đúng phòng ban / vai trò trên ComboBox (ưu tiên theo mã)
            if (nv.MaPhongBan != 0 && cboPhongBan.DataSource != null)
            {
                try { cboPhongBan.SelectedValue = nv.MaPhongBan; } catch { }
            }
            else if (!string.IsNullOrEmpty(nv.PhongBan))
            {
                int idx = cboPhongBan.FindStringExact(nv.PhongBan);
                if (idx >= 0) cboPhongBan.SelectedIndex = idx;
            }

            if (nv.MaVaiTro != 0 && cboVaiTro.DataSource != null)
            {
                try { cboVaiTro.SelectedValue = nv.MaVaiTro; } catch { }
            }
            else if (!string.IsNullOrEmpty(nv.VaiTro))
            {
                int idx = cboVaiTro.FindStringExact(nv.VaiTro);
                if (idx >= 0) cboVaiTro.SelectedIndex = idx;
            }
        }
    }

    public class NhanVienApiModel
    {
        public int MaNhanVien { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }

        // API trả về 2 field này
        public int MaPhongBan { get; set; }
        public int MaVaiTro { get; set; }

        public decimal LuongCoBan { get; set; }
    }


    public class PhongBanApiModel
    {
        public int MaPhongBan { get; set; }
        public string TenPhongBan { get; set; }
    }

    public class VaiTroApiModel
    {
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }
    }

    public class NhanVienViewModel
    {
        public int MaNhanVien { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }
        public string PhongBan { get; set; }
        public string VaiTro { get; set; }

        // Thêm mã phòng ban / vai trò để làm việc với ComboBox & API
        public int MaPhongBan { get; set; }
        public int MaVaiTro { get; set; }

        public decimal LuongCoBan { get; set; }
    }

    // Request gửi lên API khi thêm / sửa
    public class NhanVienCreateUpdateRequest
    {
        public int MaNhanVien { get; set; }
        public string HoTen { get; set; }
        public string Email { get; set; }
        public string SoDienThoai { get; set; }

        public int MaPhongBan { get; set; }
        public int MaVaiTro { get; set; }
        public int? MaTrangThai { get; set; }

        public DateTime NgayTuyenDung { get; set; }
        public DateTime? NgayNghiViec { get; set; }

        public decimal LuongCoBan { get; set; }
        public bool IsActive { get; set; }
    }
}

