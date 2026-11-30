/*
 * Chamada de serviços rest com HttpClient
 * 
 * Usa Gateway: rapidapi.com (API Marketplace)
 * Uso assincrono!
 * lufer
 * 
 * */
using System.Net.Http;
using System;

using System.Threading.Tasks;
using System.IO;
using System.Net;
using System.Text;

namespace MoreWeather
{
   
    internal class Program
    {

        /// <summary>
        /// Com HttpClient
        /// </summary>
        /// <returns></returns>
        public static async Task GetWeather()
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Get,
                RequestUri = new Uri("https://open-weather13.p.rapidapi.com/city?city=new%20york&lang=EN"),
                Headers =
                {
                    { "x-rapidapi-key", "0ma2xA7Ris6dBrQ5FRWpJjt7PQaIx8NI" },
                    { "x-rapidapi-host", "open-weather13.p.rapidapi.com" },
                },
            };
            using (var response = await client.SendAsync(request))
            {
                response.EnsureSuccessStatusCode();
                var body = await response.Content.ReadAsStringAsync();
                Console.WriteLine(body);
                Console.ReadKey();
            }

        }

        /// <summary>
        /// Via HttpWebRequest
        /// </summary>
        /// <param name="city"></param>
        /// <param name="lang"></param>
        /// <returns></returns>
        public static async Task GetWeatherHttpWebRequestAsync(string city, string lang = "EN")
        {
            const string rapidApiHost = "open-weather13.p.rapidapi.com";
            const string rapidApiKey = "0ma2xA7Ris6dBrQ5FRWpJjt7PQaIx8NI";

            string url = $"https://{rapidApiHost}/city?city={Uri.EscapeDataString(city)}&lang={Uri.EscapeDataString(lang)}";

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.Accept = "application/json";
            request.Headers.Add("x-rapidapi-key", rapidApiKey);
            request.Headers.Add("x-rapidapi-host", rapidApiHost);

            using (WebResponse baseResponse = await request.GetResponseAsync())
            using (HttpWebResponse response = (HttpWebResponse)baseResponse)
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            {
                string body = await reader.ReadToEndAsync();
                Console.WriteLine($"--- Resposta via HttpWebRequest ({city}, {lang}) ---");
                Console.WriteLine(body);
            }
        }

        /// <summary>
        /// Não assincrono
        /// </summary>
        /// <param name="city"></param>
        /// <param name="lang"></param>
        public static void GetWeatherHttpWebRequest(string city, string lang = "EN")
        {
            const string rapidApiHost = "open-weather13.p.rapidapi.com";
            const string rapidApiKey = "0ma2xA7Ris6dBrQ5FRWpJjt7PQaIx8NI";

            string url = $"https://{rapidApiHost}/city?city={Uri.EscapeDataString(city)}&lang={Uri.EscapeDataString(lang)}";

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.Accept = "application/json";
            request.Headers.Add("x-rapidapi-key", rapidApiKey);
            request.Headers.Add("x-rapidapi-host", rapidApiHost);

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
            {
                string body = reader.ReadToEnd();
                Console.WriteLine($"--- Resposta via HttpWebRequest ({city}, {lang}) ---");
                Console.WriteLine(body);
            }
        }

        /// <summary>
        /// Uso dos métodos
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        public static async Task Main(string[] args)
        {
            await GetWeather();
            await GetWeatherHttpWebRequestAsync("new york");
            Console.ReadKey();

            //Sincrono
            try
            {
                GetWeatherHttpWebRequest("new york", "EN");
            }
            catch (WebException ex)
            {
                Console.WriteLine("Erro WebRequest: " + ex.Message);
                if (ex.Response != null)
                {
                    using (var errStream = ex.Response.GetResponseStream())
                    using (var errReader = new StreamReader(errStream, Encoding.UTF8))
                    {
                        Console.WriteLine("Detalhe do servidor: " + errReader.ReadToEnd());
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro: " + ex.Message);
            }

            Console.ReadKey();

        }
    }
}
