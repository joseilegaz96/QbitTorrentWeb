using System.Net;
using System.Net.Http.Headers;
using QbiTools.Components.DTO;

using QbiTools.Components;

public class EndpointQbit
{
    private HttpClient client;
    private RutasDTO rutas;
    private QbitTorrent qbitTorrent;
    private string baseUrl;

    public EndpointQbit(HttpClient httpClient,QbitTorrent qbitTorrent)
    {
        client = httpClient;
        this.qbitTorrent = qbitTorrent;
      
    }

    public async Task<bool> Login()
    {
        var handler = new HttpClientHandler
        {
            CookieContainer = new CookieContainer()
        };

        client = new HttpClient(handler);
        
        rutas = await qbitTorrent.leerFichero();

        var loginData = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("username", rutas.usuario),
            new KeyValuePair<string, string>("password", rutas.contrasenya)
        });

        baseUrl = $"http://{rutas.direccionIp}:{rutas.puerto}";
        
        var response = await client.PostAsync($"{baseUrl}/api/v2/auth/login", loginData);
        
        var body = await response.Content.ReadAsStringAsync();

        if (body.Contains("Ok."))
        {
            return true;
        }

        Console.WriteLine($"Login fallido: {body}");
        return false;
    }
    
    public async Task<bool> Logout()
    {
        try
        {
            var response = await client.PostAsync($"{baseUrl}/api/v2/auth/logout", null);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("Logout exitoso.");
                return true;
            }
            else
            {
                Console.WriteLine("Error en el logout: " + response.StatusCode);
                return false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error en el logout: " + ex.Message);
            return false;
        }
    }

    public async Task<List<DTOQbitorrent>> ObtenerTorrents()
    {
        bool loggedIn = await Login();
        if (!loggedIn)
        {
            throw new Exception("No se pudo obtener torrents");
        }

        var torrentsResponse = await client.GetAsync($"{baseUrl}/api/v2/torrents/info?filter=downloading");
        
        if (!torrentsResponse.IsSuccessStatusCode)
        {
            Console.WriteLine("Error al obtener torrents: " + torrentsResponse.StatusCode);
            return null;
        }
        
        return await torrentsResponse.Content.ReadFromJsonAsync<List<DTOQbitorrent>>();
    }
    
    
    
    public async Task<List<DTOQbitorrent>> ObtenerTorrentsPusado()
    {
        bool loggedIn = await Login();
        if (!loggedIn)
        {
            throw new Exception("No se pudo obtener torrents");
        }

        var torrentsResponse = await client.GetAsync($"{baseUrl}/api/v2/torrents/info?filter=stopped");
        
        if (!torrentsResponse.IsSuccessStatusCode)
        {
            Console.WriteLine("Error al obtener torrents: " + torrentsResponse.StatusCode);
            return null;
        }
        
        return await torrentsResponse.Content.ReadFromJsonAsync<List<DTOQbitorrent>>();
    }
    
    public async Task<List<DTOQbitorrent>> ObtenerTorrentsCompletados()
    {
        bool loggedIn = await Login();
        if (!loggedIn)
        {
            throw new Exception("No se pudo obtener torrents");
        }

        var torrentsResponse = await client.GetAsync($"{baseUrl}/api/v2/torrents/info?filter=completed");
        
        if (!torrentsResponse.IsSuccessStatusCode)
        {
            Console.WriteLine("Error al obtener torrents: " + torrentsResponse.StatusCode);
            return null;
        }
        
        return await torrentsResponse.Content.ReadFromJsonAsync<List<DTOQbitorrent>>();
    }
    
    
    public async Task pausarTorrent(String hash)
    {
        bool loggedIn = await Login();
        
        if (!loggedIn)
        {
            throw new Exception("No se pudo pausar torrent");
        }

        try
        {
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("hashes", hash)
            });

           
            var response = await client.PostAsync($"{baseUrl}/api/v2/torrents/stop", content);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("Torrent pausado correctamente.");
            }
            else
            {
                string errorResponse = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error al pausar el torrent: {errorResponse}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Excepción al pausar el torrent: {ex.Message}");
        }
    }
    
    public async Task resumeTorrent(String hash)
    {
        bool loggedIn = await Login();
        
        if (!loggedIn)
        {
            throw new Exception("No se pudo pausar torrent");
        }

        try
        {
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("hashes", hash)
            });

           
            var response = await client.PostAsync($"{baseUrl}/api/v2/torrents/start", content);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("Torrent pausado correctamente.");
            }
            else
            {
              
                string errorResponse = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error al eliminar el torrent: {errorResponse}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Excepción al eliminar el torrent: {ex.Message}");
        }
    }

    public async Task borrarTorrent(String hash)
    {
        bool loggedIn = await Login();
        
        if (!loggedIn)
        {
            throw new Exception("No se pudo borrar torrent");
        }

        try
        {
            var content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("hashes", hash), 
                new KeyValuePair<string, string>("deleteFiles", "true")  
            });

           
            var response = await client.PostAsync($"{baseUrl}/api/v2/torrents/delete", content);

            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("Torrent eliminado correctamente.");
            }
            else
            {
              
                string errorResponse = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Error al eliminar el torrent: {errorResponse}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Excepción al eliminar el torrent: {ex.Message}");
        }
    }
    
    
    public async Task<bool> UploadTorrent(Stream torrentStream, string fileName,string downloadPath)
    {
        
        bool loggedIn = await Login(); 
        if (!loggedIn )
        {
            Console.WriteLine("Login failed. Unable to add torrent.");
            return false;
        }

        using var ms = new MemoryStream();
        await torrentStream.CopyToAsync(ms);
        var fileBytes = ms.ToArray();

        using var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(fileBytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/x-bittorrent");
        content.Add(fileContent, "torrents", fileName);

        content.Add(new StringContent(downloadPath), "savepath");
        
        var response = await client.PostAsync($"{baseUrl}/api/v2/torrents/add", content);

        string responseContent = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"Response Status Code: {response.StatusCode}");
        Console.WriteLine($"Response Content: {responseContent}");
        
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> UploadMagnet(string magnet, string downloadPath)
    {
        bool loggedIn = await Login();
        if (!loggedIn)
            return false;

        if (string.IsNullOrWhiteSpace(magnet))
        {
            Console.WriteLine("Magnet vacío");
            return false;
        }

        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("urls", magnet.Trim()),
            new KeyValuePair<string, string>("savepath", downloadPath)
        });

        var response = await client.PostAsync($"{baseUrl}/api/v2/torrents/add", content);

        var body = await response.Content.ReadAsStringAsync();

        Console.WriteLine(response.StatusCode);
        Console.WriteLine(body);

        return response.IsSuccessStatusCode;
    }
}
