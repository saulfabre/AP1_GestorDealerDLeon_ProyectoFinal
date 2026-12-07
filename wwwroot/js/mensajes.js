let connection;
let component;

// "Escribiendo": se avisa como máximo cada 2 s mientras se escribe y se apaga tras 3 s sin teclear.
const TYPING_THROTTLE_MS = 2000;
const TYPING_IDLE_MS = 3000;
// Si el aviso de "dejó de escribir" se pierde, el indicador se apaga solo.
const TYPING_EXPIRE_MS = 5000;

let typingConversationId = null;
let lastTypingSentAt = 0;
let typingIdleTimer;
const remoteTypingTimers = new Map();

function handleComposeKeydown(event) {
    if (event.target.matches(".chat-compose textarea") && event.key === "Enter" && !event.shiftKey) {
        event.preventDefault();
        event.target.closest(".chat-compose")?.querySelector(".chat-send")?.click();
    }
}

function handleComposeInput(event) {
    if (!event.target.matches(".chat-compose textarea")) return;
    const conversationId = Number(event.target.dataset.conversationId);
    if (!conversationId) return;
    if (event.target.value.trim().length === 0) {
        stopTyping();
        return;
    }
    const now = Date.now();
    if (typingConversationId !== conversationId || now - lastTypingSentAt > TYPING_THROTTLE_MS) {
        if (typingConversationId && typingConversationId !== conversationId) sendTyping(typingConversationId, false);
        typingConversationId = conversationId;
        lastTypingSentAt = now;
        sendTyping(conversationId, true);
    }
    clearTimeout(typingIdleTimer);
    typingIdleTimer = setTimeout(stopTyping, TYPING_IDLE_MS);
}

function sendTyping(conversationId, isTyping) {
    if (!connection || connection.state !== "Connected") return;
    connection.invoke("Typing", conversationId, isTyping).catch(() => { });
}

export function stopTyping() {
    clearTimeout(typingIdleTimer);
    if (typingConversationId) sendTyping(typingConversationId, false);
    typingConversationId = null;
    lastTypingSentAt = 0;
}

function setRemoteTyping(conversationId, userId, isTyping) {
    clearTimeout(remoteTypingTimers.get(userId));
    remoteTypingTimers.delete(userId);
    if (isTyping) remoteTypingTimers.set(userId, setTimeout(() => setRemoteTyping(conversationId, userId, false), TYPING_EXPIRE_MS));
    component?.invokeMethodAsync("CambiarEscribiendo", conversationId, userId, isTyping);
}

export async function start(dotnet) {
    component = dotnet;
    document.addEventListener("keydown", handleComposeKeydown);
    document.addEventListener("input", handleComposeInput);
    connection = new signalR.HubConnectionBuilder().withUrl("/hubs/mensajes").withAutomaticReconnect().configureLogging(signalR.LogLevel.Warning).build();
    connection.on("RecibirMensaje", async message => {
        // Un mensaje recibido significa que esa persona ya terminó de escribir.
        if (remoteTypingTimers.has(message.remitenteId)) setRemoteTyping(message.conversacionId, message.remitenteId, false);
        const active = await component.invokeMethodAsync("RecibirMensaje", message);
        if (active) await connection.invoke("MarkRead", message.conversacionId);
    });
    connection.on("EstadoConexion", (userId, online) => {
        if (!online && remoteTypingTimers.has(userId)) setRemoteTyping(null, userId, false);
        component.invokeMethodAsync("CambiarEstado", userId, online);
    });
    connection.on("Escribiendo", (conversationId, userId, isTyping) => setRemoteTyping(conversationId, userId, isTyping));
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
    stopTyping();
    return await connection.invoke("OpenConversation", userId);
}

export async function sendMessage(conversationId, content) {
    stopTyping();
    await connection.invoke("SendMessage", conversationId, content);
    await refreshContacts();
}

export function scrollToBottom(force) {
    const log = document.querySelector(".chat-messages");
    if (!log) return;
    // Sólo baja si el usuario ya estaba cerca del final, para no interrumpir si está leyendo arriba.
    const nearBottom = log.scrollHeight - log.scrollTop - log.clientHeight < 140;
    if (force || nearBottom) log.scrollTop = log.scrollHeight;
}

export async function stop() {
    document.removeEventListener("keydown", handleComposeKeydown);
    document.removeEventListener("input", handleComposeInput);
    stopTyping();
    remoteTypingTimers.forEach(timer => clearTimeout(timer));
    remoteTypingTimers.clear();
    if (connection) await connection.stop();
    connection = undefined;
    component = undefined;
}
