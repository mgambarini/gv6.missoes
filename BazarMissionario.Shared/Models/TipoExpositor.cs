using System.ComponentModel.DataAnnotations;

namespace BazarMissionario.Shared.Models;

public class TipoExpositor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Descrição é obrigatória")]
    [StringLength(80)]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;
}
