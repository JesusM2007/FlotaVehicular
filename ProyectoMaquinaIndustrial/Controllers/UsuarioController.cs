using Microsoft.AspNetCore.Mvc;

namespace ProyectoMaquinaIndustrial.Controllers
{
    public class UsuarioController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
