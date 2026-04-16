namespace BazarMissionario.Admin.Models;

public class VendaCarrinhoItem
{
    public int EstoqueProdutoId { get; set; }
    public string TipoProduto { get; set; } = "";
    public string Produto { get; set; } = "";
    public int Quantidade { get; set; }
    public decimal ValorUnitario { get; set; }
    public decimal Total => Quantidade * ValorUnitario;
}
