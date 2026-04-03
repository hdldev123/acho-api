using Acho.Domain.Entities;

namespace Acho.Application.Interfaces;

public interface ILojaRepository
{
    Task<IEnumerable<Loja>> ObterTodasAsync();
    Task<Loja?> ObterPorIdAsync(Guid id);
    Task<IEnumerable<Loja>> ObterPorCategoriaAsync(int categoria);
    Task<IEnumerable<Loja>> BuscarPorNomeAsync(string nome);
    Task AdicionarAsync(Loja loja);
    Task AtualizarAsync(Loja loja);
    Task RemoverAsync(Guid id);
}
