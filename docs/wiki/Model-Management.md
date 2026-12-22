# Model Management

## Model lifecycle

The current application delegates model lifecycle operations to Ollama.

### List installed models

```bash
ollama list
```

The UI/API can also query the configured Ollama service for installed models.

### Download a model

```bash
ollama pull qwen2.5:7b
```

The application exposes a model-pull operation that requests Ollama to download the selected model. Pulling requires network access unless the exact model artifact is already available through a supported local process.

### Remove a model

Use the application's model-delete operation or Ollama's CLI:

```bash
ollama rm qwen2.5:7b
```

Removal is destructive: ensure no active workflow depends on the model.

## Choosing a model responsibly

Before pulling a model, evaluate:

- available system RAM and GPU VRAM;
- model parameter size and quantization;
- context-window requirements;
- expected latency and throughput;
- language and task performance;
- license and acceptable-use terms;
- model provenance and publisher trust.

A model tag in documentation is illustrative. It is not a universal recommendation for every machine.

## Offline considerations

A model must be fully downloaded before offline inference. A model name alone does not mean its weights are present locally. Avoid deleting model blobs or manually editing Ollama's model store.

## Current scope

The initial integration supports local model discovery, pull, delete, and chat through Ollama. Advanced model benchmarking, hardware-aware recommendations, model profiles, and direct inference backends remain future work.
