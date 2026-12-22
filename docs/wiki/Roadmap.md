# Roadmap

This roadmap distinguishes the current foundation from possible future work. Items are not complete merely because they appear here.

## Foundation currently present

- Angular local chat interface
- ASP.NET Core API
- Ollama integration for local model status and lifecycle
- streamed chat responses
- SQLite conversation persistence
- C++20 system information utility
- automated build and test workflows
- baseline architecture, API, offline, and security documentation

## Next engineering priorities

1. **Reliability:** strengthen API validation, cancellation, SSE reconnect behavior, and structured error responses.
2. **Test coverage:** add integration tests for Ollama unavailable/model missing/stream cancellation and database migrations.
3. **Security hardening:** threat model, dependency review, secret-scanning configuration, and safe deployment guidance.
4. **User experience:** model operation progress, clearer runtime diagnostics, and conversation management polish.
5. **Packaging:** reproducible development and release builds with signed artifacts and checksums.

## Research and advanced features

- GPU and VRAM telemetry across supported operating systems
- hardware-aware model recommendations
- retrieval-augmented generation (RAG) with local document ingestion
- embeddings and vector search
- model benchmarking and performance profiles
- plugin/tool integration with explicit permission boundaries
- optional authentication for controlled multi-user deployments
- additional inference backends, evaluated separately from the Ollama adapter

## Non-goals and constraints

The project will not claim to be a custom inference engine while it delegates inference to Ollama. It will not silently route private prompts to cloud model APIs. Any future remote-access mode must introduce a documented security model before being recommended.
