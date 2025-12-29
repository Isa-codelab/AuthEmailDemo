AuthEmailDemo - Identity & Mailtrap API

Este projeto é uma API simples de autenticação desenvolvida com ASP.NET Core, utilizando o sistema de Identity nativo para gerenciamento de usuários e o Mailtrap para o fluxo de confirmação de e-mail.
## 🛠 Tecnologias Utilizadas

    Runtime: .NET 8.0 

    Banco de Dados: PostgreSQL (via Entity Framework Core)

    Autenticação: ASP.NET Core Identity

    Serviço de E-mail: Mailtrap (Protocolo SMTP)

    Documentação: Swagger (Swashbuckle)

## Arquitetura do Projeto

O projeto segue o padrão MVC (focado em Web API) com injeção de dependência para serviços de e-mail.
Componentes Principais:

    AppDbContext: Gerencia a conexão com o PostgreSQL e as tabelas de segurança.

    AuthController: Gerencia as rotas de Registro e Confirmação de E-mail.

    EmailSendAsync: Serviço desacoplado que utiliza SmtpClient para envio de mensagens.

🚀 Como Executar o Projeto
1. Pré-requisitos

    SDK do .NET instalado.

    Instância do PostgreSQL rodando.

    Conta no Mailtrap para testes de e-mail.

## 2 Configuração por Variáveis de Ambiente

Este projeto não utiliza secrets no appsettings.json.
Todas as credenciais são lidas via variáveis de ambiente.

📧 Mailtrap (SMTP)

        MailTrap__Host=sandbox.smtp.mailtrap.io
        MailTrap__Port=2525
        MailTrap__Username=SEU_USERNAME
        MailTrap__Password=SEU_PASSWORD

🐳 Banco de Dados com Docker (Opcional)

Este projeto inclui um arquivo docker-compose.yml para facilitar a execução
do PostgreSQL em ambiente local, sem necessidade de instalação manual do banco.

📦 Subindo o PostgreSQL com Docker

Na raiz do projeto, execute:

        docker compose up -d


Isso irá iniciar um container PostgreSQL com persistência de dados via volume Docker.

        Host: localhost

        Porta: 5432

        Banco: postgres

        Usuário: postgres

        Senha: postgres

Os dados do banco são persistidos no volume postgres_data, mesmo após o container ser encerrado.

🔗 Conexão da API com o Banco Dockerizado

Ao utilizar o PostgreSQL via Docker, configure a variável de ambiente:

        ConnectionStrings__AppAuthEmailDB=Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=postgres


📌 Caso a API também seja executada dentro de um container no futuro, o valor de Host
deverá ser alterado para o nome do serviço definido no docker-compose.yml:

    ConnectionStrings__AppAuthEmailDB=Host=db;Port=5432;Database=postgres;Username=postgres;Password=postgres

⚠️ Observação Importante

As variáveis definidas no docker-compose.yml (POSTGRES_USER, POSTGRES_PASSWORD,
POSTGRES_DB) são aplicadas apenas na primeira inicialização do container.

Caso essas variáveis sejam alteradas posteriormente, será necessário remover o volume:

    docker compose down -v
    docker compose up -d


3. Migrations (Banco de Dados)

Execute os comandos abaixo para criar as tabelas do Identity:

Bash

    dotnet ef migrations add InitialCreate
    dotnet ef database update

4. Execução

Bash

    dotnet run

Acesse a documentação interativa em: http://localhost:5265/swagger/index.html
📧 Fluxo de Autenticação

    Registro: O usuário envia e-mail e senha via POST /api/auth/register.

    Token: O sistema gera um token de confirmação e envia um link para o Mailtrap.

    Confirmação: Ao clicar no link, o endpoint GET /api/auth/ConfirmEmail valida o token no banco.

    Acesso: Após a confirmação, o usuário está apto a realizar o login e acessar rotas protegidas.

## 📌 Endpoints Principais
Método	Rota	Descrição

POST	/api/auth/register	Cria novo usuário e envia e-mail.

GET	/api/auth/ConfirmEmail	Valida o e-mail do usuário via link.

## ⚠️ Observação sobre rotas do Identity

Este projeto utiliza `AddIdentityApiEndpoints`, que registra automaticamente endpoints
padrão do ASP.NET Core Identity (como login, logout, reset de senha, etc.).

Essas rotas aparecem no Swagger mesmo não tendo sido criadas manualmente.
O foco do projeto está nos endpoints definidos no `AuthController`, utilizados
para estudar o fluxo de confirmação de e-mail e autenticação.


## 📝 Notas de Versão

    Nota: Este projeto foi configurado para ser compatível com as versões mais recentes do ecossistema .NET, utilizando AddIdentityApiEndpoints para facilitar a criação de rotas de autenticação sem a necessidade de Views complexas.

## Este projeto foi desenvolvido com o objetivo de:

Aprender e entender um pouco sobre como funciona o backend em ambiente .NET

Aprendizagem e curiosidade sobre essa forma de autenticação 