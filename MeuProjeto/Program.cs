using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

class Usuario // estrutura que mapeia o retorno da API 
{
    public int Id {get; set;}
    public string Name {get; set;} = ""; //cria o campo name com o valor fixo em null caso nao ache nada
    public string Email {get; set;} = "";
    public string Username {get; set;} = "";
    public Endereco Address {get; set;} = new(); //cria o objeto do endereço dentro de user
}

class Endereco //estrutura do endereço
{
    public string City {get; set; } = "";
}
class Programa // classe principaç
{
static async Task Main() //função principal do programa
    {
        Console.WriteLine("\nChamando API teste:...\n\n");

        using HttpClient client = new HttpClient(); // n sei
        string endpointTeste = "https://jsonplaceholder.typicode.com/users/1"; //define endpoint

        HttpResponseMessage respostaAPI = await client.GetAsync(endpointTeste); //faz a chamada pro endpoint
        respostaAPI.EnsureSuccessStatusCode(); //garante que a requisição deu OK
        
        string json = await respostaAPI.Content.ReadAsStringAsync(); // transforma response em json?
        var options = new JsonSerializerOptions // define config dos json
        {
            PropertyNameCaseInsensitive = true, //retira o caseSensitive do mapeamento
            TypeInfoResolver = new DefaultJsonTypeInfoResolver()
        };

Usuario? usuario = JsonSerializer.Deserialize<Usuario>(json, options);
Console.WriteLine("Desserialização concluída!\n");

if (usuario == null)
{
    Console.WriteLine("O usuário retornou nulo!");
}
else
{ //coloca na tela dados do usuario
    Console.WriteLine("Nome: " + usuario.Name); 
    Console.WriteLine("Email: " + usuario.Email);
    Console.WriteLine("Username: " + usuario.Username);
    Console.WriteLine("Cidade: " + usuario.Address.City); // address tá dentro de user
    Console.Write("\n");
}
    }
}

/* Retorno API
{
    "id": 1,
    "name": "Leanne Graham",
    "username": "Bret",
    "email": "Sincere@april.biz",
    "address": {
        "street": "Kulas Light",
        "suite": "Apt. 556",
        "city": "Gwenborough",
        "zipcode": "92998-3874",
        "geo": {
            "lat": "-37.3159",
            "lng": "81.1496"
        }
    },
    "phone": "1-770-736-8031 x56442",
    "website": "hildegard.org",
    "company": {
        "name": "Romaguera-Crona",
        "catchPhrase": "Multi-layered client-server neural-net",
        "bs": "harness real-time e-markets"
    }
} */ 