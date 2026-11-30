using LiteraTech.Components.Models;
using Microsoft.EntityFrameworkCore;

namespace LiteraTech.Data;

public class LivrariaContext : DbContext
{
    public LivrariaContext(DbContextOptions<LivrariaContext> options) : base(options) {}
    
    public DbSet<Genero> Generos => Set<Genero>();
    public DbSet<Livro> Livro => Set<Livro>();
    public DbSet<Venda> Vendas => Set<Venda>();
    public DbSet<LivrosVenda> LivrosVenda => Set<LivrosVenda>();

}