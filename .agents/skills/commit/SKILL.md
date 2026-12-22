---
name: commit
description: >-
  Executa o fluxo de commit do projeto delegando para o modelo Gemini Neon (Low)
  seguindo as regras do AGENTS.md e retornando as mensagens de commit criadas.
---

# Commit

1. Execute o script [commit.py](./scripts/commit.py) fora do sandbox (`BypassSandbox: true`, necessário para o `agy` acessar sua configuração local):
   ```powershell
   python .agents/skills/commit/scripts/commit.py
   ```
2. Retorne ao usuário as mensagens de commit criadas pelo script.
