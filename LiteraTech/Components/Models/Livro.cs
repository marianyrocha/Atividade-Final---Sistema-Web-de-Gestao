using System.ComponentModel.DataAnnotations;
namespace LiteraTech.Components.Models;

public class Livro
{
    public int Id { get; set; }
    
    [Required(ErrorMessage = "Informe o título")]
    [StringLength(150, ErrorMessage = "Máximo de 150 caracteres")]
    public string Titulo { get; set; } = "";
   
    [Required(ErrorMessage = "Informe o autor")]
    public string Autor { get; set; } = "";
    
    
    [Range(1, 1000000, ErrorMessage = "Selecione o gênero")]
    public int GeneroLiterarioId { get; set; }
    public Genero? GeneroLiterario { get; set; }
    
    
    [Url(ErrorMessage = "Informe um link válido")]
    public string? CapaUrl { get; set; }
    
    [Range(0, 10000, ErrorMessage = "Quantidade inválida")]
    public int Quantidade { get; set; }
    
    [Range(0.01, 100000.00, ErrorMessage = "Preço inválida")]
    public decimal Preco { get; set; }
    
    public List<LivrosVenda> Itens { get; set; } = new();
}

