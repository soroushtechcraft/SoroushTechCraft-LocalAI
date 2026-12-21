# Offline operation
Offline means local inference and local data workflows make no required external network requests. It does not mean first-time installation or model acquisition can happen without a network.

## Prepare while online
- Install prerequisites and restore packages.
- Install Ollama.
- Pull each required model, such as a suitable Qwen model.
- Build or publish frontend and backend artifacts.
- Record model names, digests, sizes, and license sources.

## Acceptance checklist
1. Confirm Ollama is reachable at loopback.
2. Confirm required models appear in ollama list.
3. Disconnect external network while preserving loopback.
4. Start API and UI.
5. List models and complete a multi-turn chat.
6. Restart and confirm history remains in SQLite.
7. Confirm no request goes to a hosted model provider.
8. Confirm pull / update features fail clearly offline instead of switching providers.

Package restore, model downloads, updates, and remote documentation require connectivity. Offline behavior must be tested for every release.