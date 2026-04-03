using Acho.Domain.Enums;

namespace Acho.Domain.Entities;

public class Loja
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public CategoriaLoja Categoria { get; set; }
    public string ImagemUrl { get; set; } = string.Empty;
    public string Endereco { get; set; } = string.Empty;
    public string Bairro { get; set; } = string.Empty;
    public string Cidade { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string HorarioAbertura { get; set; } = string.Empty;
    public string HorarioFechamento { get; set; } = string.Empty;
    public double Avaliacao { get; set; }
    public int TempoEntregaMinutos { get; set; }
    public decimal TaxaEntrega { get; set; }
    public bool Ativa { get; set; } = true;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime? DataAtualizacao { get; set; }

    public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
