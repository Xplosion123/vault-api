using Microsoft.AspNetCore.Mvc;

namespace Vault.Models
{
    public class Usuario : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
