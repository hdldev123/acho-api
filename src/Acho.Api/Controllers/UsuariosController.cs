using System.Security.Claims;
using Acho.Application.Interfaces;
using Acho.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Acho.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController(IUsuarioRepository usuarioRepository) : ControllerBase
{
    [Authorize]
    [HttpGet("meu-perfil")]
    public async Task<IActionResult> MeuPerfil()
    {
        var firebaseUid = User.FindFirst("sub")?.Value; // Supabase usa 'sub' para o user ID

        if (string.IsNullOrEmpty(firebaseUid))
            return Unauthorized();

        var usuario = await usuarioRepository.ObterPorFirebaseUidAsync(firebaseUid);

        if (usuario is null)
        {
            var email = User.FindFirst("email")?.Value ?? string.Empty; // Claim 'email' no Supabase

            usuario = new Usuario
            {
                Id = Guid.NewGuid(),
                FirebaseUid = firebaseUid, // Mantendo o nome do campo, mas agora é o Supabase UID
                Email = email
            };

            await usuarioRepository.AdicionarAsync(usuario);
        }

        return Ok(usuario);
    }
}
