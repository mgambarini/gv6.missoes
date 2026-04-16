using System.ComponentModel.DataAnnotations;

namespace BazarMissionario.Admin.Models;

public class TipoExpositorItem
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Descricao { get; set; } = "";

    [Required]
    [StringLength(60)]
    public string Classificacao { get; set; } = "";
}
