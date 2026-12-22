# Troubleshooting

## The UI cannot reach the API

- Confirm the backend process is running.
- Confirm the API is listening on port 5080.
- Check the Angular development proxy configuration.
- Inspect browser developer tools for failed requests and CORS errors.

## Ollama is unavailable

- Confirm Ollama is installed and running.
- Check `ollama list`.
- Verify the configured `Ollama__BaseUrl`.
- Confirm that the backend process can connect to `127.0.0.1:11434`.

## A model is missing

Run:

```bash
ollama list
```

If the model is not installed, pull it before starting a chat. Check spelling and tag exactly.

## Chat streaming stops unexpectedly

- Check backend logs for upstream Ollama errors.
- Confirm the model has enough available memory.
- Try a shorter prompt or lower context demand.
- Check whether the browser or reverse proxy is closing the SSE connection.
- Do not interpret a disconnected stream as a successful completed answer.

## .NET restore/build fails

```bash
dotnet --info
dotnet restore
dotnet build
dotnet test
```

Check the installed SDK against `global.json` and the target framework.

## Angular install/build fails

```bash
node --version
npm --version
npm ci
npm run build
```

Use the Node.js and TypeScript versions supported by the Angular version declared in `package.json`. Prefer the lockfile-driven `npm ci` in CI.

## Native C++ build fails

Check that a C++20 compiler and CMake are installed, then configure a clean build directory:

```bash
cmake -S src/native/STC.Native -B build/native
cmake --build build/native --config Release
ctest --test-dir build/native --output-on-failure
```

## Still stuck?

Open a GitHub issue with operating system, exact command, relevant sanitized logs, and reproduction steps. Never include secrets, private prompts, or personal data in issue reports.
