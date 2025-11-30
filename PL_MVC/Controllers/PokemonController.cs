using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace PL_MVC.Controllers
{
    public class PokemonController : Controller
    {
        // GET: Pokemon
        [HttpGet]
        public async Task<ActionResult> GetAll(string name = "pikachu")
        {
            // Llamo a la capa BL
            // Asegúrate de que este nombre coincida con el de tu clase BL.Pokemon
            List<ML.Pokemon> pokemons = await BL.Pokemon.GetPokemons(100); // traemos 12 por ejemplo

            return View(pokemons);
        }


    }
}