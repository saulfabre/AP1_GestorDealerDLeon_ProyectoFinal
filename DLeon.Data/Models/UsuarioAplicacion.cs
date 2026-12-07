using Microsoft.AspNetCore.Identity;

namespace DLeon.Data.Models;

public class UsuarioAplicacion : IdentityUser
{
    public string? ImagenPerfil { get; set; }
}
