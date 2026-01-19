using Microsoft.AspNetCore.Mvc;

namespace Teste.Controllers
{
    public class Calcular : Controller
    {
        public IActionResult Somar(string n1, string n2)
        {
            int n;
            n = 0;
            n = Convert.ToInt32(n1) + Convert.ToInt32(n2);

            ViewBag.R = Convert.ToString(n);

            return View();
        }
    }
}
