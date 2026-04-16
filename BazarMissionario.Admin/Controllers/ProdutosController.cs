using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BazarMissionario.Admin.Controllers;

[Authorize]
public class ProdutosController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
