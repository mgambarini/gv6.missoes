using System.ComponentModel.DataAnnotations;

namespace BazarMissionario.Shared.Models;

public class TipoEvento
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Descrição é obrigatória")]
    [StringLength(100)]
    [Display(Name = "Descrição")]
    public string Descricao { get; set; } = string.Empty;

    public bool Ativo { get; set; } = true;
}
