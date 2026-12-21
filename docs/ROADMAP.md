# Roadmap
Items are planned unless explicitly checked. Checked means source code exists, not production readiness.

## 0.1 Foundation
- [x] Repository structure and baseline documentation
- [x] ASP.NET Core API skeleton
- [x] Ollama health, model-list, pull, and chat endpoints
- [x] SQLite conversation persistence
- [x] Angular starter dashboard and streaming chat client
- [x] C++20 system information library (OS family + logical CPU threads)
- [ ] Verify builds and tests in CI
- [ ] Replace EnsureCreated with versioned EF Core migrations
- [ ] Harden validation and error handling

## 0.2 Runtime and models
- [ ] Model detail, delete, copy, show, and lifecycle operations
- [ ] Pull progress streaming and cancellation
- [ ] Runtime diagnostics
- [ ] Model metadata, quantization, disk usage
- [ ] Hardware-aware suitability estimates

## 0.3 Chat
- [ ] Conversation rename, delete, search, export
- [ ] System prompts and per-model presets
- [ ] Markdown rendering and code copy
- [ ] Context window controls

## 0.4 Native hardware
- [x] Basic OS family, logical CPU count, and physical memory reporting (Windows / Linux; total memory on macOS)
- [ ] Detailed OS-specific memory telemetry and GPU / VRAM discovery
- [ ] GPU vendor and VRAM adapters
- [ ] Native interop contract with .NET
- [ ] Resource telemetry and tests

## 0.5 Knowledge base
- [ ] Local document ingestion and extraction
- [ ] Chunking and local embeddings
- [ ] SQLite metadata and vector index strategy
- [ ] RAG with source references

## 1.0 Distribution
- [ ] Desktop installer and first-run Ollama detection
- [ ] Offline deployment bundle and acceptance test
- [ ] Signed release artifacts and SBOM
- [ ] Persian / English / Russian localization
- [ ] Security review