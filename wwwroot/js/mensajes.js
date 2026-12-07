let connection;
let component;

function handleComposeKeydown(event) {
    if (event.target.matches(".chat-compose textarea") && event.key === "Enter" && !event.shiftKey) {
        event.preventDefault();
        event.target.closest(".chat-compose")?.querySelector(".chat-send")?.click();
    }
}

export async function start(dotnet) {
    component = dotnet;
    document.addEventListener("keydown", handleComposeKeydown);
    connection = new signalR.HubConnectionBuilder().withUrl("/hubs/mensajes").withAutomaticReconnect().configureLogging(signalR.LogLevel.Warning).build();
    connection.on("RecibirMensaje", async message => {
        const active = await component.invokeMethodAsync("RecibirMensaje", message);
        if (active) await connection.invoke("MarkRead", message.conversacionId);
    });
    connection.on("EstadoConexion", (userId, online) => component.invokeMethodAsync("CambiarEstado", userId, online));
    connection.onreconnected(() => refreshContacts());
    await connection.start();
    await refreshContacts();
}

async function refreshContacts() {
    if (!connection || connection.state !== "Connected") return;
    const contacts = await connection.invoke("GetContacts");
    await component.invokeMethodAsync("RecibirContactos", contacts);
}

export async function openConversation(userId) {
    return await connection.invoke("OpenConversation", userId);
}

export async function sendMessage(conversationId, content) {
    await connection.invoke("SendMessage", conversationId, content);
    await refreshContacts();
}

export async function stop() {
    document.removeEventListener("keydown", handleComposeKeydown);
    if (connection) await connection.stop();
    connection = undefined;
    component = undefined;
}
