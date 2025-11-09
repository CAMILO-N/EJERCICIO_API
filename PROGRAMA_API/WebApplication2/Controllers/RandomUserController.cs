using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Mvc;
using ApiRestRandomUser.Models;

namespace ApiRestRandomUser.Controllers
{
    public class RandomUserController : Controller
    {
        private static List<User> usuarios = new List<User>();

        private readonly string apiUrl = "https://randomuser.me/api/";

        // Página principal del simulador
        public async Task<ActionResult> Index()
        {
            // Cargar 5 usuarios la primera vez
            if (!usuarios.Any())
            {
                usuarios = await ObtenerUsuarios(5);
            }

            return View(usuarios);
        }

        // Método que trae N usuarios de la API
        private async Task<List<User>> ObtenerUsuarios(int cantidad)
        {
            using (var client = new HttpClient())
            {
                var response = await client.GetAsync(apiUrl + "?results=" + cantidad);

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject<RandomUserResponse>(json);
                    return data.results;
                }
            }

            return new List<User>();
        }

        // AGREGAR 1 usuario
        public async Task<ActionResult> Agregar()
        {
            var nuevo = await ObtenerUsuarios(1);

            if (nuevo.Any())
                usuarios.Add(nuevo.First());

            return RedirectToAction("Index");
        }

        // BORRAR usuario por índice (usa id para que la ruta funcione)
        public ActionResult Borrar(int id)
        {
            if (id >= 0 && id < usuarios.Count)
                usuarios.RemoveAt(id);

            return RedirectToAction("Index");
        }
    }
}
