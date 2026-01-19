using Microsoft.AspNetCore.Mvc;
using System.Xml;

namespace Teste.Controllers
{
    public class Desconto : Controller
    {
        public IActionResult Descontar(string preço, string quantidade,  bool desconto,double desc)
        {
            double resultado = 0;
            decimal p = Convert.ToDecimal(preço);
            int q = Convert.ToInt32(quantidade);
            desc = 0.10;

            if (desconto)
            {
                resultado = Convert.ToDouble(preço) * Convert.ToDouble(quantidade);
                resultado = resultado - (resultado*desc);
            }
            else
            {
                resultado = Convert.ToDouble(preço) * Convert.ToDouble(quantidade);
            }

            ViewBag.D = Convert.ToString(resultado);
            return View();
        }
    }
}
