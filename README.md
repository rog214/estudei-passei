# EstudeiPassei

![.NET 10](https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![Angular](https://img.shields.io/badge/Angular-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![TypeScript](https://img.shields.io/badge/TypeScript-3178C6?style=for-the-badge&logo=typescript&logoColor=white)
![SQLite](https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white)

Aplicação Full Stack de organização de estudos construída com **.NET 10** e **Angular**, reunindo espaços por disciplina, Pomodoro com rádio Lo-Fi sem anúncios, gestão de tarefas, anotações com salvamento automático e flashcards 3D com repetição espaçada.

## Demonstração ao Vivo

A aplicação está publicada e pode ser testada diretamente (inclusive sem cadastro, pelo Modo Demo):
**[Acessar EstudeiPassei](https://estudeipassei.runasp.net/)**

## Funcionalidades

- **Espaços de trabalho por disciplina:** criação, renomeação e exclusão de espaços independentes.
- **Gestão de tarefas:** listas separadas (*A Fazer* e *Concluídas*), barra de progresso, reordenação por arraste e anotações individuais por tarefa.
- **Editor de anotações:** contador de palavras e sincronização automática com o backend.
- **Flashcards 3D com repetição espaçada:** revisão com efeito flip 3D e agendamento dinâmico (*Difícil* / *Fácil*).
- **Sessão Foco (Pomodoro + Lo-Fi):** cronômetro radial de 25 minutos integrado a streaming de áudio Lo-Fi sem propagandas (com fallback automático).
- **Autenticação segura:** cadastro/login com hash **BCrypt**, **JWT Bearer** de curta duração (15 min), **Refresh Token** rotativo em cookie `HttpOnly` com detecção de reuso, revogação no logout e Rate Limiting.
- **Modo Demo:** acesso imediato com 3 espaços pré-populados localmente no navegador, sem necessidade de criar conta.
- **Tema claro e escuro:** alternância entre *Sálvia & Pedra* (claro) e *Sálvia Noturna* (escuro), totalmente responsivo para mobile.

## Stack e Arquitetura

- **Backend:** C#, ASP.NET Core (.NET 10), Entity Framework Core, SQLite, JWT Bearer, BCrypt.Net — estruturado em camadas (`Controllers → Services → Repositories → Data`)
- **Frontend:** Angular, TypeScript, RxJS, CSS puro com tokens semânticos

## Como executar localmente

### 1. Backend (`EstudeiPassei.Api`)

Configure o segredo JWT em `EstudeiPassei.Api/.env` (ou via variáveis de ambiente):

```env
JwtSettings__Secret=sua-chave-secreta-com-pelo-menos-32-caracteres
```

Execute a API:

```bash
cd EstudeiPassei.Api
dotnet run
```

O banco SQLite e as tabelas são criados automaticamente na inicialização.

### 2. Frontend (`EstudeiPassei.Client`)

```bash
cd EstudeiPassei.Client
npm install
npm start
```

Acesse `http://localhost:4200`.

## Estrutura do projeto

```text
EstudeiPassei/
├── EstudeiPassei.Api/      # API REST (.NET 10 + EF Core + SQLite)
└── EstudeiPassei.Client/   # SPA Angular
```
