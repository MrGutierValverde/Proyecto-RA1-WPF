using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using WpfProyectoEvaluacion1.clases;  // Asegúrate de que AppStorage esté en este namespace

namespace WpfProyectoEvaluacion1
{
    public partial class RegisterWindow : Window
    {
        private readonly HttpClient _httpClient;

        public RegisterWindow()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
        }

        // Evento para ir a la pantalla de login
        private void OnGoToLoginClicked(object sender, RoutedEventArgs e)
        {
            var loginPage = new LoginWindow();
            loginPage.Show();
            this.Close();  // Cierra la página de registro
        }

        // Evento para registrar al usuario
        private async void OnRegisterClicked(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;
            string confirmPassword = ConfirmPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Todos los campos son obligatorios", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (password != confirmPassword)
            {
                MessageBox.Show("Las contraseñas no coinciden", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var registerData = new
            {
                Username = username,
                Password = password
            };

            var jsonContent = new StringContent(
                JsonSerializer.Serialize(registerData),
                Encoding.UTF8,
                "application/json"
            );

            try
            {
                var response = await _httpClient.PostAsync("https://localhost:7000/api/Auth/Register", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(responseContent);

                    // Guardar el token en AppStorage
                    AppStorage.AuthToken = tokenResponse.token;

                    MessageBox.Show("Registro completado correctamente", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Opcional: navegar al login o a la página principal
                    var loginPage = new LoginWindow();
                    loginPage.Show();
                    this.Close();  // Cierra la página de registro
                }
                else
                {
                    var errorMsg = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(errorMsg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ha ocurrido un error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

}
