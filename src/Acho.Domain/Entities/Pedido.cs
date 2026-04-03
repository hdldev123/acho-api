using Acho.Domain.Enums;

namespace Acho.Domain.Entities;

public class Pedido
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public Guid LojaId { get; set; }
    public StatusPedido Status { get; set; } = StatusPedido.Pendente;
    public decimal SubTotal { get; set; }
    public decimal TaxaEntrega { get; set; }
    public decimal ValorTotal { get; set; }
    public string EnderecoEntrega { get; set; } = string.Empty;
    public FormaPagamento FormaPagamento { get; set; }
    public string? Observacao { get; set; }
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime? DataAtualizacao { get; set; }

    public Usuario Usuario { get; set; } = null!;
    public Loja Loja { get; set; } = null!;
    public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();
}
