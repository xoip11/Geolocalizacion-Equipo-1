using Geolocalización.Models;
using System.Text.Json;

namespace Geolocalización.Services
{
    public class GeolocalizacionService
    {
        private HttpClient client = new HttpClient();

        public async Task<GeolocalizacionModel> ObtenerPorIp(string ip)
        {
           string url = $"http://ip-api.com/json/{ip}";

            var response = await client.GetStringAsync(url);

            GeolocalizacionModel data = JsonSerializer.Deserialize<GeolocalizacionModel>(response);
            return data;
        }
    }
}
