using QbiTools.Components.DTO;
using System.Text.Json;
namespace QbiTools.Components;

public class QbitTorrent
{
     private readonly FileCheck fileCheck;
    
    public QbitTorrent()
    {
        fileCheck = new FileCheck();
    }

    
    public async Task  guardarRutaArchivo(RutasDTO valorRuta)
    {
     string ruta = fileCheck.CombinarRutaYArchivo();
     
     string jsonRutas = JsonSerializer.Serialize(valorRuta, new JsonSerializerOptions { WriteIndented = true });

        if (fileCheck.createFileConf())
        {
            await File.WriteAllTextAsync(ruta, jsonRutas);
        }
       
    }

    
    public async Task<RutasDTO> leerFichero()
    {
        string ruta = fileCheck.CombinarRutaYArchivo();
    
        if (fileCheck.checkFileExist())
        {
            string jsonContent = await File.ReadAllTextAsync(ruta);
            return JsonSerializer.Deserialize<RutasDTO>(jsonContent);
        }
        else
        {
            return null; // Si el archivo no existe, devolvemos null
        }
    }
}