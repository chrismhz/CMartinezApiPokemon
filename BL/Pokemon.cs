using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using ML;

namespace BL
{
    public class Pokemon
    {
        private static readonly HttpClient client = new HttpClient()
        {
            BaseAddress = new Uri("https://pokeapi.co/api/v2/")
        };

        public static async Task<ML.Pokemon> GetPokemon(String name)
        {
            var response = await client.GetAsync($"pokemon/{name.ToLower()}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                // Ojo: el JSON de la API trae muchísimos campos,
                // aquí puedes mapear solo lo que necesites

                var data = JsonConvert.DeserializeObject<dynamic>(json);

                ML.Pokemon pokemon = new ML.Pokemon
                {
                    Id = data.id,
                    Name = data.name,
                    ImageUrl = data.sprites.front_default
                };

                return pokemon;
            }
            else
            {
                return null;
            }
        }

        // Método para varios Pokémon
        public static async Task<List<ML.Pokemon>> GetPokemons(int limit = 100)
        {
            var pokemons = new List<ML.Pokemon>();

            // 1. Obtener lista de nombres
            var response = await client.GetAsync($"pokemon?limit={limit}");
            if (!response.IsSuccessStatusCode) return pokemons;

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonConvert.DeserializeObject<dynamic>(json);

            // 2. Recorrer resultados y pedir detalles de cada Pokémon
            foreach (var item in data.results)
            {
                string name = item.name;

                var detail = await GetPokemon(name); // usamos el método existente
                if (detail != null)
                {
                    pokemons.Add(detail);
                }
            }

            return pokemons;
        }
    }
}
