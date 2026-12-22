# Quick Start

This guide starts the current development version locally.

## 1. Prerequisites

Install the following on your development machine:

- .NET 10 SDK
- Node.js 24.15.0 or a compatible supported Node.js release for the Angular version in package.json
- npm
- Ollama
- Optional: CMake 3.20+ and a C++20 compiler for the native module

Check the installations:

```bash
dotnet --version
node --version
npm --version
ollama --version
cmake --version
```

## 2. Start Ollama and download a model

Start Ollama using its normal platform installation. Then pull a model appropriate for your available RAM/VRAM:

```bash
ollama pull qwen2.5:7b
ollama list
```

Model tags are examples, not hardware recommendations. Check the model publisher's license, context size, quantization, and memory requirements before downloading.

The default Ollama API endpoint used by the backend is `http://127.0.0.1:11434`.

## 3. Start the backend

From the repository root:

```bash
cd src/backend/STC.LocalAI.Api
dotnet restore
dotnet run
```

The development API listens at:

```text
http://localhost:5080
```

Configuration defaults include:

- `Ollama__BaseUrl`: `http://127.0.0.1:11434`
- `Database__Path`: `data/stc-localai.db`

Use environment variables or the supported ASP.NET Core configuration mechanism to override settings. Do not commit secrets or machine-specific paths.

## 4. Start the Angular frontend

Open a second terminal:

```bash
cd src/frontend
npm install
npm start
```

Open `http://localhost:4200`. The development proxy forwards `/api` requests to the backend.

## 5. Build and test the C++ component (optional)

```bash
cmake -S src/native/STC.Native -B build/native
cmake --build build/native --config Release
ctest --test-dir build/native --output-on-failure
```

## 6. First verification

1. Confirm the API health endpoint responds.
2. Confirm the Ollama status is available through the UI/API.
3. Confirm the downloaded model appears in the model list.
4. Start a short chat and verify streamed output.
5. Refresh the page and confirm the saved conversation is still present.

## Common setup notes

- If the model list is empty, run `ollama list` and verify the backend can reach the local Ollama endpoint.
- If the browser cannot reach the API, check that the backend is running on port 5080 and use the configured Angular proxy.
- If restore fails while offline, restore packages before disconnecting from the network.
