using System.ComponentModel.DataAnnotations;

namespace BazarMissionario.Shared.Models;

public class Expositor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório")]
    [StringLength(150, ErrorMessage = "Nome deve ter no máximo 150 caracteres")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [StringLength(18, ErrorMessage = "CNPJ/CPF inválido")]
    [Display(Name = "CNPJ / CPF")]
    public string? CnpjCpf { get; set; }

    [StringLength(15)]
    [Display(Name = "CPF")]
    public string? CPF { get; set; }

    [StringLength(100)]
    [Display(Name = "Responsável")]
    public string? Responsavel { get; set; }

    [EmailAddress(ErrorMessage = "E-mail inválido")]
    [StringLength(150)]
    [Display(Name = "E-mail")]
    public string? Email { get; set; }

    [Phone(ErrorMessage = "Telefone inválido")]
    [StringLength(30)]
    [Display(Name = "Telefone")]
    public string? Telefone { get; set; }

    [StringLength(30)]
    [Display(Name = "WhatsApp")]
    public string? WhatsApp { get; set; }

    [StringLength(120)]
    [Display(Name = "Chave Pix")]
    public string? ChavePix { get; set; }

    [StringLength(200)]
    [Display(Name = "Endereço")]
    public string? Endereco { get; set; }

    [StringLength(200)]
    [Display(Name = "O que pretende expor")]
    public string? TipoProduto { get; set; }

    [Display(Name = "Percentual de contribuição")]
    [Range(0, 100)]
    public int? PercentualContribuicao { get; set; }

    [Display(Name = "Tipo de Expositor")]
    public int? TipoExpositorId { get; set; }

    [Display(Name = "Ativo")]
    public bool Ativo { get; set; } = true;

    [Display(Name = "Data de Cadastro")]
    public DateTime DataCadastro { get; set; } = DateTime.Now;

    [StringLength(600)]
    [Display(Name = "Observações")]
    public string? Observacoes { get; set; }

    public TipoExpositor? TipoExpositor { get; set; }
}
