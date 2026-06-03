# SpaceTech Catalog

Catálogo web para registrar, monitorar e analisar tecnologias derivadas da exploração espacial e seu impacto na Terra (por exemplo: espuma viscoelástica, câmeras de smartphone, GPS, filtros de água e ferramentas sem fio).

Projeto acadêmico da disciplina de Desenvolvimento C# (FIAP — turma 3ESPS).

## Integrantes

| Nome | RM |
|---|---|
| Diana Letícia de Souza Inocencio | RM553562 |
| João Viktor Carvalho de Souza | RM552613 |
| Lucas Reis Diniz | RM552838 |
| Thiago Araujo Vieira | RM553477 |
| Victor Augusto Pereira dos Santos | RM553518 |
| Vitor de Moura Nascimento | RM553806 |

## Visão geral da arquitetura

A solução (`SpaceTechCatalog.sln`) é uma arquitetura de microsserviços orquestrada pelo **.NET Aspire** e composta por três projetos .NET 9:

| Projeto | Papel |
|---|---|
| **ProjetoGS.AppHost** | Orquestrador Aspire. Inicia a API, o front-end Web e referencia a instância local de MySQL; expõe o dashboard do Aspire com logs, métricas e traces. |
| **ProjetoGS.ApiService** | Web API REST. Único componente que acessa o banco, via EF Core (provider Pomelo MySQL) por trás de uma camada de repositórios. Expõe Swagger em ambiente de desenvolvimento. |
| **ProjetoGS.Web** | Front-end ASP.NET Core MVC. Consome a API **exclusivamente por HTTP** (HttpClient tipado) e implementa autenticação por cookie com claims e autorização por papel. |

Pontos importantes do design:

- **Sem Docker.** O MySQL é uma instância local registrada no Aspire por connection string (`AddConnectionString`), não um contêiner.
- **Senhas sempre com BCrypt.** Nenhuma senha é armazenada em texto puro; o `SenhaHash` nunca é retornado em respostas da API.
- **Acesso ao banco só pela API.** O projeto Web não referencia EF Core nem MySQL — toda leitura/escrita passa pela API.

```
SpaceTechCatalog.sln
├── ProjetoGS.AppHost/        # Orquestrador Aspire (AppHost.cs, appsettings.json)
├── ProjetoGS.ApiService/     # Web API + EF Core/Pomelo + Swagger
│   ├── Controllers/          # Tecnologias / Categorias / Usuarios
│   ├── Data/                 # AppDbContext
│   ├── Models/               # Entidades EF Core
│   ├── Repositories/         # Padrão Repository + Interfaces
│   └── DTOs/
├── ProjetoGS.Web/            # Front-end MVC
│   ├── Controllers/          # Home / Tecnologias / Categorias / Auth
│   ├── Services/             # Camada HttpClient para a API
│   ├── Models/ViewModels/
│   └── Views/                # Razor + Bootstrap 5
├── database/                 # schema.sql, seed.sql
└── README.md
```

## Pré-requisitos

- **.NET 9 SDK** — verifique com `dotnet --version` (deve reportar `9.x`).
- **MySQL 8.x local** — um servidor MySQL instalado e em execução na máquina (sem Docker). O cliente `mysql` na linha de comando é útil para rodar os scripts, mas qualquer cliente (MySQL Workbench, DBeaver, etc.) serve.

> A workload do Aspire já é fornecida pelos pacotes `Aspire.Hosting` referenciados no AppHost; não é necessário instalar uma workload separada.

## 1. Criar e popular o banco de dados

Os scripts SQL ficam em `database/`. Execute **`schema.sql` primeiro** (cria o banco `spacetechcatalog` e as tabelas) e depois **`seed.sql`** (insere os dados de demonstração).

A partir da raiz do projeto, usando o cliente `mysql`:

```bash
mysql -u root -p < database/schema.sql
mysql -u root -p < database/seed.sql
```

