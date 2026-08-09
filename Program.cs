using ConsultaCep.Models;
using ConsultaCep.Services;
using ConsultaCep.Utils;

Scanner scanner = new Scanner();

string cep = scanner.LerCep();

cep = cep.Replace("-", "");

if (cep.Length != 8 || !cep.All(char.IsDigit))
{
    Console.WriteLine("CEP inválido.");
}
else
{
    ViaCepService service = new ViaCepService();

    Endereco? endereco =
        await service.BuscarCep(cep);

    if (endereco?.Erro == true)
    {
        Console.WriteLine("CEP não encontrado.");
    }
    else if (endereco != null)
    {
        Console.WriteLine($"CEP: {endereco.Cep}");
        Console.WriteLine($"Logradouro: {endereco.Logradouro}");
        Console.WriteLine($"Bairro: {endereco.Bairro}");
        Console.WriteLine($"Cidade: {endereco.Localidade}");
        Console.WriteLine($"Estado: {endereco.Estado}");
    }
}