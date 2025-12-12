using MauiAppTest.Models;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using WpfProyectoEvaluacion1.clases;

namespace WpfProyectoEvaluacion1
{
    public partial class MonsterCreateWindow : Window
    {
        private readonly HttpClient _httpClient = new HttpClient();
        private Monster _monster;

        public MonsterCreateWindow()
        {
            InitializeComponent();
        }

        private async void OnSaveClicked(object sender, RoutedEventArgs e)
        {
            try
            {
                // Simulando la obtención del token y tipo de persistencia
                var token = AppStorage.AuthToken;
                var persistence = AppStorage.PersistenceType;

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var ac = ACTextBox.Text ?? "0";
                var hp = HPTextBox.Text ?? "0";

                // Construir el objeto actualizado
                var updatedMonster = new Monster
                {
                    id = 0, // Suponiendo que el ID es 0 para una nueva creación
                    name = NameTextBox.Text ?? "",
                    type = TypeTextBox.Text ?? "",
                    cr = CRTextBox.Text ?? "",
                    size = SizeTextBox.Text ?? "",
                    ac = int.Parse(ac),
                    hp = int.Parse(hp),
                    speed = SpeedTextBox.Text ?? "",
                    align = AlignTextBox.Text ?? "",
                    source = SourceTextBox.Text ?? "",
                    legendary = LegendaryCheckBox.IsChecked ?? false,
                    url = UrlTextBox.Text ?? "",
                    str = StrTextBox.Text ?? "",
                    dex = DexTextBox.Text ?? "",
                    con = ConTextBox.Text ?? "",
                    intelligence = IntTextBox.Text ?? "",
                    wis = WisTextBox.Text ?? "",
                    cha = ChaTextBox.Text ?? ""
                };

                var jsonBody = JsonSerializer.Serialize(updatedMonster);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(
                    $"{persistence}/Insert",
                    content
                );

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Monstruo insertado correctamente", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close(); // Cierra la ventana
                }
                else
                {
                    string msg = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al insertar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

