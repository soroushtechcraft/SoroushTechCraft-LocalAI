# Local API reference

The API is intended for loopback use only. Default base URL: `http://localhost:5080`.

## Runtime
- `GET /api/health` — application health and Ollama connectivity.

## Models
- `GET /api/models` — proxies Ollama's installed-model list.
- `POST /api/models/pull` — JSON body: `{"name":"qwen2.5:7b"}`; downloads the named model through Ollama. This operation can take a long time.
- `DELETE /api/models` — JSON body: `{"name":"model:tag"}`; deletes the named local model through Ollama.

## Conversations
- `GET /api/conversations` — list conversations.
- `GET /api/conversations/{id}` — fetch a conversation and its messages.
- `DELETE /api/conversations/{id}` — delete a conversation and its messages.

## Chat
- `POST /api/chat` — starts a chat turn and responds as Server-Sent Events (SSE).

Request:
```json
{
  "model": "qwen2.5:7b",
  "message": "Explain local inference.",
  "conversationId": null
}
```

Each event contains a JSON payload with a token and conversation identifier:
```text
data: {"token":"Local","conversationId":"..."}
```
The stream ends with `data: [DONE]`. Pass the returned `conversationId` on the next request to continue the same persisted conversation.

Errors before streaming begins use normal HTTP status codes. Errors after the stream begins are sent as an SSE `error` event.

## Configuration
- `Ollama__BaseUrl`: Ollama base URL; defaults to `http://127.0.0.1:11434`.
- `Database__Path`: SQLite database path; defaults to `data/stc-localai.db`.

Do not expose these endpoints outside loopback without adding authentication, authorization, request limits, and a reviewed network threat model.
