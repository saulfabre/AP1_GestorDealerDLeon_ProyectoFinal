namespace DLeon.Data.Models;

public class ParticipanteConversacion
{
    public int ParticipanteConversacionId { get; set; }
    public int ConversacionId { get; set; }
    public Conversacion Conversacion { get; set; } = null!;
    public string UsuarioId { get; set; } = string.Empty;
    public DateTime? LeidoHastaUtc { get; set; }
}
