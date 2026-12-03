using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

class ProxyTest
{
    static async Task<string> RequestWithRetryAsync(HttpClient client, string url, int tries = 2)
    {
        // O IP do Proxy Móvel roda automaticamente a cada ~5 min (até 10s
        // de interrupção durante a troca) — uma nova tentativa evita erro
        // só por causa disso.
        Exception lastError = null;
        for (int attempt = 0; attempt < tries; attempt++)
        {
            try
            {
                return await client.GetStringAsync(url);
            }
            catch (Exception e)
            {
                lastError = e;
                if (attempt < tries - 1) await Task.Delay(2000);
            }
        }
        throw lastError;
    }

    static async Task Main()
    {
        var proxyUri = new Uri("socks5://SEU_HOST:12345");
        var handler = new HttpClientHandler
        {
            Proxy = new WebProxy(proxyUri)
            {
                Credentials = new NetworkCredential("SEU_USUARIO", "SUA_SENHA"),
            },
            UseProxy = true,
        };

        using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(10) };
        var result = await RequestWithRetryAsync(client, "https://api.ipify.org?format=json");
        Console.WriteLine(result);
    }
}
