using System;
using System.Net.Http;
using System.Threading.Tasks;

class Api
{
    const string Base = "https://proxys.app/api/public";
    const string ApiToken = "SEU_TOKEN_DE_API";        // Meu painel -> APIs
    const string RotateToken = "SEU_TOKEN_DE_ROTACAO"; // Meu painel -> APIs

    static async Task Main()
    {
        using var client = new HttpClient();
        Console.WriteLine(await client.GetStringAsync($"{Base}/proxy-status/{ApiToken}"));
        Console.WriteLine(await client.GetStringAsync($"{Base}/rotate/{RotateToken}"));
        Console.WriteLine(await client.GetStringAsync($"{Base}/current-ip/{ApiToken}"));
    }
}
