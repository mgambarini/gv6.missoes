using System.ComponentModel.DataAnnotations;

namespace BazarMissionario.Shared.Models;

public class CampanhaProduto
{
    public int Id { get; set; }

    public int CampanhaId { get; set; }
    public Campanha? Campanha { get; set; }

    [Required(ErrorMessage = "Produto é obrigatório")]
    [Display(Name = "Produto")]
    public int EstoqueProdutoId { get; set; }
    public EstoqueProduto? EstoqueProduto { get; set; }

    [Required(ErrorMessage = "Quantidade liberada é obrigatória")]
    [Range(1, 10000)]
    [Display(Name = "Qtd. Liberada")]
    public int QuantidadeLiberada { get; set; }
}
