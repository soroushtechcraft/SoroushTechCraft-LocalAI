# STC LocalAI Studio Wiki

> **Your AI. Your Hardware. Your Data. No Cloud Required.**

Welcome to the technical handbook for **SoroushTechCraft LocalAI Studio** — a local-first workspace for running and managing language models on your own machine.

[فارسی](Home.fa.md) · [Русский](Home.ru.md)

## What this project is

STC LocalAI Studio provides a desktop-local web interface and API around [Ollama](https://ollama.com/). It combines an Angular client, an ASP.NET Core API, SQLite persistence, and a small C++20 system-inspection component.

It is designed around a simple principle: **your prompts, conversations, and model inference stay on your machine** when you use the local configuration.

> This is an early foundation, not a finished commercial product. The application currently integrates with Ollama; it does not implement or bundle an inference engine.

## Wiki map

| Guide | What you will learn |
|---|---|
| [Quick Start](Quick-Start.md) | Install prerequisites and launch the stack |
| [Architecture](Architecture.md) | Understand the frontend, API, database, and Ollama boundaries |
| [Model Management](Model-Management.md) | Pull, inspect, and remove local models |
| [API Reference](API-Reference.md) | Use REST endpoints and server-sent events |
| [Data and Privacy](Data-and-Privacy.md) | Understand local storage and offline behavior |
| [Security Guide](Security-Guide.md) | Keep local services and data protected |
| [Troubleshooting](Troubleshooting.md) | Diagnose common setup and runtime failures |
| [Roadmap](Roadmap.md) | See planned work and current boundaries |

## Technology at a glance

- **Frontend:** Angular + TypeScript
- **Backend:** ASP.NET Core Web API on .NET 10
- **Persistence:** SQLite + Entity Framework Core
- **Local model runtime:** Ollama
- **Native module:** C++20 + CMake
- **Automation:** GitHub Actions

## Current maturity

The repository is at the foundation / early-development stage. The current baseline includes local model discovery and pull/delete operations, streaming chat, conversation persistence, a native system-information utility, and automated build/test workflows.

Features such as retrieval-augmented generation, GPU telemetry, packaged installers, multi-user authentication, and a bundled inference engine are not represented as completed.

## Project links

- [Source repository](https://github.com/soroushtechcraft/SoroushTechCraft-LocalAI)
- [Issue tracker](https://github.com/soroushtechcraft/SoroushTechCraft-LocalAI/issues)
- [Security policy](../../SECURITY.md)
- [Contribution guide](../../CONTRIBUTING.md)
- [License](../../LICENSE)
