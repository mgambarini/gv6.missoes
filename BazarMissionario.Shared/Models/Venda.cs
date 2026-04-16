using System.ComponentModel.DataAnnotations;

namespace BazarMissionario.Shared.Models;

public class Venda
{
    public int Id { get; set; }

    public DateTime DataVenda { get; set; } = DateTime.Now;

    [Range(0, 999999999)]
    public decimal Total { get; set; }

    public bool Cancelada { get; set; }

    public int? CampanhaId { get; set; }
    public Campanha? Campanha { get; set; }

    public List<VendaItem> Itens { get; set; } = new();
}
