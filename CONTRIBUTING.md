# Contributing

Thank you for considering a contribution to STC LocalAI Studio.

## Development principles
- Preserve the local-first design. Do not introduce cloud inference fallbacks.
- Keep the Ollama adapter isolated from API route definitions.
- Never commit model weights, user conversations, SQLite databases, secrets, or personal documents.
- Add tests for behavior changes and update documentation when setup or security behavior changes.
- Keep platform-specific native code behind clearly named abstractions.
- Do not claim a feature is supported until it builds and has an appropriate test.

## Pull requests
1. Create a focused branch.
2. Describe the problem and implementation.
3. Include build/test evidence.
4. Update the roadmap only when the feature's actual status changes.
5. Call out breaking changes, new dependencies, and license implications.

## Local checks
```bash
dotnet build src/backend/STC.LocalAI.Api/STC.LocalAI.Api.csproj
dotnet test tests/backend/STC.LocalAI.Api.Tests.csproj
cd src/frontend && npm install && npm run build
cmake -S src/native/STC.Native -B build/native
cmake --build build/native --config Release
ctest --test-dir build/native --output-on-failure
```
