using System.ComponentModel.DataAnnotations;

namespace CadastroProdutos.Models
{
  public class Produto
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do produto.")]
    [StringLength(50, ErrorMessage = "O nome deve ter no máximo 50 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a marca do produto.")]
    [StringLength(30, ErrorMessage = "A marca deve ter no máximo 30 caracteres.")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a quantidade.")]
    public int Quantidade { get; set; }

    [Required(ErrorMessage = "Informe o valor.")]
    [Range(typeof(decimal), "2,00", "999999999", ErrorMessage = "O valor deve ser maior que 1,99.")]
    public decimal Valor { get; set; }
  }
}