Informe a senha do seu MySQL quando solicitado. Como alternativa, abra cada arquivo no seu cliente SQL preferido e execute-o.

Observações:

- **`schema.sql` é idempotente** — todos os objetos usam `IF NOT EXISTS`, então rodar novamente contra um banco existente conclui sem erro.
- **`seed.sql` é reexecutável** — ele limpa as tabelas (em ordem segura de chave estrangeira) antes de inserir, evitando e-mails duplicados e violações de FK.
- O seed cria 12 categorias, 12 usuários e 12 tecnologias (incluindo as 10 tecnologias de demonstração: Memory Foam, Smartphone Cameras, GPS/Satellite Navigation, Water Filters, Cordless Tools, CT Scan, Thermal Insulation, Cochlear Implant, Hurricane Warning System e Vacuum Food Preservation).

## 2. Configurar a connection string

O AppHost lê a connection string chamada `spacetechcatalog` da sua configuração e a injeta na API. O projeto AppHost tem um `UserSecretsId` configurado, então a forma **recomendada** é usar `dotnet user-secrets` (assim a senha real não é commitada):

```bash
dotnet user-secrets set "ConnectionStrings:spacetechcatalog" "server=localhost;port=3306;database=spacetechcatalog;user=root;password=SUA_SENHA" --project ProjetoGS.AppHost
```

Substitua `SUA_SENHA` pela senha do seu usuário MySQL (e ajuste `user`, `port` ou `server` se necessário).

> O arquivo `ProjetoGS.AppHost/appsettings.json` contém uma connection string com a senha-placeholder `YOUR_PASSWORD`. Ela serve apenas como modelo e **não deve ser usada** — defina a sua via user-secrets como acima. User-secrets têm precedência sobre o `appsettings.json`.

## 3. Iniciar o sistema

Com o banco criado/populado e a connection string configurada, inicie tudo pelo AppHost a partir da raiz do projeto:

```bash
dotnet run --project ProjetoGS.AppHost
```

Esse comando sobe os três recursos orquestrados pelo Aspire:

- **Dashboard do Aspire** — a URL é exibida no console ao iniciar (algo como `https://localhost:17xxx`), com logs, métricas e traces de cada recurso.
- **API (apiservice)** — com **Swagger** em ambiente de desenvolvimento (rota `/swagger`). Acesse pela URL do recurso `apiservice` listada no dashboard.
- **Web (webfrontend)** — o front-end MVC; abra a URL do recurso `webfrontend` listada no dashboard. A página inicial (`/`) é o dashboard de métricas.

Para parar, encerre o processo do AppHost (Ctrl+C); o Aspire para os recursos orquestrados.

## Credenciais de exemplo

Todos os usuários do seed compartilham a senha **`Senha123!`** (armazenada como hash BCrypt). Use uma das contas abaixo na tela `/Auth/Login`:

| Perfil | E-mail | Senha |
|---|---|---|
| **Administrador** | `ana.lima@spacetech.com` | `Senha123!` |
| **Pesquisador** | `carla.mendes@spacetech.com` | `Senha123!` |

- **Administrador** tem acesso completo, incluindo criar e excluir tecnologias e gerenciar categorias.
- **Pesquisador** pode visualizar e editar tecnologias, mas não pode criar nem excluir (as rotas restritas redirecionam/negam o acesso).

## Resumo da stack

| Necessidade | Tecnologia |
|---|---|
| Orquestração | .NET Aspire (Aspire.Hosting) |
| API | ASP.NET Core Web API (.NET 9) |
| Front-end | ASP.NET Core MVC + Bootstrap 5 |
| ORM | EF Core + Pomelo.EntityFrameworkCore.MySql |
| Banco de dados | MySQL 8.x (local, sem Docker) |
| Hash de senha | BCrypt.Net-Next |
| Documentação da API | Swashbuckle (Swagger) |
| Autenticação (Web) | Cookie + Claims |
