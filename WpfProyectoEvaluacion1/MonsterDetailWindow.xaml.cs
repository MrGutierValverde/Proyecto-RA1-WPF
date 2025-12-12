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
    public partial class MonsterDetailWindow : Window
    {
        private readonly int _monsterId;
        private readonly HttpClient _httpClient = new HttpClient();
        private Monster _monster;

        public MonsterDetailWindow(int id)
        {
            InitializeComponent();
            _monsterId = id;
            LoadMonsterDetail();
        }

        private async void LoadMonsterDetail()
        {
            try
            {
                var token = AppStorage.AuthToken; // Recuperamos el token desde AppStorage
                var persistance = AppStorage.PersistenceType; // Recuperamos la URL desde AppStorage

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync($"{persistance}/GetById/{_monsterId}");

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("No se pudo cargar el monstruo", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                string json = await response.Content.ReadAsStringAsync();
                _monster = JsonSerializer.Deserialize<Monster>(json);

                // Cargar datos en controles
                NameTextBox.Text = _monster.name;
                TypeTextBox.Text = _monster.type;
                CRTextBox.Text = _monster.cr;
                SizeTextBox.Text = _monster.size;
                ACTextBox.Text = _monster.ac.ToString();
                HPTextBox.Text = _monster.hp.ToString();
                SpeedTextBox.Text = _monster.speed;
                AlignTextBox.Text = _monster.align;
                SourceTextBox.Text = _monster.source;
                LegendaryCheckBox.IsChecked = _monster.legendary;
                UrlTextBox.Text = _monster.url;
                StrTextBox.Text = _monster.str;
                DexTextBox.Text = _monster.dex;
                ConTextBox.Text = _monster.con;
                IntTextBox.Text = _monster.intelligence;
                WisTextBox.Text = _monster.wis;
                ChaTextBox.Text = _monster.cha;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void OnSaveClicked(object sender, RoutedEventArgs e)
        {
            try
            {
                var token = AppStorage.AuthToken; // Recuperamos el token desde AppStorage
                var persistance = AppStorage.PersistenceType; // Recuperamos la URL desde AppStorage

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                // Construir el objeto actualizado
                var updatedMonster = new Monster
                {
                    id = _monsterId,
                    name = NameTextBox.Text,
                    type = TypeTextBox.Text,
                    cr = CRTextBox.Text,
                    size = SizeTextBox.Text,
                    ac = int.Parse(ACTextBox.Text),
                    hp = int.Parse(HPTextBox.Text),
                    speed = SpeedTextBox.Text,
                    align = AlignTextBox.Text,
                    source = SourceTextBox.Text,
                    legendary = LegendaryCheckBox.IsChecked ?? false,
                    url = UrlTextBox.Text ?? "",
                    str = StrTextBox.Text,
                    dex = DexTextBox.Text,
                    con = ConTextBox.Text,
                    intelligence = IntTextBox.Text,
                    wis = WisTextBox.Text,
                    cha = ChaTextBox.Text
                };

                var jsonBody = JsonSerializer.Serialize(updatedMonster);
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{persistance}/Update", content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Monstruo actualizado correctamente", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close(); // Cerrar la ventana de detalles
                }
                else
                {
                    string msg = await response.Content.ReadAsStringAsync();
                    MessageBox.Show(msg, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
