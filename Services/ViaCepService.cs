using Newtonsoft.Json;
using ConsultaCep.Models;

namespace ConsultaCep.Services;

public class ViaCepService
{
    private readonly HttpClient _httpClient;

    public ViaCepService()
    {
        _httpClient = new HttpClient();

        _httpClient.Timeout =
            TimeSpan.FromSeconds(5);
    }

    public async Task<Endereco?> BuscarCep(string cep)
    {
        string url =
            $"https://viacep.com.br/ws/{cep}/json/";

        try
        {
            HttpResponseMessage response =
                await _httpClient.GetAsync(url);

            string json =
                await response.Content.ReadAsStringAsync();

            Endereco? endereco =
                JsonConvert.DeserializeObject<Endereco>(json);

            return endereco;
        }
        catch (HttpRequestException)
        {
            Console.WriteLine("Falha de conexão com a API.");
            return null;
        }
        catch (TaskCanceledException)
        {
            Console.WriteLine("A requisição excedeu o tempo limite.");
            return null;
        }
    }
}