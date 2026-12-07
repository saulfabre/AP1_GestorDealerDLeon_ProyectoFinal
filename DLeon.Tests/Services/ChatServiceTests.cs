using DLeon.Data.Context;
using DLeon.Data.Models;
using DLeon.Services.Chat;
using DLeon.Tests.Infraestructura;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace DLeon.Tests.Services;

public sealed class ChatServiceTests : IDisposable
{
    private readonly BaseDatosPrueba database = new();
    private readonly ServiceProvider provider;
    private readonly UserManager<UsuarioAplicacion> users;
    private readonly ChatService chat;

    public ChatServiceTests()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<Microsoft.EntityFrameworkCore.IDbContextFactory<Contexto>>(database);
        services.AddScoped<Contexto>(_ => database.CreateDbContext());
        services.AddIdentityCore<UsuarioAplicacion>().AddEntityFrameworkStores<Contexto>();
        provider = services.BuildServiceProvider();
        users = provider.GetRequiredService<UserManager<UsuarioAplicacion>>();
        chat = new ChatService(database, users);
    }

    [Fact]
    public async Task MensajePersiste_ConversacionEsUnica_YLecturaActualizaPendientes()
    {
        var first = await CreateUser("empleado1@dleon.test");
        var second = await CreateUser("empleado2@dleon.test");

        var opened = await chat.OpenConversationAsync(first.Id, second.Id, _ => false);
        var sent = await chat.SendAsync(first.Id, opened.ConversacionId, "Hola, ¿estás disponible?");

        var pending = await chat.GetContactsAsync(second.Id, _ => true);
        Assert.Equal(1, Assert.Single(pending, item => item.UsuarioId == first.Id).NoLeidos);

        var reverseOpen = await chat.OpenConversationAsync(second.Id, first.Id, _ => true);
        Assert.Equal(opened.ConversacionId, reverseOpen.ConversacionId);
        Assert.Equal(sent.Contenido, Assert.Single(reverseOpen.Mensajes).Contenido);

        var afterRead = await chat.GetContactsAsync(second.Id, _ => true);
        Assert.Equal(0, Assert.Single(afterRead, item => item.UsuarioId == first.Id).NoLeidos);

        await using var freshContext = await database.CreateDbContextAsync();
        Assert.Equal("Hola, ¿estás disponible?", (await freshContext.MensajesChat.FindAsync(sent.MensajeId))!.Contenido);
    }

    [Fact]
    public async Task UsuarioAjeno_NoPuedeEnviarAConversacion()
    {
        var first = await CreateUser("empleado3@dleon.test");
        var second = await CreateUser("empleado4@dleon.test");
        var stranger = await CreateUser("empleado5@dleon.test");
        var conversation = await chat.OpenConversationAsync(first.Id, second.Id, _ => false);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            chat.SendAsync(stranger.Id, conversation.ConversacionId, "Mensaje no permitido"));
    }

    private async Task<UsuarioAplicacion> CreateUser(string email)
    {
        var user = new UsuarioAplicacion { UserName = email, Email = email, EmailConfirmed = true };
        var result = await users.CreateAsync(user);
        Assert.True(result.Succeeded, string.Join("; ", result.Errors.Select(error => error.Description)));
        return user;
    }

    public void Dispose()
    {
        provider.Dispose();
        database.Dispose();
    }
}
