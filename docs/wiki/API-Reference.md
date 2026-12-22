# API Reference

The backend is an ASP.NET Core API. The default development base URL is:

```text
http://localhost:5080
```

The exact route contract is maintained in [docs/API.md](../API.md). This page summarizes the current API surface.

## Health and runtime

| Operation | Purpose |
|---|---|
| Health | Check API availability |
| Ollama status | Check local runtime connectivity |
| List models | Retrieve locally available models |

## Model operations

| Operation | Purpose |
|---|---|
| Pull model | Ask Ollama to download a model |
| Delete model | Remove a model through Ollama |

Model operations can take time. Pull operations should be treated as long-running operations and the client should display progress/state where available.

## Conversations

| Operation | Purpose |
|---|---|
| List conversations | Retrieve saved conversation summaries |
| Read conversation | Retrieve a conversation and its messages |
| Delete conversation | Delete a saved conversation |

Conversation history is stored in the local SQLite database.

## Streaming chat

Chat responses are streamed using Server-Sent Events (SSE). A client should:

1. submit the prompt, selected model, and optional conversation identifier;
2. read the event stream until completion or error;
3. append text chunks in order;
4. retain the returned conversation identifier for subsequent turns;
5. handle disconnects without assuming the response completed.

## Error handling

Clients should distinguish:

- API unavailable;
- Ollama unavailable;
- requested model not installed;
- invalid request;
- upstream inference failure;
- client cancellation or dropped stream.

Do not expose raw exception details or local filesystem paths to untrusted clients.

For route names, request schemas, and response details, use [the canonical API document](../API.md) so this wiki summary does not become a competing source of truth.
