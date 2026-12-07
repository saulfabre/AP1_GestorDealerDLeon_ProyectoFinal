namespace DLeon.Data.Models;

public class MensajeChat
{
    public int MensajeChatId { get; set; }
    public int ConversacionId { get; set; }
    public Conversacion Conversacion { get; set; } = null!;
    public string RemitenteId { get; set; } = string.Empty;
    public string Contenido { get; set; } = string.Empty;
    public DateTime EnviadoEnUtc { get; set; } = DateTime.UtcNow;
}
