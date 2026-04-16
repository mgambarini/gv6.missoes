using System.ComponentModel.DataAnnotations;

namespace BazarMissionario.Admin.Models;

public class EstoqueCompraViewModel
{
    public int? Id { get; set; }

    [Required]
    public int TipoProdutoId { get; set; }

    [Required]
    [StringLength(150)]
    public string Nome { get; set; } = "";

    public int EstoqueAtual { get; set; }

    [Range(0, int.MaxValue)]
    public int QuantidadeCompra { get; set; }

    public DateTime DataCompra { get; set; } = DateTime.Today;

    [Range(0, 999999999)]
    public decimal ValorCusto { get; set; }

    [Range(0, 999999999)]
    public decimal ValorVenda { get; set; }

    public bool Ativo { get; set; } = true;
}
