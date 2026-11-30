using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace LiteraTech.Components.Models;

public class LivrosVenda
{
    public int Id { get; set; }
    
    public int VendaId { get; set; }
    public Venda? Venda { get; set; }
    
    [Range(1, int.MaxValue, ErrorMessage = "Selecione o livro")]
    public int LivroId { get; set; }
    public Livro? Livro { get; set; }
   
    [Range(1, 100, ErrorMessage = "Quantidade entre 1 e 100")]
    public int Quantidade { get; set; } = 1;
    
    public decimal PrecoUnitario { get; set; }
}