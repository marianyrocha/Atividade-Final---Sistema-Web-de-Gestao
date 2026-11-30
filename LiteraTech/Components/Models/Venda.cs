using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace LiteraTech.Components.Models;

public class Venda
{
    public int Id { get; set; }

    public DateTime DataVenda { get; set; } = DateTime.Now;
    
    public decimal ValorTotal { get; set; }
    
    public List<LivrosVenda> Itens { get; set; } = new();
}