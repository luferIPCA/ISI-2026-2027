/*
 * Cliente de Serviços REST
 * Desenvolvido em aula
 * */


using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

using System.Runtime.Serialization.Json; //Serialização


namespace GereUsersAula
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string baseUrl = "https://localhost:7284";

            #region CALC - com OpenAPI

            int x = 2;
            int y = 3;
            string endpoint = $"{baseUrl}/api/Calc/soma/{x}/{y}";

            #region Usando HttpWeb

            HttpClient hc = new HttpClient();

            GereUsersWS ws = new GereUsersWS(baseUrl, hc);

            #region Assincrono (por defeito HttpClient é assincrono)

            int r = await ws.SomaAsync(2, 3);
            Console.WriteLine($"Assincrono: {r}");
            //Console.ReadKey();
            #endregion

            #region Sincrono

            string resposta = hc.GetStringAsync(endpoint).GetAwaiter().GetResult();
            r = int.Parse(resposta.Trim());
           
            Console.WriteLine($"Sincrono: {r}");

            #endregion

            Console.ReadKey();

            #endregion

            #region Usando HttpWebRequest (para Compatibilidade)

            //https://localhost:7284/api/Calc/soma/2/3'

            var request = WebRequest.CreateHttp(endpoint);
            request.Method = "GET";

            #region Assincrono

            HttpWebResponse response  = (HttpWebResponse)await request.GetResponseAsync();
            Stream resStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(resStream);

            string responseText = await reader.ReadToEndAsync();
            int res = int.Parse(responseText.Trim()); // ou JsonSerializer.Deserialize<int>(responseText)

            #endregion

            #region Sincrono

            //HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            //Stream resStream = response.GetResponseStream();
            //StreamReader reader = new StreamReader(resStream);

            //string responseText = reader.ReadToEnd();
            //int res = JsonSerializer.Deserialize<int>(responseText);

            #endregion

            Console.WriteLine($"R: {res}");
            Console.ReadKey();

            #endregion

            #endregion

            #region USERS

            #region Client_POST

            // POST /api/Users/InsereUser -> retorna bool

            User novoUser = new User();
            novoUser.Nome = "Benfica...O Grande!";
            
            string endpointPost = $"{baseUrl}/api/Users/InsereUser";

            #region HttpCLient

            HttpClient hcPost = new HttpClient();

            //Preparar o payload
            //Se for um valor (int, double, etc)...segue em string
            //se for um objeto, Serializar para string
            //string jsonBosy = JsonSerializer.Serialize(ind);

            //Versão <=.NET 4.7
            //var serializer = new DataContractJsonSerializer(typeof(User));
            //Versão >=7.0
            //com nuget instalar componente System.Text.Json

            
            //em string
            string jsonBody = $"{{\"nome\":\"{novoUser.Nome}\"}}";
            //serializado
            //string jsonBody = System.Text.Json.JsonSerializer.Serialize(novoUser);

            StringContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            HttpResponseMessage postResponse = await hcPost.PostAsync(endpointPost, content);
            postResponse.EnsureSuccessStatusCode();
            string respostaTexto = await postResponse.Content.ReadAsStringAsync();
            bool inserido = bool.Parse(respostaTexto.Trim());

            Console.WriteLine($"POST (Assincrono) InsereUser: {inserido}");
            Console.ReadKey();


            #endregion

            #region HttpWebRequest

            //string jsonBody = $"{{\"nome\":\"{novoUser.Nome}\"}}";
            byte[] bodyBytes = Encoding.UTF8.GetBytes(jsonBody);

            HttpWebRequest postRequest = (HttpWebRequest)WebRequest.Create(endpointPost);
            postRequest.Method = "POST";
            postRequest.ContentType = "application/json";
            postRequest.Accept = "application/json";
            postRequest.ContentLength = bodyBytes.Length;

            Stream reqStream = await postRequest.GetRequestStreamAsync();
            await reqStream.WriteAsync(bodyBytes, 0, bodyBytes.Length);
            reqStream.Close();

            HttpWebResponse postResponseII = (HttpWebResponse)await postRequest.GetResponseAsync();
            Stream resStreamII = postResponseII.GetResponseStream();
            StreamReader readerII = new StreamReader(resStreamII, Encoding.UTF8);

            string respostaTextoII = await readerII.ReadToEndAsync();
            readerII.Close();
            resStreamII.Close();
            postResponseII.Close();

            bool inseridoII = bool.Parse(respostaTextoII.Trim());

            Console.WriteLine($"POST (HttpWebRequest Assincrono) InsereUser: {inseridoII}");
            
            Console.ReadKey();

            #endregion

            #endregion

            #region GET - Deserializar

            // 2) GET /api/Users/All -> retorna lista de User

            endpoint = $"{baseUrl}/api/Users/All";
            HttpClient hcGet = new HttpClient();

            try
            {
                HttpResponseMessage getResponse = await hcGet.GetAsync(endpoint);
                getResponse.EnsureSuccessStatusCode();

                string jsonResposta = await getResponse.Content.ReadAsStringAsync();
                //Console.WriteLine(jsonResposta);
                // 'jsonResposta' (ex.: [{"nome":"Benfica..o Grande"}])
                byte[] jsonBytes = Encoding.UTF8.GetBytes(jsonResposta);
                MemoryStream msRead = new MemoryStream(jsonBytes);

                DataContractJsonSerializer listSerializer = new DataContractJsonSerializer(typeof(List<User>));
                List<User> users = (List<User>)listSerializer.ReadObject(msRead);
                msRead.Close();
      
                if (users != null)
                {
                    foreach (User u in users)
                    {
                        Console.WriteLine($"User: {u.NomeJson}");
                    }
                }

            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Erro HTTP ao obter utilizadores: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro inesperado: {ex.Message}");
            }

            Console.ReadKey();
            
            #endregion

            #endregion
        }
    }
}
