namespace Clima;

using System.ComponentModel;
using System.Runtime.CompilerServices;

public partial class MainPage : ContentPage
{
    private WeatherData weatherData;

    public MainPage()
    {
        InitializeComponent();
        // Crear datos de ejemplo
        weatherData = new WeatherData
        {
            Temperature = 24.5,
            Humidity = 65,
            Condition = "Parcialmente nublado"
        };
        // Asignar BindingContext
        this.BindingContext = weatherData;
    }

    private void OnActualizarClicked(object sender, EventArgs e)
    {
        // Implementar la lógica de actualizar clima
        weatherData.Temperature = Random.Shared.Next(15, 35);
        weatherData.Humidity = Random.Shared.Next(30, 90);
    }
}

public class WeatherData : INotifyPropertyChanged
{
    private double temperature;
    private int humidity;
    private string condition;

    public double Temperature
    {
        get => temperature;
        set
        {
            if (temperature != value)
            {
                temperature = value;
                OnPropertyChanged();
            }
        }
    }

    public int Humidity
    {
        get => humidity;
        set
        {
            if (humidity != value)
            {
                humidity = value;
                OnPropertyChanged();
            }
        }
    }

    public string Condition
    {
        get => condition;
        set
        {
            if (condition != value)
            {
                condition = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

