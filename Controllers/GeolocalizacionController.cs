using Geolocalización.Services;
using Microsoft.AspNetCore.Mvc;

namespace Geolocalización.Controllers
{
    public class GeolocalizacionController : Controller
    {
        private readonly GeolocalizacionService _service;
        public GeolocalizacionController()
        {
            _service = new GeolocalizacionService();
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(string ip)
        {
            if (String.IsNullOrEmpty(ip))
            {
                ViewBag.Error = "La dirección IP no puede estar vacía.";
                return View();
            }

            var resultado = await _service.ObtenerPorIp(ip);

            return View(resultado);
        }
    }
}
