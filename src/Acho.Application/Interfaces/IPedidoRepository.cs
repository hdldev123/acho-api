using Acho.Domain.Entities;

namespace Acho.Application.Interfaces;

public interface IPedidoRepository
{
    Task<IEnumerable<Pedido>> ObterPorUsuarioAsync(Guid usuarioId);
    Task<Pedido?> ObterPorIdAsync(Guid id);
    Task AdicionarAsync(Pedido pedido);
    Task AtualizarStatusAsync(Guid id, int status);
}
