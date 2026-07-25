# CountryQuizAPI

Backend de um jogo de perguntas e respostas sobre países, bandeiras e capitais — construído como case study de **Clean Architecture** aplicada a um projeto .NET real, com refactor documentado de um monólito para uma solução em camadas.

Frontend: [darioprazeres.github.io/country-quiz](https://darioprazeres.github.io/country-quiz/)

---

## Sobre este projeto

O CountryQuizAPI começou como uma API simples e está a passar por uma migração ativa para **Clean Architecture** (Domain / Application / Infrastructure / API), com aplicação consciente dos princípios **SOLID** em cada camada. Este repositório serve dois propósitos:

1. É o backend real que serve o jogo em produção.
2. É um case study público sobre o processo de refatorar código funcional sem quebrar comportamento — decisões, erros cometidos e corrigidos, e o raciocínio por trás de cada camada estão documentados no ebook *"Código Bonito, Arquitetura Honesta"*.

## Arquitetura

```
CountryQuiz.Domain/          Entidades, invariantes de negócio, interfaces de repositório
CountryQuiz.Application/     Casos de uso, DTOs, interfaces de serviços externos
CountryQuiz.Infrastructure/  EF Core, JWT, OAuth (Google/Microsoft), email, migrations
CountryQuizAPI/              Controllers, configuração de DI, pipeline HTTP
CountryQuizAPI.Tests/        Testes unitários e de integração
```

A regra que guia toda a solução: **a dependência aponta sempre para dentro** (API → Application → Domain). Infrastructure nunca é referenciada diretamente pela API — tudo passa por interfaces definidas em Application ou Domain.

### Porque Clean Architecture

- **Testabilidade** — a lógica de negócio (`Player`, `GameSession`) não depende de Entity Framework, HTTP, nem de nenhum SDK externo, por isso testa-se sem base de dados nem mocks complexos.
- **Substituição sem impacto** — trocar o provider de email, adicionar um novo método de login OAuth, ou mudar de PostgreSQL para outro motor de base de dados, afeta só a camada de Infrastructure.
- **Regras protegidas** — invariantes como "um jogador não pode jogar sem vidas" ou "um token de reset de password expira ao fim de 1 hora" vivem dentro das próprias entidades, não espalhadas por controllers.

## Stack

- **.NET 9** / ASP.NET Core Web API
- **Entity Framework Core** + **PostgreSQL**
- **Autenticação:** JWT (sessão própria) + OAuth (Google, Microsoft)
- **BCrypt** para hashing de passwords
- **xUnit** + **Moq** para testes

## Funcionalidades

### Autenticação
- Registo e login com email/password
- Login social via Google e Microsoft (OAuth)
- Recuperação de password com token expirável (1h), enviado por email
- Mensagens de erro deliberadamente genéricas em login/reset, para não revelar quais emails têm conta registada

### Jogo
- Sessões de jogo com limite de perguntas por sessão
- Sistema de vidas: cada jogador começa com 5 vidas, perde uma vida por resposta errada, e recarrega automaticamente com o tempo (1 vida a cada 30 minutos, até ao máximo)
- Limite de tempo por pergunta, validado no servidor (não só no frontend) — o limite de tempo aumenta ligeiramente com o nível do jogador
- Cálculo de pontuação por sessão: `+10` por resposta certa, `-2` por resposta errada

### Perfil
- Consulta e atualização de perfil (nome, avatar)
- Consulta de status (vidas atuais, nível, pontuação, hora prevista da próxima recarga de vida)

## Como correr localmente

### Pré-requisitos
- .NET 9 SDK
- PostgreSQL (local ou uma instância na cloud, ex: Neon)

### Passos

```bash
git clone https://github.com/DarioPrazeres/CountryQuizAPI.git
cd CountryQuizAPI
```

Configura o `appsettings.Development.json` dentro de `CountryQuizAPI/` (este ficheiro não é commitado — nunca commites credenciais reais):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=countryquiz;Username=postgres;Password=postgres"
  },
  "Jwt": {
    "Key": "uma-chave-secreta-com-pelo-menos-32-caracteres",
    "Issuer": "CountryQuizAPI",
    "Audience": "CountryQuizFrontend"
  },
  "Frontend": {
    "BaseUrl": "http://localhost:5173"
  },
  "EmailSettings": {
    "SmtpHost": "smtp.exemplo.com",
    "SmtpPort": 587,
    "SenderEmail": "no-reply@exemplo.com",
    "SenderPassword": "..."
  },
  "Authentication": {
    "Google": { "ClientId": "...", "ClientSecret": "..." },
    "Microsoft": { "ClientId": "...", "ClientSecret": "..." }
  }
}
```

Restaura, aplica migrations e corre:

```bash
dotnet restore

dotnet ef database update \
  --project CountryQuiz.Infrastructure \
  --startup-project CountryQuizAPI

dotnet run --project CountryQuizAPI
```

A API sobe com Swagger disponível em `/swagger` (ambiente de desenvolvimento). As migrations e o seed de dados iniciais (países, categorias, perguntas) correm automaticamente no arranque.

## Testes

```bash
dotnet test
```

Estrutura de testes por camada:
- **Domain** — invariantes das entidades (`Player`, `GameSession`), sem mocks
- **Application** — orquestração dos serviços, com Moq a substituir repositórios e serviços externos
- **Infrastructure** — repositórios contra EF Core InMemory

## Migrations

```bash
# Adicionar uma migration
dotnet ef migrations add NomeDaMigration \
  --project CountryQuiz.Infrastructure \
  --startup-project CountryQuizAPI

# Aplicar
dotnet ef database update \
  --project CountryQuiz.Infrastructure \
  --startup-project CountryQuizAPI
```

O projeto usa uma `AppDbContextFactory` (`IDesignTimeDbContextFactory`) para que os comandos de migration não dependam de arrancar toda a aplicação — só o necessário para construir o `DbContext`.

## Integração Contínua

Todo Pull Request corre automaticamente:
- Build em Release
- Testes unitários
- Validação de migrations contra um PostgreSQL descartável, para apanhar problemas de schema antes de chegarem a produção

O `main` está protegido — não aceita push direto, só merge via PR com o CI a passar.

## Estrutura de entidades principais

| Entidade | Responsabilidade |
|---|---|
| `Player` | Identidade do jogador, vidas, nível, pontuação, tokens de autenticação/reset |
| `GameSession` | Uma partida — perguntas respondidas, pontuação, tempo por pergunta |
| `GameAnswer` | Registo individual de cada resposta dada numa sessão |
| `Question` | Banco de perguntas, gerido por seed |

## Contribuir

Este é primariamente um projeto pessoal/case study, mas issues e sugestões são bem-vindas. Antes de abrir um PR, confirma que:
- Os testes passam localmente (`dotnet test`)
- Seguiste [Conventional Commits](https://www.conventionalcommits.org/) nas mensagens

## Autor

**Dário Prazeres** — Full Stack Developer, Luanda, Angola
Escrevo sobre o processo de construir isto (incluindo os erros pelo caminho) em [darioprazeres.substack.com](https://darioprazeres.substack.com) e [dev.to/darioprazeres](https://dev.to/darioprazeres).

---

*Este README documenta o estado do projeto após a migração para Clean Architecture. Partes do backend ainda estão a ser migradas de um desenho anterior — consulta os commits e PRs para acompanhar o progress