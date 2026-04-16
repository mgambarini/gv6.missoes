using System.ComponentModel.DataAnnotations;

namespace BazarMissionario.Shared.Models;

public class Campanha
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome ou Código da Campanha é obrigatório")]
    [StringLength(100)]
    [Display(Name = "Código / Nome")]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Evento")]
    public int? EventoId { get; set; }
    public Evento? Evento { get; set; }

    public bool Ativo { get; set; } = true;

    [Display(Name = "Data de Cadastro")]
    public DateTime DataCadastro { get; set; } = DateTime.Now;

    public List<CampanhaProduto> Produtos { get; set; } = new();
}
