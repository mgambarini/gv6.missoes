using System.ComponentModel.DataAnnotations;

namespace BazarMissionario.Shared.Models;

public class TipoProduto
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Descricao { get; set; } = "";

    public bool Ativo { get; set; } = true;
}
