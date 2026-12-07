namespace DLeon.Services.Chat;

public sealed record ContactoChatDto(string UsuarioId, string Nombre, string? ImagenPerfil, bool Conectado, int NoLeidos,
    int? ConversacionId = null, DateTime? UltimoMensajeUtc = null);
public sealed record MensajeChatDto(int MensajeId, int ConversacionId, string RemitenteId, string Contenido, DateTime EnviadoEnUtc);
public sealed record ConversacionChatDto(int ConversacionId, ContactoChatDto Contacto, IReadOnlyList<MensajeChatDto> Mensajes);
