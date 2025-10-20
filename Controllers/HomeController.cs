using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TP07_AhorcadORTZielSiro.Models;

namespace TP07_AhorcadORTZielSiro.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewBag.Jugadores = new List<Usuario>();
        return View();
        }

        [HttpPost]
        public IActionResult Comenzar(string username, int dificultad)
        {
            Juego juego = new Juego();
            juego.InicializarJuego(username, dificultad);

            ViewBag.Username = username;
            ViewBag.Palabra = juego.PalabraActual;
            
            return View("Juego");
        }

        [HttpPost]
        public IActionResult FinJuego(int intentos)
        {
            return RedirectToAction("Index");
        }
    }
