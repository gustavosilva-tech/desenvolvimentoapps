# StoreApp UWP — Sistema de Gestão de Loja de Roupa

Aplicação Universal Windows Platform (UWP) para gestão de stock, vendas e clientes de uma loja de roupa, desenvolvida em C# com arquitetura Clean e padrão MVVM.

## Descrição

O projeto permite gerir produtos, categorias, fornecedores, clientes, encomendas e funcionários de uma loja de roupa, com operações completas de CRUD e funcionalidades de negócio que relacionam múltiplas entidades.

## Tecnologias

- C# / Visual Studio Community 2022
- Universal Windows Platform (UWP) SDK
- Entity Framework Core + SQLite
- Padrão MVVM com Data Binding
- Arquitetura Clean (3 camadas)

## Entidades (6)

- Produto
- Categoria
- Fornecedor
- Cliente
- Encomenda
- LinhaEncomenda / Funcionário

## Relacionamentos

- Categoria → Produto (1-para-muitos)
- Fornecedor → Produto (1-para-muitos)
- Cliente → Encomenda (1-para-muitos)
- Produto ↔ Encomenda (muitos-para-muitos, via LinhaEncomenda)

## Funcionalidades originais

1. Registo de venda com atualização automática de stock (Produto + Encomenda)
2. Relatório de produtos mais vendidos por categoria (Categoria + Produto + Encomenda)
3. Histórico de compras por cliente (Cliente + Encomenda)
4. Alerta de reposição de stock por fornecedor (Fornecedor + Produto)
5. Aplicação de desconto por volume de compra ao cliente (Cliente + Encomenda + Produto)

## Como executar

1. Clonar o repositório: `git clone <url-do-repo>`
2. Abrir a solução `.sln` no Visual Studio 2022
3. Restaurar pacotes NuGet
4. Definir StoreApp.UI como projeto de arranque
5. Aplicar as migrações do EF Core: `Update-Database` na Package Manager Console
6. Executar (F5)
