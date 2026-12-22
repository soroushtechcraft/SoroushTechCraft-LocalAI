# STC LocalAI Studio

**Your AI. Your Hardware. Your Data. No Cloud Required.**

A local-first AI workspace for managing and chatting with locally hosted language models through Ollama. The foundation uses Angular, ASP.NET Core, SQLite, and an optional C++20 native system-inspection library.

> **Status: Foundation / early development.** Roadmap items are not claimed as completed.

**Languages:** [فارسی](README.fa.md) · [Русский](README.ru.md) · English

## Architecture

```text
Angular UI (Node.js toolchain)
       | HTTP / SSE
ASP.NET Core Web API (.NET 10)
       |                    |
SQLite + EF Core        Ollama HTTP API (loopback)
                            |
                     Locally stored models

C++20 native library: optional OS / hardware inspection
```

Ollama is the inference runtime in the initial release. This project does not reimplement or bundle Ollama. C++ provides native system inspection and future low-level integration points; it is not misrepresented as the inference engine.

## Stack
| Layer | Technology |
|---|---|
| Frontend | Angular + TypeScript |
| Tooling | Node.js + npm |
| Backend | ASP.NET Core / C# (.NET 10) |
| Database | SQLite + EF Core |
| Native | C++20 + CMake |
| Inference | Ollama local HTTP API |
| Tests / CI | xUnit, CTest, GitHub Actions |

## Quick start
Requirements: .NET 10 SDK, Node.js LTS, npm, Ollama, and optionally CMake 3.20+ with a C++20 compiler.

Pull a model suitable for your hardware:
```bash
ollama pull qwen2.5:7b
ollama list
```
Review model cards, licenses, and memory requirements before use.

Run the API:
```bash
cd src/backend/STC.LocalAI.Api
dotnet restore
dotnet run
```
Default API URL: `http://localhost:5080`. Configure `Ollama__BaseUrl` (default `http://127.0.0.1:11434`) and `Database__Path` (default `data/stc-localai.db`).

Run the Angular UI:
```bash
cd src/frontend
npm install
npm start
```
Default UI URL: `http://localhost:4200`; dev proxy routes `/api` to the backend.

Build native module:
```bash
cmake -S src/native/STC.Native -B build/native
cmake --build build/native --config Release
ctest --test-dir build/native --output-on-failure
```

## Offline operation
After installation, dependency restoration, model downloads, and configuration, local inference and local data workflows are designed to work without internet. First-time setup, updates, package restore, and model downloads require connectivity. The application must never silently fall back to a hosted model provider. See [API reference](docs/API.md), [offline guide](docs/OFFLINE.md), [architecture](docs/ARCHITECTURE.md), [security model](docs/SECURITY.md), and [roadmap](docs/ROADMAP.md).

## Wiki

The project handbook is available in the repository's [Wiki-style documentation](docs/wiki/Home.md). It covers setup, architecture, model management, API usage, privacy, security, troubleshooting, and the roadmap. Persian and Russian introductions are also available: [فارسی](docs/wiki/Home.fa.md) · [Русский](docs/wiki/Home.ru.md).

## Security
Keep the API and Ollama bound to loopback. Do not expose Ollama's unauthenticated local API to a LAN or public network without an explicit security design. See [docs/SECURITY.md](docs/SECURITY.md).

## License
Application source is MIT licensed; see [LICENSE](LICENSE). Third-party runtimes, packages, and model weights retain their own licenses. This independent project is not affiliated with or endorsed by Ollama or model publishers.
