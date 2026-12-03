using System.ComponentModel.DataAnnotations;

namespace CadastroProdutos.Models
{
  public class Produto
  {
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do produto.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a marca do produto.")]
    public string Marca { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a quantidade.")]
    public int Quantidade { get; set; }

    [Required(ErrorMessage = "Informe o valor.")]
    [Range(typeof(decimal), "2,00", "999999999", ErrorMessage = "O valor deve ser maior que 1,99.")]
    public decimal Valor { get; set; }
  }
}