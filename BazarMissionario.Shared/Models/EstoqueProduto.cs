using System.ComponentModel.DataAnnotations;

namespace BazarMissionario.Shared.Models;

public class EstoqueProduto
{
    public int Id { get; set; }

    [Required]
    public int TipoProdutoId { get; set; }

    [Required]
    [StringLength(150)]
    public string Nome { get; set; } = "";

    [Range(0, int.MaxValue)]
    public int Quantidade { get; set; }

    public DateTime DataCompra { get; set; } = DateTime.Today;

    [Range(0, 999999999)]
    public decimal ValorCusto { get; set; }

    [Range(0, 999999999)]
    public decimal ValorVenda { get; set; }

    public bool Ativo { get; set; } = true;

    public TipoProduto? TipoProduto { get; set; }
}
