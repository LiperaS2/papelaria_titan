## Integrantes

-   Felipe Rodrigues Lima --- 924204241
-   Jean Carlo Alves Silva --- 924202043
-   Kauã Sérgio Moscaliuc Moraes --- 924202568
-   Vinicios Adelino Alves --- 924202198

# Papelaria Titan

Sistema desktop para gerenciamento das operações de uma papelaria,
desenvolvido como projeto acadêmico. A aplicação centraliza informações
de usuários, clientes, produtos, categorias, fornecedores, compras,
vendas e estoque.

## Objetivo

O projeto aplica conceitos de modelagem de banco de dados, MySQL,
programação orientada a objetos, Windows Forms, padrão DAO, operações
CRUD e integração entre aplicação desktop e banco de dados.

## Tecnologias utilizadas

-   **Linguagem:** C#
-   **Interface desktop:** Windows Forms
-   **Plataforma:** .NET Framework 4.7.2
-   **Banco de dados:** MySQL
-   **Conector:** MySql.Data (MySQL Connector/NET)
-   **IDE recomendada:** Visual Studio com suporte a Windows Forms e
    .NET Framework
-   **Versionamento:** Git e GitHub

## Funcionalidades

-   Login de usuários.
-   Cadastro e gerenciamento de usuários.
-   Cadastro e gerenciamento de clientes.
-   Cadastro e gerenciamento de categorias.
-   Cadastro e gerenciamento de produtos.
-   Cadastro e gerenciamento de fornecedores.
-   Consulta e controle de estoque.
-   Registro de movimentações de estoque.
-   Registro de compras e itens de pedidos de compra.
-   Registro de vendas e itens vendidos.
-   Consulta ao histórico e relatório de vendas.
-   Tela principal para acesso aos módulos do sistema.

## Organização do projeto

A estrutura principal do repositório está organizada da seguinte
maneira:

``` text
papelaria_titan/
├── Modelos/
│   └── Modelo Fisico.pdf
├── Script_banco/
│   ├── papelaria_titan_categorias.sql
│   ├── papelaria_titan_clientes.sql
│   ├── papelaria_titan_estoque.sql
│   ├── papelaria_titan_fornecedor_produto.sql
│   ├── papelaria_titan_fornecedores.sql
│   ├── papelaria_titan_itens_pedido_compra.sql
│   ├── papelaria_titan_itens_venda.sql
│   ├── papelaria_titan_movimentacoes_estoque.sql
│   ├── papelaria_titan_pedidos_compra.sql
│   ├── papelaria_titan_produto_promocao.sql
│   ├── papelaria_titan_produtos.sql
│   ├── papelaria_titan_promocoes.sql
│   ├── papelaria_titan_usuarios.sql
│   └── papelaria_titan_vendas.sql
└── papelaria_titan/
    ├── PapelariaTitan/
    │   ├── DAO/
    │   ├── Forms/
    │   ├── Infra/
    │   ├── Models/
    │   └── segurança/
    ├── Properties/
    ├── App.config
    ├── Program.cs
    ├── packages.config
    └── papelaria_titan.csproj
```

### Organização em camadas

-   **Models:** classes que representam as entidades e os dados
    utilizados pelo sistema.
-   **DAO (Data Access Object):** classes responsáveis pelo acesso e
    pela persistência dos dados no banco.
-   **Forms:** telas da aplicação Windows Forms.
-   **Infra:** contém a classe responsável pela conexão com o MySQL.
-   **Script_banco:** scripts SQL para criação das tabelas.
-   **Modelos:** documentação do modelo físico do banco de dados.

## Banco de dados

O banco de dados utilizado chama-se `papelaria_titan`. Os scripts
disponibilizados criam 14 tabelas:

1.  `usuarios`
2.  `clientes`
3.  `categorias`
4.  `fornecedores`
5.  `produtos`
6.  `vendas`
7.  `itens_venda`
8.  `pedidos_compra`
9.  `itens_pedido_compra`
10. `estoque`
11. `promocoes`
12. `fornecedor_produto`
13. `produto_promocao`
14. `movimentacoes_estoque`

### Relacionamentos muitos-para-muitos

O modelo utiliza tabelas associativas para representar os seguintes
relacionamentos N:N:

  Entidades relacionadas       Tabela associativa
  ---------------------------- -----------------------
  Venda e Produto              `itens_venda`
  Fornecedor e Produto         `fornecedor_produto`
  Produto e Promoção           `produto_promocao`
  Pedido de compra e Produto   `itens_pedido_compra`

As chaves primárias identificam os registros, enquanto as chaves
estrangeiras estabelecem os relacionamentos entre as tabelas. As tabelas
de itens registram os produtos e suas quantidades e valores em vendas e
pedidos de compra. A tabela `movimentacoes_estoque` registra operações
de movimentação, enquanto `estoque` mantém as quantidades disponíveis e
mínimas.

## Configuração do banco de dados

### Pré-requisitos

-   MySQL Server instalado e em execução.
-   MySQL Workbench ou outro cliente MySQL.
-   Permissão para criar bancos de dados e tabelas.

