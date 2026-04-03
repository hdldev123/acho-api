using Acho.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Acho.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Loja> Lojas => Set<Loja>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Usuario
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.FirebaseUid).HasMaxLength(128).IsRequired();
            entity.HasIndex(u => u.FirebaseUid).IsUnique();
            entity.Property(u => u.Nome).HasMaxLength(150).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(256).IsRequired();
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Telefone).HasMaxLength(20);
            entity.Property(u => u.Endereco).HasMaxLength(300);
            entity.Property(u => u.Bairro).HasMaxLength(100);
            entity.Property(u => u.Cidade).HasMaxLength(100);
        });

        // Loja
        modelBuilder.Entity<Loja>(entity =>
        {
            entity.HasKey(l => l.Id);
            entity.Property(l => l.Nome).HasMaxLength(200).IsRequired();
            entity.Property(l => l.Descricao).HasMaxLength(500);
            entity.Property(l => l.Endereco).HasMaxLength(300);
            entity.Property(l => l.Bairro).HasMaxLength(100);
            entity.Property(l => l.Cidade).HasMaxLength(100);
            entity.Property(l => l.Telefone).HasMaxLength(20);
            entity.Property(l => l.TaxaEntrega).HasColumnType("decimal(10,2)");

            entity.HasMany(l => l.Produtos)
                  .WithOne(p => p.Loja)
                  .HasForeignKey(p => p.LojaId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // Produto
        modelBuilder.Entity<Produto>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nome).HasMaxLength(200).IsRequired();
            entity.Property(p => p.Descricao).HasMaxLength(500);
            entity.Property(p => p.Preco).HasColumnType("decimal(10,2)").IsRequired();
            entity.Property(p => p.Categoria).HasMaxLength(100);
        });

        // Pedido
        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.SubTotal).HasColumnType("decimal(10,2)");
            entity.Property(p => p.TaxaEntrega).HasColumnType("decimal(10,2)");
            entity.Property(p => p.ValorTotal).HasColumnType("decimal(10,2)");
            entity.Property(p => p.EnderecoEntrega).HasMaxLength(300).IsRequired();
            entity.Property(p => p.Observacao).HasMaxLength(500);

            entity.HasOne(p => p.Usuario)
                  .WithMany(u => u.Pedidos)
                  .HasForeignKey(p => p.UsuarioId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(p => p.Loja)
                  .WithMany(l => l.Pedidos)
                  .HasForeignKey(p => p.LojaId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(p => p.Itens)
                  .WithOne(i => i.Pedido)
                  .HasForeignKey(i => i.PedidoId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // ItemPedido
        modelBuilder.Entity<ItemPedido>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.Property(i => i.NomeProduto).HasMaxLength(200).IsRequired();
            entity.Property(i => i.PrecoUnitario).HasColumnType("decimal(10,2)");
            entity.Property(i => i.Observacao).HasMaxLength(300);
            entity.Ignore(i => i.Subtotal);

            entity.HasOne(i => i.Produto)
                  .WithMany()
                  .HasForeignKey(i => i.ProdutoId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
