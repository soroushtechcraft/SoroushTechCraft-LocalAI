# Architecture

## System overview

```text
+----------------------------+
| Angular + TypeScript       |
| Browser UI                 |
+-------------+--------------+
              | HTTP / SSE
              v
+----------------------------+
| ASP.NET Core Web API       |
| .NET 10                    |
+----------+---------+-------+
           |         |
           v         v
+--------------+  +------------------+
| SQLite       |  | Ollama HTTP API  |
| EF Core      |  | 127.0.0.1:11434  |
+--------------+  +--------+---------+
                           |
                           v
                  Local model weights

+----------------------------+
| C++20 native system info   |
| OS / CPU / memory basics   |
+----------------------------+
```

## Frontend

The Angular application is responsible for user interaction: health/status display, model discovery, model pull/delete actions, chat composition, streamed responses, and conversation selection.

The frontend communicates with the backend using HTTP. Chat output is streamed using Server-Sent Events (SSE).

## Backend

The ASP.NET Core API is the local orchestration layer. It:

- exposes health and model endpoints;
- forwards model operations to Ollama;
- streams chat responses from Ollama to the browser;
- stores conversations and messages in SQLite through EF Core;
- keeps the initial service boundary local to the host.

The backend is not a model inference engine and does not load model weights itself.

## Inference boundary

Ollama owns model execution, model format/runtime concerns, and the local model store. STC LocalAI calls Ollama's HTTP API. This separation avoids falsely presenting an orchestration UI as a custom inference runtime.

## Persistence

SQLite stores conversation and message data. The database path is configurable through application configuration. Back up the database file while the application is stopped or by using a consistent SQLite backup method.

Model files are managed by Ollama, not copied into the application database.

## Native C++ component

The C++20 module provides basic host information such as operating system, logical processor count, and memory information where supported. It is an optional native utility and is not required to run the current web chat flow.

## Trust boundaries

- Browser to API: local HTTP in the development configuration.
- API to Ollama: loopback HTTP by default.
- API to SQLite: local filesystem.
- Model artifacts: downloaded and stored by Ollama.

Do not expose these endpoints to untrusted networks without designing authentication, authorization, transport protection, request limits, and operational monitoring.
