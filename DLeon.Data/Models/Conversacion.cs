namespace DLeon.Data.Models;

public class Conversacion
{
    public int ConversacionId { get; set; }
    public string ClavePrivada { get; set; } = string.Empty;
    public DateTime CreadaEnUtc { get; set; } = DateTime.UtcNow;
    public ICollection<ParticipanteConversacion> Participantes { get; set; } = [];
    public ICollection<MensajeChat> Mensajes { get; set; } = [];
}
