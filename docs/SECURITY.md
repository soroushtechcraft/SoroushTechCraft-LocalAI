# Security model
The initial release targets a single-user local machine.
- Keep ASP.NET Core bound to loopback; never default to 0.0.0.0.
- Ollama's local API may not provide authentication. Do not expose it directly to LAN or internet.
- Do not enable permissive CORS origins.
- Validate model names, imported files, and prompt content.
- Treat model output as untrusted text; sanitize rendered HTML.
- Never execute generated code or shell commands automatically.
- Keep SQLite files, logs, prompts, and imported documents out of version control.
- Do not log full prompts or responses by default.
- Remote access requires authentication, authorization, rate limiting, and a documented threat model.

Report vulnerabilities privately to the maintainer rather than publishing exploit details in an issue.