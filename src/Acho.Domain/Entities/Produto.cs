namespace Acho.Domain.Entities;

public class Produto
{
    public Guid Id { get; set; }
    public Guid LojaId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public string ImagemUrl { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public bool Disponivel { get; set; } = true;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime? DataAtualizacao { get; set; }

    public Loja Loja { get; set; } = null!;
}
