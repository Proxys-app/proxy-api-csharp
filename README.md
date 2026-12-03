[![proxys.app: Proxy Móvel brasileiro dedicado](assets/banner.png)](https://proxys.app)

# API Proxy C#: Proxy Móvel brasileiro (proxys.app)

[English](README.en.md)

Exemplos em C# para usar o [Proxy Móvel brasileiro da proxys.app](https://proxys.app): conexão por HTTP e por SOCKS5, com nova tentativa durante a troca automática de IP, e chamadas da API para trocar o IP e consultar o estado da proxy.

Cada Proxy Móvel é dedicado (o IP não é dividido com outro cliente) e sai por IP de operadora móvel brasileira real.

## Planos

| Plano | Preço | Banda |
|---|---|---|
| Diário | R$ 24,99 | Ilimitada |
| Semanal | R$ 119,99 | Ilimitada |
| Mensal | R$ 349,99 | Ilimitada, com troca de IP sob demanda |
| Por GB | a partir de R$ 4,99 | Limitada ao total de GB contratado |

Pix ou cartão, liberação em minutos. Preços de dezembro de 2026; os atuais estão sempre em [proxys.app/planos](https://proxys.app/planos).

## Conectar pelo proxy

Troque `SEU_HOST`, `12345`, `SEU_USUARIO` e `SUA_SENHA` pelos dados de **Meu painel → Como usar**. Com o Proxy Móvel ativo, o painel mostra esses mesmos exemplos já preenchidos.

**HTTP** ([http/ProxyTest.cs](http/ProxyTest.cs))

```csharp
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
        var proxyUri = new Uri("http://SEU_HOST:12345");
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
```

**SOCKS5** ([socks5/ProxyTest.cs](socks5/ProxyTest.cs))

```csharp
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
```

Para rodar:

```sh
dotnet run
```

## API: trocar o IP e consultar o estado

Não precisa de login: o token na URL é a credencial (trate como senha). Os tokens ficam em **Meu painel → APIs**.

| Ação | Endpoint | Limite |
|---|---|---|
| Trocar o IP | `GET /api/public/rotate/{token_de_rotacao}` | 1 por minuto por proxy |
| IP atual | `GET /api/public/current-ip/{token_de_api}` | 1 a cada 3 s |
| Estado da proxy | `GET /api/public/proxy-status/{token_de_api}` | 10 a cada 10 s |

[api/Api.cs](api/Api.cs):

```csharp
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
```

Respostas e erros detalhados: [proxys.app/integracao](https://proxys.app/integracao).

## Outros repositórios

- **Linguagens:** [Python](https://github.com/Proxys-app/proxy-api-python) · [Node.js](https://github.com/Proxys-app/proxy-api-node) · [PHP](https://github.com/Proxys-app/proxy-api-php) · [Go](https://github.com/Proxys-app/proxy-api-go) · [Java](https://github.com/Proxys-app/proxy-api-java) · [C#](https://github.com/Proxys-app/proxy-api-csharp) · [cURL](https://github.com/Proxys-app/proxy-api-curl)
- **Navegadores antidetect:** [AdsPower](https://github.com/Proxys-app/proxy-adspower) · [BitBrowser](https://github.com/Proxys-app/proxy-bitbrowser) · [DICloak](https://github.com/Proxys-app/proxy-dicloak) · [Dolphin Anty](https://github.com/Proxys-app/proxy-dolphin-anty) · [GeeLark](https://github.com/Proxys-app/proxy-geelark) · [GoLogin](https://github.com/Proxys-app/proxy-gologin) · [HideMyAcc](https://github.com/Proxys-app/proxy-hidemyacc) · [Incogniton](https://github.com/Proxys-app/proxy-incogniton) · [ixBrowser](https://github.com/Proxys-app/proxy-ixbrowser) · [Kameleo](https://github.com/Proxys-app/proxy-kameleo) · [Linken Sphere](https://github.com/Proxys-app/proxy-linken-sphere) · [MoreLogin](https://github.com/Proxys-app/proxy-morelogin) · [Multilogin](https://github.com/Proxys-app/proxy-multilogin) · [Octo Browser](https://github.com/Proxys-app/proxy-octo-browser) · [Undetectable](https://github.com/Proxys-app/proxy-undetectable) · [Vision Browser](https://github.com/Proxys-app/proxy-vision-browser) · [VMLogin](https://github.com/Proxys-app/proxy-vmlogin)
- **Todos os exemplos:** [api-examples](https://github.com/Proxys-app/api-examples)

## Suporte

[suporte@proxys.app](mailto:suporte@proxys.app) · [Telegram](https://t.me/proxysapp_suporte) · [proxys.app](https://proxys.app)

Licença MIT.
