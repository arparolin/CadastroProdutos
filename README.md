
# CadastroProdutos

Projeto de cadastro de produtos desenvolvido como aplicação web utilizando ASP.NET Core MVC.

## Tecnologias utilizadas

- C#
- .NET 9
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- Razor Views
- Bootstrap

## Pré-requisitos

Para executar o projeto, é necessário ter instalado:

- .NET 9 SDK
- SQL Server (instância local)
- Visual Studio 2022 ou superior (opcional, mas recomendado)

## Configuração do banco de dados

O projeto utiliza o SQL Server com Entity Framework Core.

Antes de executar a aplicação, configure a string de conexão no arquivo `appsettings.json`, informando o nome da sua instância do SQL Server.

Exemplo:

    "ConnectionStrings": {
      "DefaultConnection": "Server=.\\NOME_DA_INSTANCIA;Database=ProdutosDB;Trusted_Connection=True;TrustServerCertificate=True;"
    }

Substitua `NOME_DA_INSTANCIA` pelo nome da instância instalada na máquina.

## Como executar o projeto

1. Clone o repositório:

       git clone https://github.com/arparolin/CadastroProdutos.git

2. Abra a pasta do projeto no Visual Studio ou no terminal.

3. Build.

4. Configure a conexão com o SQL Server conforme explicado anteriormente.

5. Execute as migrations para criar o banco de dados

6. Execute a aplicação

A aplicação estará disponível no endereço informado pelo terminal após sua inicialização.

## Funcionalidades

- Cadastro de produtos.
- Listagem de produtos.
- Edição de produtos.
- Exclusão de produtos.
- Validação dos dados informados.
