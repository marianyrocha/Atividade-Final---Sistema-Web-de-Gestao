namespace LiteraTech.Components.Models;
using System.ComponentModel.DataAnnotations;

public class Genero
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome")]
    [StringLength(50, ErrorMessage = "Máximo de 50 caracteres")]
    public string Nome { get; set; } = "";
    
    public List<Livro> Livros { get; set; } = new();

}