using Newtonsoft.Json.Linq;
using ProyectoCalculo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web;

namespace ProyectoCalculo.Services
{
    public class GogleMapsServices
    {
        private readonly string _apiKey = "AIzaSyAvjV060aOL08i-bHzs0-Bx49b66T2fl30";

        public async Task<List<RutaSegmento>> ObtenerRutaAsync(string origen, string destino)
        {
            string url = $"https://maps.googleapis.com/maps/api/directions/json?origin={origen}&destination={destino}&key={_apiKey}";

            using (var client = new HttpClient())
            {
                var response = await client.GetStringAsync(url);
                var json = JObject.Parse(response);

                var steps = json["routes"][0]["legs"][0]["steps"];
                var segmentos = new List<RutaSegmento>();

                foreach (var step in steps)
                {
                    var start = step["start_location"];
                    var end = step["end_location"];
                    var distancia = (decimal)step["distance"]["value"];

                    segmentos.Add(new RutaSegmento
                    {
                        LatInicio = (decimal)start["lat"],
                        LngInicio = (decimal)start["lng"],
                        LatFin = (decimal)end["lat"],
                        LngFin = (decimal)end["lng"],
                        DistanciaMetros = distancia
                    });
                }

                return segmentos;
            }

        }
        public async Task<List<decimal>> ObtenerElevacionesAsync(List<(decimal lat, decimal lng)> puntos)
        {
            // 🔹 Construye la lista de coordenadas separadas por '|'
            string coordenadas = string.Join("|", puntos.Select(p => $"{p.lat},{p.lng}"));
            string url = $"https://maps.googleapis.com/maps/api/elevation/json?locations={coordenadas}&key={_apiKey}";

            using (var client = new HttpClient())
            {
                var response = await client.GetStringAsync(url);
                var json = JObject.Parse(response);

                var results = json["results"];
                var elevaciones = new List<decimal>();

                foreach (var result in results)
                {
                    elevaciones.Add((decimal)result["elevation"]);
                }

                return elevaciones;
            }

        }
    }
}