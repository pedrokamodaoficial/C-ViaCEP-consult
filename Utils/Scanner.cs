namespace ConsultaCep.Utils;

//Classe para realizar o Scan de entradas (semelhante ao Scanner do Java)
public class Scanner
{
    public string LerCep()
    {
        Console.WriteLine("Digite o CEP que deseja consultar: ");
        return Console.ReadLine() ?? "";
    }
}