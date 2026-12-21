# Installation and development

## Requirements
- .NET SDK 10.x
- Node.js LTS and npm
- Ollama
- Optional: CMake 3.20+ and a C++20 compiler

## API
From src/backend/STC.LocalAI.Api:
```bash
dotnet restore
dotnet run
```
Default URL: http://localhost:5080.

## UI
From src/frontend:
```bash
npm install
npm start
```
Default URL: http://localhost:4200.

## Native module
```bash
cmake -S src/native/STC.Native -B build/native
cmake --build build/native --config Release
ctest --test-dir build/native --output-on-failure
```