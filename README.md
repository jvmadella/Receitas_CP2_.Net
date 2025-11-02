# ReceitasMVC (ASP.NET Core MVC - .NET 8)

O projeto **ReceitasMVC** consiste em uma aplicação web desenvolvida com **ASP.NET Core MVC**, cujo objetivo é realizar o **cadastro e gerenciamento de receitas culinárias**.
Os dados são mantidos em memória, conforme especificado no enunciado da atividade.

## Principais Funcionalidades

* Operações de **CRUD** (criação, leitura, atualização e exclusão) realizadas via navegador.
* **Pesquisa** de receitas pelo nome.
* **Enumeração de categorias**: Doce, Salgada, Fitness, Vegana e Bebidas.
* Uso de **Tag Helpers** para integração entre Model e View.
* **Confirmação de exclusão** antes da remoção definitiva.
* Interface simples e responsiva, construída com **Bootstrap**.

## Estrutura Geral

* **Model:** `Receita.cs` — define as propriedades e categorias.
* **Controller:** `ReceitasController.cs` — gerencia as ações de CRUD e pesquisa.
* **Views:** `Index`, `Form` e `Delete` — implementam as telas de interação com o usuário.

## Execução

1. Extraia o projeto e abra no **Visual Studio 2022**.
2. Compile e execute a aplicação (F5).
3. Acesse o sistema no navegador pela rota `/Receitas`.

## Considerações

O projeto atende aos requisitos propostos, demonstrando a aplicação dos conceitos de MVC, manipulação de dados em memória, utilização de diferentes tipos de dados e boas práticas de desenvolvimento web em .NET.

