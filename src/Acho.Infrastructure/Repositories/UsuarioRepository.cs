using Acho.Application.Interfaces;
using Acho.Domain.Entities;
using Acho.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Acho.Infrastructure.Repositories;

public class UsuarioRepository(ApplicationDbContext context) : IUsuarioRepository
{
    public async Task<Usuario?> ObterPorIdAsync(Guid id)
        => await context.Usuarios.FindAsync(id);

    public async Task<Usuario?> ObterPorFirebaseUidAsync(string firebaseUid)
        => await context.Usuarios
            .FirstOrDefaultAsync(u => u.FirebaseUid == firebaseUid);

    public async Task<Usuario?> ObterPorEmailAsync(string email)
        => await context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == email);

    public async Task AdicionarAsync(Usuario usuario)
    {
        await context.Usuarios.AddAsync(usuario);
        await context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Usuario usuario)
    {
        context.Usuarios.Update(usuario);
        await context.SaveChangesAsync();
    }
}
