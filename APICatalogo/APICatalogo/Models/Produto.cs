namespace APICatalogo.Models;

using APICatalogo.Validations;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Text.Json.Serialization;

[Table("Produtos")]
public class Produto : IValidatableObject
{
    [Key]
    public int ProdutoId { get; set; }
    [Required()]
    [StringLength(80)]
    //é melhor mas atende apenas validações unicas para cada atributo
    [PrimeiraLetraMaiuscula]
    public string? Nome { get; set; }
    [Required]
    [StringLength(300)]
    public string? Descricao { get; set; }
    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Preco { get; set; }
    [Required]
    [StringLength(300)]
    public string? ImagemUrl { get; set; }
    public float Estoque { get; set; }
    public DateTime DataCadastro { get; set; }
    public int CategoriaId { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
    public Categoria? Categoria { get; set; }

    //eu pessoalmente acho pior (mais feio e menos organizado) mas serve para quando for preciso considerar
    //um atributo na validação de outro
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrEmpty(this.Nome))
        {
            var primeiraLetra = this.Nome[0].ToString();
            if( primeiraLetra != primeiraLetra.ToUpper())
            {
                yield return new ValidationResult("Aprimeira letra deve ser maiuscula", new[] { nameof(this.Nome) });
            }
        }
    }
}
