using DLeon.Data.Context;
using DLeon.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DLeon.Services.Chat;

public sealed class ChatService(IDbContextFactory<Contexto> factory, UserManager<UsuarioAplicacion> users)
{
    public async Task<IReadOnlyList<ContactoChatDto>> GetContactsAsync(string currentUserId, Func<string, bool> isOnline, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var candidates = await users.Users.AsNoTracking()
            .Where(user => user.Id != currentUserId)
            .OrderBy(user => user.UserName)
            .Select(user => new { user.Id, user.UserName, user.Email, user.ImagenPerfil, user.LockoutEnd })
            .ToListAsync(cancellationToken);
        var contacts = candidates.Where(user => user.LockoutEnd is null || user.LockoutEnd <= DateTimeOffset.UtcNow).ToList();

        var conversations = await db.ParticipantesConversacion.AsNoTracking()
            .Where(participant => participant.UsuarioId == currentUserId)
            .Select(participant => new { participant.ConversacionId, participant.LeidoHastaUtc,
                OtherId = db.ParticipantesConversacion.Where(other => other.ConversacionId == participant.ConversacionId && other.UsuarioId != currentUserId).Select(other => other.UsuarioId).FirstOrDefault() })
            .ToListAsync(cancellationToken);
        var conversationIds = conversations.Select(item => item.ConversacionId).ToList();
        var lastByConversation = await db.MensajesChat.AsNoTracking()
            .Where(message => conversationIds.Contains(message.ConversacionId))
            .GroupBy(message => message.ConversacionId)
            .Select(group => new { ConversacionId = group.Key, Ultimo = group.Max(message => message.EnviadoEnUtc) })
            .ToDictionaryAsync(item => item.ConversacionId, item => item.Ultimo, cancellationToken);

        var unreadByUser = new Dictionary<string, int>();
        var conversationByUser = new Dictionary<string, int>();
        foreach (var conversation in conversations.Where(item => item.OtherId != null))
        {
            var unread = await db.MensajesChat.AsNoTracking().CountAsync(message =>
                message.ConversacionId == conversation.ConversacionId && message.RemitenteId == conversation.OtherId &&
                (conversation.LeidoHastaUtc == null || message.EnviadoEnUtc > conversation.LeidoHastaUtc), cancellationToken);
            unreadByUser[conversation.OtherId!] = unread;
            conversationByUser[conversation.OtherId!] = conversation.ConversacionId;
        }

        // Most recent conversation first; people you have never written to go last, alphabetically.
        return contacts.Select(user =>
            {
                int? conversationId = conversationByUser.TryGetValue(user.Id, out var id) ? id : null;
                DateTime? last = conversationId is int cid && lastByConversation.TryGetValue(cid, out var at) ? at : null;
                return new ContactoChatDto(user.Id, user.UserName ?? user.Email ?? "Usuario", user.ImagenPerfil,
                    isOnline(user.Id), unreadByUser.GetValueOrDefault(user.Id), conversationId, last);
            })
            .OrderByDescending(contact => contact.UltimoMensajeUtc ?? DateTime.MinValue)
            .ThenBy(contact => contact.Nombre, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public async Task<ConversacionChatDto> OpenConversationAsync(string currentUserId, string otherUserId, Func<string, bool> isOnline, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(otherUserId) || currentUserId == otherUserId)
            throw new InvalidOperationException("Selecciona otro usuario para iniciar una conversación.");

        var other = await users.FindByIdAsync(otherUserId);
        if (other is null || (other.LockoutEnd is not null && other.LockoutEnd > DateTimeOffset.UtcNow))
            throw new InvalidOperationException("El usuario no está disponible.");

        var key = string.CompareOrdinal(currentUserId, otherUserId) < 0 ? $"{currentUserId}|{otherUserId}" : $"{otherUserId}|{currentUserId}";
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var conversation = await db.Conversaciones.SingleOrDefaultAsync(item => item.ClavePrivada == key, cancellationToken);
        if (conversation is null)
        {
            conversation = new Conversacion { ClavePrivada = key };
            conversation.Participantes.Add(new ParticipanteConversacion { UsuarioId = currentUserId });
            conversation.Participantes.Add(new ParticipanteConversacion { UsuarioId = otherUserId });
            db.Conversaciones.Add(conversation);
            try { await db.SaveChangesAsync(cancellationToken); }
            catch (DbUpdateException)
            {
                await db.DisposeAsync();
                await using var retry = await factory.CreateDbContextAsync(cancellationToken);
                conversation = await retry.Conversaciones.SingleAsync(item => item.ClavePrivada == key, cancellationToken);
                return await LoadAsync(retry, conversation, currentUserId, other, isOnline, cancellationToken);
            }
        }

        return await LoadAsync(db, conversation, currentUserId, other, isOnline, cancellationToken);
    }

    public async Task<MensajeChatDto> SendAsync(string currentUserId, int conversationId, string content, CancellationToken cancellationToken = default)
    {
        content = content.Trim();
        if (content.Length is 0 or > 4000) throw new InvalidOperationException("El mensaje debe tener entre 1 y 4000 caracteres.");

        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var isParticipant = await db.ParticipantesConversacion.AnyAsync(item => item.ConversacionId == conversationId && item.UsuarioId == currentUserId, cancellationToken);
        if (!isParticipant) throw new UnauthorizedAccessException("No tienes acceso a esta conversación.");

        var message = new MensajeChat { ConversacionId = conversationId, RemitenteId = currentUserId, Contenido = content, EnviadoEnUtc = DateTime.UtcNow };
        db.MensajesChat.Add(message);
        await db.SaveChangesAsync(cancellationToken);
        return new(message.MensajeChatId, message.ConversacionId, message.RemitenteId, message.Contenido, message.EnviadoEnUtc);
    }

    public async Task MarkReadAsync(string currentUserId, int conversationId, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        var participant = await db.ParticipantesConversacion.SingleOrDefaultAsync(item => item.ConversacionId == conversationId && item.UsuarioId == currentUserId, cancellationToken)
            ?? throw new UnauthorizedAccessException("No tienes acceso a esta conversación.");
        participant.LeidoHastaUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<string>> GetConversationParticipantsAsync(int conversationId, CancellationToken cancellationToken = default)
    {
        await using var db = await factory.CreateDbContextAsync(cancellationToken);
        return await db.ParticipantesConversacion.AsNoTracking().Where(item => item.ConversacionId == conversationId)
            .Select(item => item.UsuarioId).ToListAsync(cancellationToken);
    }

    private static async Task<ConversacionChatDto> LoadAsync(Contexto db, Conversacion conversation, string currentUserId,
        UsuarioAplicacion other, Func<string, bool> isOnline, CancellationToken cancellationToken)
    {
        var participant = await db.ParticipantesConversacion.SingleAsync(item => item.ConversacionId == conversation.ConversacionId && item.UsuarioId == currentUserId, cancellationToken);
        participant.LeidoHastaUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        var messages = await db.MensajesChat.AsNoTracking().Where(item => item.ConversacionId == conversation.ConversacionId)
            .OrderBy(item => item.EnviadoEnUtc).Select(item => new MensajeChatDto(item.MensajeChatId, item.ConversacionId, item.RemitenteId, item.Contenido, item.EnviadoEnUtc))
            .ToListAsync(cancellationToken);
        var contact = new ContactoChatDto(other.Id, other.UserName ?? other.Email ?? "Usuario", other.ImagenPerfil, isOnline(other.Id), 0,
            conversation.ConversacionId, messages.Count == 0 ? null : messages[^1].EnviadoEnUtc);
        return new(conversation.ConversacionId, contact, messages);
    }
}
