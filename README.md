# 🍌 Banana Auth API

Microsserviço de autenticação do **Sistema de Reservas de Salas - Banana Ltda.**

Responsável pelo cadastro de usuários, login e emissão de tokens JWT que serão validados pelo microsserviço de reservas (Python).

---

## 🏛️ Arquitetura

```
┌─────────────────┐       ┌──────────────────┐       ┌─────────────────────┐
│  Front-end      │─────▶│   Auth API (C#)   │       │  Reservas API (Py)  │
│  React + TS     │      │   este projeto    │       │  (outro repo)        │
└─────────────────┘       └──────────────────┘       └─────────────────────┘
        │                          │                            ▲
        │                          ▼                            │
        │                  ┌──────────────┐                     │
        │                  │ PostgreSQL   │                     │
        │                  │   (auth)     │                     │
        │                  └──────────────┘                     │
        │                                                       │
        └───────────────── JWT (Bearer Token) ──────────────────┘
```

A API emite um **JWT assinado** com chave compartilhada. O microsserviço de Reservas valida esse token localmente, sem precisar chamar de volta esta API.

---

## 🛠️ Stack

| Camada | Tecnologia | Justificativa |
|---|---|---|
| Framework | **ASP.NET Core 8** | LTS atual, performance e produtividade |
| ORM | **Entity Framework Core 8** | ORM oficial da Microsoft, maduro e produtivo |
| Banco | **PostgreSQL 16** | Relacional robusto, padrão de mercado |
| Senhas | **BCrypt** | Hash com salt, padrão para senhas |
| JWT | **Microsoft.AspNetCore.Authentication.JwtBearer** | Implementação oficial e segura |

---

## 🚀 Como executar

### Pré-requisitos
- .NET 8 SDK
- Docker Desktop

### 1. Configurar variáveis de ambiente

```bash
cp .env.example .env
```

Edite o arquivo `.env` e altere:
- `Jwt__SecretKey` — gere uma chave forte (mínimo 32 caracteres)
- `POSTGRES_PASSWORD` — senha do banco

⚠️ **IMPORTANTE:** O valor de `Jwt__SecretKey` deve ser **idêntico** no `.env` do back-end Python.

### 2. Subir o banco de dados

```bash
docker-compose up -d
```

### 3. Restaurar dependências e rodar

```bash
cd src/BananaAuth.Api
dotnet restore
dotnet run
```

A API estará disponível em `http://localhost:5000`.

### 4. Documentação interativa (Swagger)

Acesse `http://localhost:5000/swagger` no navegador.

---

## 📋 Endpoints

| Método | Rota | Descrição |
|---|---|---|
| POST | `/api/auth/register` | Cadastra um novo usuário |
| POST | `/api/auth/login` | Autentica e retorna JWT |
| GET | `/health` | Health check |

### Exemplo de registro

```http
POST /api/auth/register
Content-Type: application/json

{
  "email": "maria.silva@banana.com",
  "password": "senha_forte_aqui"
}
```

### Exemplo de login

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "maria.silva@banana.com",
  "password": "senha_forte_aqui"
}
```

**Resposta:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI...",
  "email": "maria.silva@banana.com",
  "userId": "9c4e8b8a-...",
  "expiresAt": "2026-05-13T20:00:00Z"
}
```

---

## 🔒 Segurança

- ✅ Senhas armazenadas com **BCrypt** (work factor 12)
- ✅ JWT assinado com chave secreta forte (mínimo 32 caracteres)
- ✅ Mensagens genéricas no login (previne enumeration attack)
- ✅ DTOs separados das entidades (nunca expõe `PasswordHash`)
- ✅ CORS restrito ao URL do front-end
- ✅ Stack traces não vazam pro cliente em produção
- ✅ Variáveis sensíveis em `.env` (no `.gitignore`)

---

## 📁 Estrutura do projeto

```
src/BananaAuth.Api/
├── Controllers/        → Endpoints HTTP
├── Services/           → Lógica de negócio (auth, token)
├── Data/               → DbContext (EF Core)
├── Models/             → Entidades do banco
├── DTOs/               → Objetos de entrada/saída
├── Middleware/         → Tratamento global de erros
├── Exceptions/         → Exceções customizadas
└── Program.cs          → Configuração da aplicação
```

---

## 🧪 Testes manuais

Use o **Swagger** (`/swagger`) ou ferramentas como **Thunder Client**, **Postman** ou **Insomnia**.

Sequência sugerida:
1. POST `/api/auth/register` com email e senha
2. POST `/api/auth/login` com as mesmas credenciais
3. Copie o `token` retornado
4. Use esse token no header `Authorization: Bearer <token>` nas chamadas do microsserviço de Reservas

---

## 📄 Licença

Projeto desenvolvido como teste técnico para a Banana Ltda.
