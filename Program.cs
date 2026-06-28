using System.Text.Json;

HttpClient client = new HttpClient();

string url = "https://pokeapi.co/api/v2/pokemon";

Console.WriteLine("Getting Pokemon data...");
Console.WriteLine();

string response = await client.GetStringAsync(url);

PokemonResponse? pokemonResponse = JsonSerializer.Deserialize<PokemonResponse>(response);

if (pokemonResponse != null)
{
    foreach (Pokemon pokemon in pokemonResponse.results)
    {
        Console.WriteLine($"Name: {pokemon.name}");
        Console.WriteLine($"URL: {pokemon.url}");
        Console.WriteLine();
    }
}
else
{
    Console.WriteLine("No data was found.");
}

public class Pokemon
{
    public string name { get; set; } = "";
    public string url { get; set; } = "";
}

public class PokemonResponse
{
    public List<Pokemon> results { get; set; } = new();
}