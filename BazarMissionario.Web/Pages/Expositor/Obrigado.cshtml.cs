using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BazarMissionario.Web.Pages.Expositor;

public class ObrigadoModel : PageModel
{
    public string Nome { get; private set; } = "Expositor(a)";

    public void OnGet()
    {
        if (TempData["CadastroNome"] is string nome && !string.IsNullOrWhiteSpace(nome))
        {
            Nome = nome;
        }
    }
}
