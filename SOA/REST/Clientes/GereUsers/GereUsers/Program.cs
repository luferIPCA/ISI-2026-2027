using GereUsers;

internal class Program
{
    private static async Task Main(string[] args)
    {

        #region H1 - Connected Services via OpenAPI

        using var httpClient = new HttpClient();

        GereUsers.GereUserWS ws = new GereUsers.GereUserWS("https://localhost:7133", httpClient);

        int resultado = await ws.SomaAsync(2, 3);


        Console.WriteLine(resultado);

        //Users

        User x = new User();
        x.Id = 12;
        try
        {
            bool inserido = await ws.InsertAsync(x);
            Console.WriteLine(inserido ? "Utilizador inserido com sucesso." : "Falha ao inserir utilizador.");
        }
        catch (ApiException ex)
        {
            Console.WriteLine($"Erro HTTP {ex.StatusCode}: {ex.Response}");
        }

        List<User> aux = (await ws.AllAsync()).ToList();

        foreach(User u in aux)
        {
            Console.Write("Id:" + u.Id);
        }

        #endregion

        #region H2

        string baseUrl = "https://localhost:7133";

        using var httpClient2 = new HttpClient();
       
        GereUserWS client = new GereUserWS(baseUrl, httpClient);

        int x1 = 10;
        int y1 = 5;

        // O nome do método costuma seguir o padrão <Tag><Operacao>Async (ex.: CalcSomaAsync ou SomaAsync)
        GereUsers.Res r = await client.BothAsync(x1, y1);

        Console.WriteLine($"Soma de {x1} + {y1} = {r}");

        #endregion

    }
}