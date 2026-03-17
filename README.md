# TaskManager API

API REST em **.NET 8** com **Clean Architecture**, domínio de Projetos e Tarefas. Inclui **registo e login de admin** (JWT + BCrypt), CRUD completo, paginação, health checks, tratamento global de exceções e testes unitários (xUnit).

---

## Tecnologias

- **.NET 8** – ASP.NET Core Web API
- **Clean Architecture** – Domain, Application, Infrastructure, WebApi
- **Entity Framework Core 8** – SQLite (banco criado/atualizado na primeira execução)
- **JWT + BCrypt** – Registo e login de admin (senhas com hash)
- **Health Checks** – Endpoint `/health` para monitorização
- **Swagger / OpenAPI** – Documentação interativa com autorização
- **xUnit + Moq** – Testes unitários na camada Application

---

## Requisitos

- .NET 8 SDK

---

## Como rodar

```bash
git clone https://github.com/Kinu1/TaskManagerAPI
cd TaskManagerAPI

dotnet restore
# Opcional: defina Jwt:Key em appsettings.json (mín. 32 caracteres) ou a variável Jwt__Key
dotnet run --project src/TaskManagerAPI.WebApi
```

A aplicação sobe em **http://localhost:5175** (ou na porta exibida no terminal). O banco SQLite (`taskmanager.db`) é criado na raiz do projeto na primeira execução.

### Swagger (recomendado para testar)

1. Abra no navegador: **http://localhost:5175/swagger**
2. **Registo (primeira vez):** `POST /api/auth/registro` com body:
   ```json
   { "email": "admin@exemplo.com", "senha": "senha123", "nome": "Admin" }
   ```
3. **Login:** `POST /api/auth/login` com o mesmo e-mail e senha. Copie o **`token`** da resposta.
4. Clique em **Authorize**, cole **apenas o token** (sem "Bearer") e confirme.
5. Use os endpoints de **Projetos** e **Tarefas**; o header `Authorization` será enviado automaticamente.

### Health Check

- **GET** `http://localhost:5175/health` – Estado da API e da base de dados (útil para monitorização e orquestração).

---

## Endpoints

| Método   | Rota                              | Descrição                          | Auth |
|----------|-----------------------------------|------------------------------------|------|
| POST     | /api/auth/registro                | Registo de novo admin              | Não  |
| POST     | /api/auth/login                   | Login e obter token JWT            | Não  |
| GET      | /health                           | Health check (API + base de dados) | Não  |
| GET/POST | /api/Projetos                     | Listar / Criar projetos            | Sim  |
| GET/PUT/DELETE | /api/Projetos/{id}         | Obter / Atualizar / Excluir projeto | Sim  |
| GET      | /api/Tarefas?page=1&pageSize=10   | Listar tarefas (paginado)          | Sim  |
| GET      | /api/Tarefas/por-projeto/{id}     | Listar tarefas por projeto         | Sim  |
| GET/POST | /api/Tarefas                      | Obter por id / Criar tarefa        | Sim  |
| PUT/DELETE | /api/Tarefas/{id}               | Atualizar / Excluir tarefa         | Sim  |

---

## Arquitetura (Clean Architecture)

O projeto está organizado em camadas com dependências apontando para o núcleo:

```
┌─────────────────────────────────────────────────────────┐
│  WebApi (Controllers, JWT, Swagger)                      │
│  → Application + Infrastructure                         │
└─────────────────────────────────────────────────────────┘
         │                    │
         ▼                    ▼
┌──────────────────┐  ┌──────────────────────────────────┐
│  Application     │  │  Infrastructure                   │
│  (Services,      │  │  (DbContext, Repositories,        │
│   DTOs,          │  │   EF Core, SQLite)                │
│   Interfaces)    │  │  → Application                    │
│  → Domain        │  └──────────────────────────────────┘
└──────────────────┘
         │
         ▼
┌──────────────────┐
│  Domain          │
│  (Entidades:     │
│   Projeto,       │
│   Tarefa)        │
└──────────────────┘
```

- **Domain:** entidades puras (`Projeto`, `Tarefa`) sem dependências externas.
- **Application:** organizado por funcionalidade: `Projeto/` e `Tarefa/` (DTOs, interfaces, serviços) e `Common/` (ex.: PagedResult).
- **Infrastructure:** implementação dos repositórios, `AppDbContext`, EF Core e migrations.
- **WebApi:** controllers que chamam os serviços da Application; configuração de JWT e Swagger.

As dependências seguem a regra: camadas externas dependem das internas; o Domain não referencia nenhum outro projeto.

---

## Estrutura do projeto

```
TaskManagerAPI/
├── src/
│   ├── TaskManagerAPI.Domain/           # Entidades (Projeto, Tarefa, Admin)
│   ├── TaskManagerAPI.Application/     # Por funcionalidade:
│   │   ├── Common/                      # PagedResult, etc.
│   │   ├── Projeto/                     # DTOs, IProjetoRepository, IProjetoService, ProjetoService
│   │   └── Tarefa/                      # DTOs, ITarefaRepository, ITarefaService, TarefaService
│   ├── TaskManagerAPI.Infrastructure/   # Data, Repositories, Migrations
│   └── TaskManagerAPI.WebApi/           # Controllers, Configuration, Middleware
├── tests/
│   └── TaskManagerAPI.Tests/
│       └── Services/                    # ProjetoServiceTests, TarefaServiceTests
├── TaskManagerAPI.sln
├── README.md
└── .gitignore
```

---

## Testes

```bash
dotnet test tests/TaskManagerAPI.Tests/TaskManagerAPI.Tests.csproj
```

Os testes cobrem a camada **Application** (serviços de Projeto e Tarefa), com mocks dos repositórios.

---

## Configuração

- **Banco:** SQLite, arquivo `taskmanager.db` na raiz do projeto (não versionado). Connection string em `appsettings.json` (`ConnectionStrings:DefaultConnection`).
- **JWT:** Em `appsettings.json`, substitua `Jwt:Key` por uma chave segura com **mínimo 32 caracteres** (ou defina a variável de ambiente `Jwt__Key`). Em produção use sempre variáveis de ambiente ou User Secrets.
- **Admin:** não há utilizador pré-criado; use `POST /api/auth/registro` para criar o primeiro admin e depois `POST /api/auth/login` para obter o token.


