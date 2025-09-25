<p align="center">
  <img src="https://opah.com.br/wp-content/uploads/2023/07/logo_vertical_laranja.png" alt="Logo" width="200"/>
</p>

# Projeto de Depuração & Revisão (Java/C#)

Opah

## 🔎 Análise dos Problemas e Melhorias

Este repositório contém:

- **FileProcessor.java** (Java) — versão corrigida e executável.
- **Downloader.cs** (C#) — versão corrigida e executável.
- **README.md** — análise completa dos problemas, justificativas e melhorias.

### Parte 1 — Java (FileProcessor.java)

**Problemas identificados:**

1. Uso de `ArrayList` estático compartilhado entre threads (não é thread-safe).
2. Leitura redundante do mesmo arquivo em cada thread (I/O desnecessário).
3. Não aguarda o término das tasks (`shutdown` não garante).
4. Falta de `try-with-resources` para fechar o arquivo com segurança.
5. Tratamento de exceção genérico (`printStackTrace`) pouco informativo.
6. Uso de estado global estático, dificultando testes.

**Melhorias aplicadas:**

- Leitura única do arquivo usando `Files.lines`.
- Processamento paralelo apenas do conteúdo (`parallel()` no Stream).
- Variável local em vez de `static` global.
- Uso de `try-with-resources` para garantir fechamento.
- Mensagens de erro mais claras.

---

### Parte 2 — C# (Downloader.cs)

**Problemas identificados:**

1. Execução assíncrona sem `await` (as tasks não eram esperadas).
2. `List<string>` não é thread-safe para múltiplas tasks.
3. Criar `HttpClient` novo a cada requisição (risco de exaustão de sockets).
4. Ausência de timeout e de tratamento robusto de exceções.

**Melhorias aplicadas:**

- Uso de `Task.WhenAll` para garantir que todos downloads terminem.
- Substituição de `List` por `ConcurrentBag` para acesso concorrente seguro.
- `HttpClient` estático, reutilizado entre as tasks.
- Timeout com `CancellationTokenSource` e logs de falha.

---

## 🐳 Docker.

### O que tem aqui

- `Dockerfile.java`: imagem mínima que compila e roda o Java.
- `Dockerfile.cs`: imagem com SDK para build e runtime para execução do C#.
- `docker-compose.yml`: orquestra os dois serviços (`java-app` e `csharp-app`).
- `data.txt`: arquivo de exemplo para o Java.

### Subir tudo

```bash
docker compose build
docker compose up
```

### Rodar só o Java

```bash
docker compose build java-app
docker compose run --rm java-app
```

### Rodar só o C#

```bash
docker compose build csharp-app
docker compose run --rm csharp-app
```

### Estrutura final

```
.
├── FileProcessor.java
├── Downloader.cs
├── data.txt
├── Dockerfile.java
├── Dockerfile.cs
├── docker-compose.yml
└── README.md
```
