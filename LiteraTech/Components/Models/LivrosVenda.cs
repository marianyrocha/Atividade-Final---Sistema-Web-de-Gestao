using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace LiteraTech.Components.Models;

public class LivrosVenda
{
    public int Id { get; set; }
    
    public int VendaId { get; set; }
    public Venda? Venda { get; set; }
    
    [Range(1, 1000000, ErrorMessage = "Selecione o livro")]
    public int LivroId { get; set; }
    public Livro? Livro { get; set; }
   
    [Range(1, 10000, ErrorMessage = "Informe uma quantidade válida")]
    public int Quantidade { get; set; } = 1;
    
    public decimal PrecoUnitario { get; set; }
}