### 1. Criar o banco

No MySQL Workbench, abra uma nova aba SQL e execute:

``` sql
CREATE DATABASE papelaria_titan
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE papelaria_titan;
```

### 2. Importar os scripts

Execute os arquivos da pasta `Script_banco` na ordem abaixo, respeitando
as dependências das chaves estrangeiras:

1.  `papelaria_titan_categorias.sql`
2.  `papelaria_titan_clientes.sql`
3.  `papelaria_titan_usuarios.sql`
4.  `papelaria_titan_fornecedores.sql`
5.  `papelaria_titan_promocoes.sql`
6.  `papelaria_titan_produtos.sql`
7.  `papelaria_titan_estoque.sql`
8.  `papelaria_titan_fornecedor_produto.sql`
9.  `papelaria_titan_vendas.sql`
10. `papelaria_titan_itens_venda.sql`
11. `papelaria_titan_pedidos_compra.sql`
12. `papelaria_titan_itens_pedido_compra.sql`
13. `papelaria_titan_produto_promocao.sql`
14. `papelaria_titan_movimentacoes_estoque.sql`

## Configuração da conexão com o MySQL

A classe de conexão está localizada em:

``` text
papelaria_titan/PapelariaTitan/Infra/ConexaoMySQL.cs
```

A configuração descrita no documento do projeto utiliza:

  Parâmetro   Valor
  ----------- -------------------
  Servidor    `localhost`
  Porta       `3308`
  Banco       `papelaria_titan`
  Usuário     `root`

Ajuste servidor, porta, usuário e senha conforme a instalação do MySQL
no computador em que a aplicação será executada.


## Como abrir e executar a aplicação

### Pré-requisitos

-   Windows.
-   Visual Studio com suporte ao Windows Forms e ao .NET Framework
    4.7.2.
-   .NET Framework 4.7.2 Developer Pack/Targeting Pack.
-   MySQL Server configurado conforme as instruções anteriores.

### Passos

1.  Clone ou baixe este repositório.
2.  Abra `papelaria_titan.slnx` no Visual Studio. Se a versão instalada
    não oferecer suporte ao formato `.slnx`, abra diretamente
    `papelaria_titan/papelaria_titan.csproj`.
3.  Aguarde a restauração dos pacotes NuGet declarados em
    `packages.config`.
4.  Confira e ajuste a conexão com o banco em `ConexaoMySQL.cs`.
5.  Inicie o MySQL e confirme que o banco `papelaria_titan` e suas
    tabelas foram criados.
6.  Compile a solução.
7.  Execute o projeto pelo Visual Studio.

O fluxo da aplicação inicia pela tela de login. Para autenticar, é
necessário cadastrar um usuário ou inserir previamente um usuário válido
no banco de dados.

## Telas do sistema

O documento do projeto apresenta capturas de tela das seguintes áreas:

-   Login e cadastro de usuário.
-   Menu principal.
-   Gerenciamento de produtos e categorias.
-   Gerenciamento de clientes e fornecedores.
-   Controle e movimentações de estoque.
-   Registro de vendas e relatório de vendas.
-   Registro de compras.
-   Gerenciamento de usuários.

## Screenshots do sistema

https://private-user-images.githubusercontent.com/198592662/722821209-b90fb560-0511-4300-a893-c39d078bee6a.png?jwt=eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJpc3MiOiJnaXRodWIuY29tIiwiYXVkIjoicmF3LmdpdGh1YnVzZXJjb250ZW50LmNvbSIsImtleSI6ImtleTUiLCJleHAiOjE3OTU5ODU0MzQsIm5iZiI6MTc5NTk4NTEzNCwicGF0aCI6Ii8xOTg1OTI2NjIvNzIyODIxMjA5LWI5MGZiNTYwLTA1MTEtNDMwMC1hODkzLWMzOWQwNzhiZWU2YS5wbmc_WC1BbXotQWxnb3JpdGhtPUFXUzQtSE1BQy1TSEEyNTYmWC1BbXotQ3JlZGVudGlhbD1BS0lBVkNPRFlMU0E1M1BRSzRaQSUyRjIwMjYxMTI5JTJGdXMtZWFzdC0xJTJGczMlMkZhd3M0X3JlcXVlc3QmWC1BbXotRGF0ZT0yMDI2MTEyOVQyMDQ1MzRaJlgtQW16LUV4cGlyZXM9MzAwJlgtQW16LVNpZ25hdHVyZT03MWExZGM3YjljZGU1NDk1ZjNlNDFhMjUyYTA5OGIwZTZlZDM5NTZkY2I5ZjE4NTU0MjZiM2E2M2ZiZmY0MWNlJlgtQW16LVNpZ25lZEhlYWRlcnM9aG9zdCZyZXNwb25zZS1jb250ZW50LXR5cGU9aW1hZ2UlMkZwbmcifQ.E6aRU5yNiRJ4Eg3a9hWtPN4zUh2O07FTT3LpsHR3bs0

------------------------------------------------------------------------

**Papelaria Titan --- Projeto acadêmico, São Paulo, 2026.**
