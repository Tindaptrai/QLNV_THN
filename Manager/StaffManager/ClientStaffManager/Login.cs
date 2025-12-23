using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace ClientStaffManager
{
    public partial class Login : Form
    {
        private const string BASE_URL_API = "http://localhost:5095/";

        private static readonly HttpClient _httpClient;

        // Khoi tao http client
        static Login()
        {
            var handler = new HttpClientHandler();

            // Bo qua check SSL
            handler.ServerCertificateCustomValidationCallback =
                (message, cert, chain, errors) => true;

            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(BASE_URL_API)
            };

            GlobalState.BaseApiUrl = BASE_URL_API;
        }

        // Data -> API
        private class LoginRequestDto
        {
            public string Username { get; set; }
            public string Password { get; set; }
        }

        // API -> Data
        private class LoginResponseDto
        {
            public string Token { get; set; }
            public string Username { get; set; }
            public DateTime ExpiresAt { get; set; }
        }

        public Login()
        {
            InitializeComponent();

            this.btnClickLogin.Click += btnClickLogin_Click;

            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Đăng nhập";
            this.AcceptButton = this.btnClickLogin;
        }

        private async void btnClickLogin_Click(object sender, EventArgs e)
        {
            var username = txtUsernam.Text.Trim();
            var password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnClickLogin.Enabled = false;
            btnClickLogin.Text = "...";

            try
            {
                var requestObj = new LoginRequestDto
                {
                    Username = username,
                    Password = password
                };

                var json = JsonSerializer.Serialize(requestObj);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // API: POST /api/Auth/login
                var response = await _httpClient.PostAsync("api/Auth/login", content);

                if (response.IsSuccessStatusCode)
                {
                    var respJson = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var loginResp = JsonSerializer.Deserialize<LoginResponseDto>(respJson, options);

                    if (loginResp == null || string.IsNullOrEmpty(loginResp.Token))
                    {
                        MessageBox.Show("Không đọc được dữ liệu trả về từ server.",
                            "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    AuthSession.Token = loginResp.Token;
                    AuthSession.Username = loginResp.Username;
                    AuthSession.ExpiresAt = loginResp.ExpiresAt;

                    GlobalState.AccessToken = loginResp.Token;

                    this.Hide();
                    var mainForm = new ControlUI();
                    mainForm.FormClosed += (s2, args) => this.Close();
                    mainForm.Show();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(
                        $"Đăng nhập thất bại ({(int)response.StatusCode}).\nServer: {error}",
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show(
                    "Không kết nối được đến API.\n" +
                    "Kiểm tra lại địa chỉ server và xem API đã chạy chưa.\n\n" +
                    $"Message: {ex.Message}\n\n" +
                    $"Inner: {ex.InnerException?.Message}",
                    "Lỗi kết nối",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Có lỗi xảy ra: {ex.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnClickLogin.Enabled = true;
                btnClickLogin.Text = "Login";
            }
        }
    }
}
