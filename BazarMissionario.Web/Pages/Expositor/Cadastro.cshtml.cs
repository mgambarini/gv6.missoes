using System.ComponentModel.DataAnnotations;
using BazarMissionario.Shared.Data;
using ExpositorEntity = BazarMissionario.Shared.Models.Expositor;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BazarMissionario.Web.Pages.Expositor;

public class CadastroModel : PageModel
{
    private readonly AppDbContext _db;

    public CadastroModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var expositor = new ExpositorEntity
        {
            Nome = Input.Nome,
		    CPF = Input.CPF,
            WhatsApp = Input.WhatsApp,
            Email = Input.Email,
		    ChavePix = Input.ChavePix,
            TipoProduto = Input.TipoProduto,
            PercentualContribuicao = Input.PercentualContribuicao,
            Observacoes = Input.Observacoes,
            Ativo = true,
            DataCadastro = DateTime.Now
        };

        _db.Expositores.Add(expositor);
        _db.SaveChanges();

        TempData["CadastroNome"] = Input.Nome;
        return RedirectToPage("Obrigado");
    }

    public sealed class InputModel
    {
        [Display(Name = "Nome do expositor(a)")]
        [Required(ErrorMessage = "Informe seu nome.")]
        [StringLength(120, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string Nome { get; set; } = "";

        [Display(Name = "CPF do expositor(a)")]
        [Required(ErrorMessage = "Informe seu Cpf.")]
        [StringLength(15, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string CPF { get; set; } = "";
		
        [Display(Name = "WhatsApp")]
        [Required(ErrorMessage = "Informe seu WhatsApp.")]
        [StringLength(30, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string WhatsApp { get; set; } = "";

        [Display(Name = "E-mail")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(150, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string? Email { get; set; }
	
        [Display(Name = "Chave Pix")]
        [EmailAddress(ErrorMessage = "Informe a Chave Pix válida.")]
        [StringLength(120, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string? ChavePix { get; set; }	

        [Display(Name = "O que você pretende expor?")]
        [Required(ErrorMessage = "Conte para nós o tipo de produto.")]
        [StringLength(200, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string TipoProduto { get; set; } = "";

        [Display(Name = "Percentual de contribuição")]
        [Required(ErrorMessage = "Selecione o percentual de contribuição.")]
        [Range(35, 100, ErrorMessage = "Selecione um percentual válido.")]
        public int PercentualContribuicao { get; set; } = 35;

        [Display(Name = "Observações")]
        [StringLength(600, ErrorMessage = "Use no máximo {1} caracteres.")]
        public string? Observacoes { get; set; }
    }
}
