using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using Parcial2_Peliculas_AnderssonBeltre.Helpers;
using Parcial2_Peliculas_AnderssonBeltre.Models;

namespace Parcial2_Peliculas_AnderssonBeltre.ViewModels
{
    public class PeliculasViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        private bool mostrandoDetalles = false;

        private readonly HttpClient httpClient;
        private const string API_KEY = "90f88f34faaaf7f7cde7c538b67878be";
        private const string BASE_URL = "https://api.themoviedb.org/3/search/movie";

        public ObservableCollection<Movie> Peliculas { get; set; }

        private string textoBusqueda;
        public string TextoBusqueda
        {
            get => textoBusqueda;
            set
            {
                textoBusqueda = value;
                OnPropertyChanged();
            }
        }

        private bool estaBuscando;
        public bool EstaBuscando
        {
            get => estaBuscando;
            set
            {
                estaBuscando = value;
                OnPropertyChanged();
            }
        }

        private Movie peliculaSeleccionada;
        public Movie PeliculaSeleccionada
        {
            get => peliculaSeleccionada;
            set
            {
                peliculaSeleccionada = value;
                OnPropertyChanged();
                if (value != null)
                {
                    MostrarDetalles(value);
                }
            }
        }

        public ICommand BuscarCommand { get; set; }
        public ICommand SeleccionarPeliculaCommand { get; set; }

        public PeliculasViewModel()
        {
            httpClient = new HttpClient();
            Peliculas = new ObservableCollection<Movie>();
            BuscarCommand = new RelayCommand(async () => await BuscarPeliculas());

            // Comando directo para el toque en la pantalla
            SeleccionarPeliculaCommand = new Command<Movie>((pelicula) =>
            {
                PeliculaSeleccionada = pelicula;
            });
        }

        private Page ObtenerPaginaActual()
        {
            return Application.Current?.MainPage ?? Application.Current?.Windows.FirstOrDefault()?.Page;
        }

        private async Task BuscarPeliculas()
        {
            var pagina = ObtenerPaginaActual();

            if (string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                if (pagina != null) await pagina.DisplayAlert("Error", "Ingresa el nombre de una película", "OK");
                return;
            }

            EstaBuscando = true;
            Peliculas.Clear();

            try
            {
                await Task.Delay(1000);
                string url = $"{BASE_URL}?api_key={API_KEY}&query={Uri.EscapeDataString(TextoBusqueda)}&language=es-ES";
                var response = await httpClient.GetFromJsonAsync<MovieSearchResponse>(url);

                if (response?.Results != null && response.Results.Count > 0)
                {
                    foreach (var pelicula in response.Results)
                    {
                        Peliculas.Add(pelicula);
                    }
                }
                else
                {
                    if (pagina != null) await pagina.DisplayAlert("Sin Resultados", "No se encontraron películas con ese nombre", "OK");
                }
            }
            catch (HttpRequestException ex)
            {
                if (pagina != null) await pagina.DisplayAlert("Error de Red", $"No se pudo conectar a la API: {ex.Message}", "OK");
            }
            catch (Exception ex)
            {
                if (pagina != null) await pagina.DisplayAlert("Error", $"Ocurrió un error: {ex.Message}", "OK");
            }
            finally
            {
                EstaBuscando = false;
            }
        }

        private async void MostrarDetalles(Movie pelicula)
        {
            if (mostrandoDetalles || pelicula == null) return;
            mostrandoDetalles = true;

            var pagina = ObtenerPaginaActual();
            if (pagina != null)
            {
                await pagina.DisplayAlert(
                    pelicula.Title,
                    $"Año: {pelicula.ReleaseDate}\nCalificación: {pelicula.VoteAverage:F1}/10\n\n{pelicula.Overview}",
                    "OK");
            }

            PeliculaSeleccionada = null;
            mostrandoDetalles = false;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}