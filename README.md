# Chapter API

API REST desenvolvida em ASP.NET Core para gerenciamento de livros e usuários.

## Tecnologias utilizadas

- C#
- ASP.NET Core 11
- Entity Framework Core
- SQL Server
- JWT (JSON Web Token)
- Swagger / OpenAPI

## Arquitetura

O projeto utiliza uma organização baseada no padrão MVC, com separação de responsabilidades:

- **Models:** representam as entidades e os dados da aplicação.
- **Controllers:** recebem e processam as requisições HTTP.
- **Repositories:** realizam as operações de acesso aos dados.
- **Context:** estabelece a comunicação com o banco de dados.

## Funcionalidades

- Cadastro de livros.
- Consulta de todos os livros.
- Consulta de livro por ID.
- Atualização completa de livros.
- Atualização parcial de livros.
- Exclusão de livros.
- Autenticação de usuários com JWT.

## Endpoints

### Autenticação

| Método | Rota | Descrição |
|---|---|---|
| POST | /api/Auth/login | Realiza o login e gera um token JWT |

### Livros

| Método | Rota | Descrição |
|---|---|---|
| GET | /api/Livros | Lista todos os livros |
| GET | /api/Livros/{id} | Busca um livro por ID |
| POST | /api/Livros | Cadastra um livro |
| PUT | /api/Livros/{id} | Atualiza todos os dados de um livro |
| PATCH | /api/Livros/{id} | Atualiza parcialmente um livro |
| DELETE | /api/Livros/{id} | Exclui um livro |

## Autenticação

Os endpoints de livros são protegidos por autenticação JWT.

Para acessar essas rotas:

1. Realize o login pelo endpoint POST /api/Auth/login.
2. Copie o token retornado.
3. Informe o token no botão Authorize do Swagger.

## Documentação

A documentação interativa é disponibilizada pelo Swagger:

https://localhost:7033/swagger

## Banco de dados
## Configuração do projeto

1. Clone o repositório.
2. Copie o arquivo `appsettings.example.json`.
3. Renomeie a cópia para `appsettings.Development.json`.
4. Configure a conexão com seu SQL Server.
5. Defina uma chave JWT própria.
6. Execute o projeto pelo Visual Studio.

Não publique o arquivo `appsettings.Development.json`, pois ele contém configurações privadas.

O projeto utiliza SQL Server e Entity Framework Core para persistência dos dados.

As entidades principais são:

- Livro
- Usuario
