using System.ComponentModel.DataAnnotations;

namespace BazarMissionario.Shared.Models;

public class Evento
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome do Evento é obrigatório")]
    [StringLength(150)]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Data de Início")]
    public DateTime? DataInicio { get; set; }

    [Display(Name = "Data de Término")]
    public DateTime? DataFim { get; set; }

    [Display(Name = "Tipo de Evento")]
    public int? TipoEventoId { get; set; }

    public TipoEvento? TipoEvento { get; set; }

    public bool Ativo { get; set; } = true;
}
