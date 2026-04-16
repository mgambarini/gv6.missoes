using System.ComponentModel.DataAnnotations;

namespace BazarMissionario.Shared.Models;

public class VendaItem
{
    public int Id { get; set; }

    [Required]
    public int VendaId { get; set; }

    [Required]
    public int EstoqueProdutoId { get; set; }

    [Required]
    [StringLength(120)]
    public string TipoProdutoDescricao { get; set; } = "";

    [Required]
    [StringLength(150)]
    public string ProdutoNome { get; set; } = "";

    [Range(1, int.MaxValue)]
    public int Quantidade { get; set; }

    [Range(0, 999999999)]
    public decimal ValorUnitario { get; set; }

    [Range(0, 999999999)]
    public decimal ValorTotal { get; set; }

    public Venda? Venda { get; set; }
    public EstoqueProduto? EstoqueProduto { get; set; }
}
