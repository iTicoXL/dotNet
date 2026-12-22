using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

class Usuario // estrutura que mapeia o retorno da API 
{
    public int Id {get; set;}
    public string Name {get; set;} = "";
    public string Email {get; set;} = "";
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
    Console.Write("\n");
}
    }
}