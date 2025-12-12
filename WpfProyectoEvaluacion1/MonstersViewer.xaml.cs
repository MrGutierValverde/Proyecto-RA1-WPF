using MauiAppTest.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using WpfProyectoEvaluacion1.clases;

namespace WpfProyectoEvaluacion1
{
    public partial class MonstersViewer : Window
    {
        private readonly HttpClient _httpClient = new HttpClient();

        private List<Monster> _allMonsters = new();
        private int _pageSize = 20;
        private int _currentPage = 1;

        public MonstersViewer()
        {
            InitializeComponent();
            LoadMonsters();
        }

        private async void LoadMonsters()
        {
            try
            {
                string token = AppStorage.AuthToken; // reemplazo de SecureStorage
                string persistance = AppStorage.PersistenceType;

                if (string.IsNullOrEmpty(token))
                {
                    MessageBox.Show("No existe un token. Inicie sesión.", "Error");
                    return;
                }

                _httpClient.DefaultRequestHeaders.Clear();
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

                var response = await _httpClient.GetAsync($"{persistance}/GetAll");

                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Token inválido o expirado.", "Error");
                    return;
                }

                string json = await response.Content.ReadAsStringAsync();

                _allMonsters = json == "No monsters found."
                    ? new List<Monster>()
                    : JsonSerializer.Deserialize<List<Monster>>(json);

                UpdateGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar monstruos: " + ex.Message);
            }
        }

        private void UpdateGrid()
        {
            int skip = (_currentPage - 1) * _pageSize;

            MonstersGrid.ItemsSource = _allMonsters
                .Skip(skip)
                .Take(_pageSize)
                .ToList();

            PageLabel.Text = $"Página {_currentPage}";
        }

        private void OnPrevClicked(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 1)
            {
                _currentPage--;
                UpdateGrid();
            }
        }

        private void OnNextClicked(object sender, RoutedEventArgs e)
        {
            if (_currentPage * _pageSize < _allMonsters.Count)
            {
                _currentPage++;
                UpdateGrid();
            }
        }

        private void OnViewDetailClicked(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;

            var win = new MonsterDetailWindow(id); // reemplazo de Navigation.PushAsync
            win.ShowDialog();
        }
        private async void OnReloadClicked(object sender, RoutedEventArgs e)
        {
            LoadMonsters();
        }

        private async void OnDeleteClicked(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;

            string token = AppStorage.AuthToken;
            string persistance = AppStorage.PersistenceType;

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.DeleteAsync($"{persistance}/Delete/{id}");

            if (!response.IsSuccessStatusCode)
            {
                MessageBox.Show("Permiso denegado o token inválido.");
            }
            else
            {
                LoadMonsters();
            }
        }

        private void OnAddClicked(object sender, RoutedEventArgs e)
        {
            var win = new MonsterCreateWindow();
            win.ShowDialog();
            LoadMonsters();
        }

        private void OnPersistanceClicked(object sender, RoutedEventArgs e)
        {
            if (AppStorage.PersistenceType.Contains("sql"))
                AppStorage.PersistenceType = "https://localhost:7000/api/MonsterDAOMemory";
            else
                AppStorage.PersistenceType = "https://localhost:7000/api/MonsterDAOsql";

            LoadMonsters();
        }

        private async void OnLoadCSVClicked(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFileDialog ofd = new();
            ofd.Filter = "CSV files|*.csv";

            if (ofd.ShowDialog() == true)
            {
                var monsters = await ReadCsvFile(ofd.FileName);

                if (await SendMonstersToApi(monsters))
                    MessageBox.Show($"{monsters.Count} monstruos enviados.");
            }
            LoadMonsters();
        }

        public static async Task<List<Monster>> ReadCsvFile(string filePath)
        {
            List<Monster> list = new();

            using var reader = new StreamReader(filePath);
            string header = await reader.ReadLineAsync();

            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();
                if (line == null) continue;

                var fields = line.Split(',');

                try
                {
                    Monster m = new Monster(
                        fields[0], fields[3],
                        int.Parse(fields[6]),
                        int.Parse(fields[5]),
                        fields[1], fields[2], fields[4],
                        fields[7], fields[8],
                        fields[9].Equals("Legendary"),
                        fields[10],
                        fields[11], fields[12], fields[13],
                        fields[14], fields[15], fields[16]
                    );

                    list.Add(m);
                }
                catch { }
            }

            return list;
        }

        private async Task<bool> SendMonstersToApi(List<Monster> monsters)
        {
            try
            {
                string json = JsonSerializer.Serialize(monsters);
                string url = AppStorage.PersistenceType;

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var res = await _httpClient.PostAsync($"{url}/InsertMany", content);
                return res.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}
