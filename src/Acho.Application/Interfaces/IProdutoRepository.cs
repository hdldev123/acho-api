using Acho.Domain.Entities;

namespace Acho.Application.Interfaces;

public interface IProdutoRepository
{
    Task<IEnumerable<Produto>> ObterPorLojaAsync(Guid lojaId);
    Task<Produto?> ObterPorIdAsync(Guid id);
    Task AdicionarAsync(Produto produto);
    Task AtualizarAsync(Produto produto);
    Task RemoverAsync(Guid id);
}
