using System.Text.Json.Serialization;

namespace QbiTools.Components.DTO;

public class DTOQbitorrent
{

    [JsonPropertyName("name")]
    public string nombre { get; set; }
    
    [JsonPropertyName("eta")]
    public int tiempoEstimado { get; set; }
    
    [JsonPropertyName("dlspeed")]
    public float velocidadBajada { get; set; }
    
    [JsonPropertyName("progress")]
    public float estado { get; set; }
    
    [JsonPropertyName("num_seeds")]
    public int semillas { get; set; }
    
    [JsonPropertyName("size")]
    public float tamañoTorrent { get; set; }
     
    public String hash { get; set; }
    
    
    public string TamañoTorrentEnGB
    {
        get
        {
            return (tamañoTorrent / (1024f * 1024f * 1024f)).ToString("0.##") + " GB";
        }
    }
    
    public string EstadoComoPorcentaje
    {
        get
        {
            return (estado * 100).ToString("0") + "%";  // Multiplicamos por 100 para mostrar el porcentaje
        }
    }
    
    public string VelocidadBajadaEnMB
    {
        get
        {
            return (velocidadBajada / (1024f * 1024f)).ToString("0.##") + " MB/s";
        }
    }
    
    public string TiempoEstimadoEnHoras
    {
        get
        {
            int horas = tiempoEstimado / 3600; // Número de horas
            int minutos = (tiempoEstimado % 3600) / 60; // Restante en minutos
            return $"{horas}h {minutos}m";
        }
    }
}