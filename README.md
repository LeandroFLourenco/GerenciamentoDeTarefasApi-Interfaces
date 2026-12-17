# GerenciamentoDeTarefasApi

API REST em ASP.NET Core para gerenciamento de tarefas (To-Do List), refatorada com **interfaces** e **injeção de dependência** para desacoplar as camadas.

> Esta é a versão refatorada do projeto.

## Tecnologias

- C# / .NET
- ASP.NET Core Web API
- Armazenamento em memória (lista), sem banco de dados

### O que mudou nesta versão

- Criação de interfaces para o service e o repositório
- Os controllers e services dependem das **interfaces**, não das classes concretas
- As implementações são registradas no `Program.cs` via injeção de dependência

Isso facilita trocar a implementação (por exemplo, sair da lista em memória para um banco de dados) sem alterar os controllers, e permite criar testes unitários com mocks.
