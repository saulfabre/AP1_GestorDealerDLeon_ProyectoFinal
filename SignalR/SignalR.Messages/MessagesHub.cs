using System.Security.Claims;
using DLeon.Services.Chat;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using SignalR.Shared;

namespace SignalR.Messages;

[Authorize]
public sealed class MessagesHub(ChatService chat, PresenceTracker presence, ILogger<MessagesHub> logger) : Microsoft.AspNetCore.SignalR.Hub
{
    private string UserId => Context.User?.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? throw new HubException("Se requiere iniciar sesión.");

    public Task<IReadOnlyList<ContactoChatDto>> GetContacts() => chat.GetContactsAsync(UserId, presence.IsOnline, Context.ConnectionAborted);

    public Task<ConversacionChatDto> OpenConversation(string userId) =>
        chat.OpenConversationAsync(UserId, userId, presence.IsOnline, Context.ConnectionAborted);

    public async Task SendMessage(int conversationId, string content)
    {
        var message = await chat.SendAsync(UserId, conversationId, content, Context.ConnectionAborted);
        var recipients = await chat.GetConversationParticipantsAsync(conversationId, Context.ConnectionAborted);
        foreach (var userId in recipients)
            await Clients.User(userId).SendAsync(MensajesSignalR.RecibirMensaje, message, Context.ConnectionAborted);
    }

    // Relays "is typing" to the other participants only; the sender must belong to the conversation.
    public async Task Typing(int conversationId, bool isTyping)
    {
        var me = UserId;
        var participants = await chat.GetConversationParticipantsAsync(conversationId, Context.ConnectionAborted);
        if (!participants.Contains(me)) throw new HubException("No tienes acceso a esta conversación.");
        var others = participants.Where(id => id != me).ToList();
        if (others.Count > 0)
            await Clients.Users(others).SendAsync(MensajesSignalR.Escribiendo, conversationId, me, isTyping, Context.ConnectionAborted);
    }

    public Task MarkRead(int conversationId) => chat.MarkReadAsync(UserId, conversationId, Context.ConnectionAborted);

    public override async Task OnConnectedAsync()
    {
        var userId = UserId;
        if (presence.Connect(userId)) await Clients.All.SendAsync(MensajesSignalR.EstadoConexion, userId, true);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        var userId = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is not null && presence.Disconnect(userId)) await Clients.All.SendAsync(MensajesSignalR.EstadoConexion, userId, false);
        if (exception is not null) logger.LogDebug(exception, "Conexión del chat cerrada para {UserId}.", userId);
        await base.OnDisconnectedAsync(exception);
    }
}
