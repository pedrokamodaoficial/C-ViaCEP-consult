# C-ViaCEP-consult
 
Aplicativo de console em C# que consulta a [API ViaCEP](https://viacep.com.br/) para buscar informações de endereço a partir de um CEP.
 
## Funcionalidades
 
- Solicita um CEP pelo terminal
- Valida se o CEP possui 8 dígitos numéricos
- Consulta a API ViaCEP de forma assíncrona
- Exibe no console: Logradouro, Bairro, Cidade e Estado
- Trata CEPs inválidos ou não encontrados
## Tecnologias
 
- C# / .NET 10.0
## Estrutura do projeto
 
```
C-ViaCEP-consult/
├── Models/       # Classes de modelo (ex: Endereco)
├── Services/      # Serviço responsável por consultar a API ViaCEP
├── Utils/         # Utilitários (ex: leitura do CEP digitado)
├── Program.cs     # Ponto de entrada da aplicação
└── ConsultaCep.csproj
```
 
## Como executar
 
### Pré-requisitos
 
- [.NET SDK 10.0](https://dotnet.microsoft.com/download) ou superior instalado
### Passos
 
1. Clone o repositório:
```bash
   git clone https://github.com/pedrokamodaoficial/C-ViaCEP-consult.git
   cd C-ViaCEP-consult
```
 
2. Restaure as dependências:
```bash
   dotnet restore
```
 
3. Execute a aplicação:
```bash
   dotnet run
```
 
4. Digite o CEP quando solicitado (com ou sem hífen, ex: `01001000` ou `01001-000`).
## Exemplo de uso
 
```
Digite o CEP: 01001000
 
CEP: 01001-000
Logradouro: Praça da Sé
Bairro: Sé
Cidade: São Paulo
Estado: SP
```
 
Se o CEP for inválido (não tiver 8 dígitos numéricos) ou não existir, uma mensagem de erro correspondente será exibida.
