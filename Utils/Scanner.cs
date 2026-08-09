namespace ConsultaCep.Utils;

public class Scanner
{
    public string LerCep()
    {
        Console.WriteLine("Digite o CEP que deseja consultar: ");
        return Console.ReadLine() ?? "";
    }
}