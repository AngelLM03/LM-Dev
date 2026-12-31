using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Net.Sockets;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace Tasks.Tests;

public sealed class TareasTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory = new();
    private readonly HttpClient _client;

    public TareasTests() => _client = _factory.CreateClient();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Crear_Devuelve201ConLocationYCuerpo()
    {
        var response = await Crear("Practicar saxofón");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        var id = json.GetProperty("id").GetGuid();
        Assert.NotEqual(Guid.Empty, id);
        Assert.Equal("Practicar saxofón", json.GetProperty("title").GetString());
        Assert.False(json.GetProperty("completed").GetBoolean());
        Assert.Equal($"/tasks/{id}", response.Headers.Location?.OriginalString);
    }

    [Fact]
    public async Task Consultar_DevuelveLaTareaCreada()
    {
        var creation = await Crear("Practicar saxofón");
        Assert.Equal(HttpStatusCode.Created, creation.StatusCode);
        var created = await Leer(creation);

        var response = await _client.GetAsync(creation.Headers.Location);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(created, await Leer(response));
    }

    [Fact]
    public async Task Consultar_UuidInexistenteDevuelve404()
    {
        var response = await _client.GetAsync($"/tasks/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    public static TheoryData<string> CuerposInvalidos => new()
    {
        "{}",
        """{"title":null}""",
        """{"title":""}""",
        """{"title":"   "}""",
        $$"""{"title":" {{new string('a', 121)}} "}""",
    };

    [Theory]
    [MemberData(nameof(CuerposInvalidos))]
    public async Task Crear_RechazaTituloInvalidoSinGuardar(string body)
    {
        var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/tasks", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(0, _factory.Services.GetRequiredService<TaskStore>().Count);
    }

    [Theory]
    [InlineData(1, "")]
    [InlineData(120, "")]
    [InlineData(120, "  ")]
    public async Task Crear_AceptaLimitesYRecorta(int length, string padding)
    {
        var title = new string('a', length);

        var response = await Crear(padding + title + padding);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(title, (await Leer(response)).Title);
        var saved = await Leer(await _client.GetAsync(response.Headers.Location));
        Assert.Equal(title, saved.Title);
    }

    [Fact]
    public async Task Crear_TituloRepetidoGeneraIdsDistintos()
    {
        var first = await Crear("Practicar saxofón");
        var second = await Crear("Practicar saxofón");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.NotEqual((await Leer(first)).Id, (await Leer(second)).Id);
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync(first.Headers.Location)).StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await _client.GetAsync(second.Headers.Location)).StatusCode);
    }

    [Fact]
    public async Task Instancias_NoCompartenTareas()
    {
        var creation = await Crear("Practicar saxofón");
        Assert.Equal(HttpStatusCode.Created, creation.StatusCode);
        using var other = new WebApplicationFactory<Program>();

        var response = await other.CreateClient().GetAsync(creation.Headers.Location);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Completar_Devuelve200ConLaTareaCompletada()
    {
        var created = await Leer(await Crear("Practicar saxofón"));

        var response = await Completar(created.Id, true);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(created with { Completed = true }, await Leer(response));
    }

    [Fact]
    public async Task Completar_FalseVuelveAPendiente()
    {
        var created = await Leer(await Crear("Practicar saxofón"));
        Assert.Equal(HttpStatusCode.OK, (await Completar(created.Id, true)).StatusCode);

        var response = await Completar(created.Id, false);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(created, await Leer(response));
        Assert.Equal(created, await Leer(await _client.GetAsync($"/tasks/{created.Id}")));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Completar_RepetirNoCambiaNada(bool completed)
    {
        var created = await Leer(await Crear("Practicar saxofón"));
        var first = await Completar(created.Id, completed);

        var second = await Completar(created.Id, completed);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        var body = await second.Content.ReadAsStringAsync();
        Assert.Equal(await first.Content.ReadAsStringAsync(), body);
        Assert.Equal(body, await _client.GetStringAsync($"/tasks/{created.Id}"));
        Assert.Equal(1, _factory.Services.GetRequiredService<TaskStore>().Count);
    }

    [Fact]
    public async Task Completar_GetPosteriorDevuelveElValorNuevo()
    {
        var created = await Leer(await Crear("Practicar saxofón"));
        Assert.Equal(HttpStatusCode.OK, (await Completar(created.Id, true)).StatusCode);

        var response = await _client.GetAsync($"/tasks/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(created with { Completed = true }, await Leer(response));
    }

    [Fact]
    public async Task Completar_UuidInexistenteDevuelve404SinCrear()
    {
        var id = Guid.NewGuid();

        var response = await Completar(id, true);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(0, _factory.Services.GetRequiredService<TaskStore>().Count);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/tasks/{id}")).StatusCode);
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("""{"completed":null}""")]
    [InlineData("""{"completed":"false"}""")]
    [InlineData("""{"completed":0}""")]
    [InlineData("""{"completed":{}}""")]
    [InlineData("null")]
    [InlineData("")]
    [InlineData("""{"completed":""")]
    public async Task Completar_RechazaCuerpoInvalidoSinCambiar(string body)
    {
        var created = await Leer(await Crear("Practicar saxofón"));
        Assert.Equal(HttpStatusCode.OK, (await Completar(created.Id, true)).StatusCode);
        var content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");

        var response = await _client.PutAsync($"/tasks/{created.Id}/completed", content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var saved = await Leer(await _client.GetAsync($"/tasks/{created.Id}"));
        Assert.Equal(created with { Completed = true }, saved);
    }

    [Fact]
    public async Task Servidor_EscuchaSoloEnLoopback()
    {
        var port = PuertoLibre();
        var start = new ProcessStartInfo("dotnet")
        {
            RedirectStandardOutput = true,
            WorkingDirectory = AppContext.BaseDirectory,
        };
        foreach (var argument in new[]
        {
            "Tasks.Api.dll",
            "--Port", $"{port}",
            "--urls", $"http://0.0.0.0:{PuertoLibre()}",
            "--preferHostingUrls", "true",
            "--Kestrel:Endpoints:Extra:Url", $"http://0.0.0.0:{PuertoLibre()}",
        })
        {
            start.ArgumentList.Add(argument);
        }

        using var server = Process.Start(start)!;
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var addresses = new List<string>();
            const string marker = "Now listening on: ";
            while (await server.StandardOutput.ReadLineAsync(timeout.Token) is { } line
                && !line.Contains("Application started"))
            {
                var index = line.IndexOf(marker, StringComparison.Ordinal);
                if (index >= 0)
                {
                    addresses.Add(line[(index + marker.Length)..]);
                }
            }

            Assert.Equal([$"http://127.0.0.1:{port}"], addresses);
        }
        finally
        {
            server.Kill(entireProcessTree: true);
            await server.WaitForExitAsync();
        }
    }

    private Task<HttpResponseMessage> Crear(string title) =>
        _client.PostAsJsonAsync("/tasks", new { title });

    private Task<HttpResponseMessage> Completar(Guid id, bool completed) =>
        _client.PutAsJsonAsync($"/tasks/{id}/completed", new { completed });

    private static async Task<TaskItem> Leer(HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<TaskItem>())!;

    private static int PuertoLibre()
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        return ((IPEndPoint)listener.LocalEndpoint).Port;
    }
}
