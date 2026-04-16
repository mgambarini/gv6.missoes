namespace BazarMissionario.Admin.Models;

public class VendaCaixaViewModel
{
    public int? CampanhaId { get; set; }
    public List<VendaCarrinhoItem> Itens { get; set; } = new();
    public decimal Total => Itens.Sum(i => i.Total);
}
