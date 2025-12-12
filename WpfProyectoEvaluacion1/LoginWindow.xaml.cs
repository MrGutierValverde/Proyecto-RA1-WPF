using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using WpfProyectoEvaluacion1.clases;  // Asegúrate de que la clase AppStorage esté en este namespace

namespace WpfProyectoEvaluacion1
{
    public partial class LoginWindow : Window
    {
        private readonly HttpClient _httpClient;

        public LoginWindow()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
        }

        // Evento que se dispara cuando el usuario hace clic en el botón de login
        private async void OnLoginClicked(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Por favor ingrese usuario y contraseña", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Creamos un objeto con las credenciales del usuario
            var credentials = new
            {
                Username = username,
                Password = password
            };

            // Convertimos el objeto a JSON
            var jsonContent = new StringContent(JsonSerializer.Serialize(credentials), Encoding.UTF8, "application/json");

            try
            {
                // Hacemos la petición POST a la API
                var response = await _httpClient.PostAsync("https://localhost:7000/api/Auth/Login", jsonContent);

                if (response.IsSuccessStatusCode)
                {
                    // Si la respuesta es exitosa, obtenemos el token
                    var responseContent = await response.Content.ReadAsStringAsync();
                    var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(responseContent);

                    if (tokenResponse != null)
                    {
                        // Guardar el token en AppStorage
                        AppStorage.AuthToken = tokenResponse.token;
                        AppStorage.PersistenceType = "https://localhost:7000/api/MonsterDAOsql";

                        // Mostrar mensaje de éxito
                        MessageBox.Show("Inicio de sesión exitoso", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Navegar a otra ventana, por ejemplo, la pantalla principal
                        var monstersViewer = new MonstersViewer();
                        monstersViewer.Show();
                        this.Close();  // Cierra la página de login
                    }
                    else
                    {
                        MessageBox.Show("No se pudo obtener el token", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
                else
                {
                    // Si la respuesta no es exitosa, mostramos el mensaje de error
                    var errorMessage = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(errorMessage, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                // Si hay un error en la petición, lo capturamos y mostramos un mensaje
                MessageBox.Show($"Ha ocurrido un error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Evento para ir a la pantalla de registro
        private void OnGoToRegisterClicked(object sender, RoutedEventArgs e)
        {
            var registerPage = new RegisterWindow();
            registerPage.Show();
            this.Close();  // Cierra la página de login
        }
    }

    // Clase para mapear la respuesta del token
    public class TokenResponse
    {
        public string token { get; set; }
    }
}
