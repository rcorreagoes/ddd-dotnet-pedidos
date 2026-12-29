# DDD na prática com .NET 11

API de pedidos de uma loja. É pequena de propósito: serve para ver cada conceito de Domain-Driven Design funcionando em código.

## Como rodar

Você só precisa do SDK do .NET 11.

```bash
dotnet test
dotnet run --project src/Store.Api
```

A API sobe em `http://localhost:5001`. As chamadas prontas estão em [orders.http](orders.http). O banco é um arquivo SQLite, `store.db`, criado na primeira execução.

## As regras do negócio

- Um pedido vazio não pode ser confirmado.
- Os itens só mudam enquanto o pedido é rascunho.
- Adicionar o mesmo produto soma a quantidade. Se o preço for diferente, o item é recusado.
- A quantidade é sempre positiva, e moedas não se misturam.
- Só um pedido confirmado pode ser enviado.
- Um pedido enviado não pode ser cancelado.

## Estrutura

```
Store.Api  ->  Store.Infrastructure  ->  Store.Application  ->  Store.Domain
 (HTTP)         (EF Core, SQLite)         (casos de uso)         (regras)
```

`Store.Domain` não referencia nenhum projeto nem pacote. Se alguém tentar usar o EF Core ali, o código não compila.

## Roteiro de estudo

Leia nesta ordem:

1. **Linguagem ubíqua:** [OrderTests.cs](tests/Store.Domain.Tests/OrderTests.cs). Os nomes dos testes são as regras do negócio.
2. **Objeto de valor:** [Money.cs](src/Store.Domain/Orders/Money.cs) e [Quantity.cs](src/Store.Domain/Orders/Quantity.cs). São imutáveis, comparados pelo conteúdo e sempre válidos.
3. **Agregado:** [Order.cs](src/Store.Domain/Orders/Order.cs). É a única porta para alterar um pedido.
4. **Entidade interna:** [OrderLine.cs](src/Store.Domain/Orders/OrderLine.cs). Só o domínio consegue alterá-la.
5. **Evento de domínio:** [OrderConfirmed.cs](src/Store.Domain/Orders/Events/OrderConfirmed.cs) e quem reage a ele, [LogOrderConfirmation.cs](src/Store.Infrastructure/Events/LogOrderConfirmation.cs).
6. **Repositório:** a interface fica no domínio, em [IOrderRepository.cs](src/Store.Domain/Orders/IOrderRepository.cs). A implementação fica em [OrderRepository.cs](src/Store.Infrastructure/Persistence/OrderRepository.cs).
7. **Casos de uso:** [OrderUseCases.cs](src/Store.Application/Orders/OrderUseCases.cs). Carregam, pedem a operação e gravam, sem regra de negócio.
8. **Persistência:** [OrderConfiguration.cs](src/Store.Infrastructure/Persistence/OrderConfiguration.cs). Todo o mapeamento fica fora do domínio.

### Por que o agregado tem uma versão?

Imagine duas requisições ao mesmo tempo: uma confirma o pedido e a outra adiciona um item. Cada uma, sozinha, é válida. Juntas, elas deixariam um item novo em um pedido já confirmado. A propriedade `Version` faz a segunda gravação falhar, e a API responde 409.

### Exercícios

1. Exija um motivo para cancelar um pedido.
2. Limite cada pedido a 20 produtos diferentes.
3. Crie o evento `OrderShipped` e um handler para ele.

Comece sempre pelo teste. Passar um dado novo por `OrderUseCases` é normal. Se você precisar de um `if` de negócio ali, a regra está no lugar errado.

## Simplificações

| Aqui | Em produção |
|---|---|
| O preço vem na requisição | Busque o preço em um catálogo; nunca confie no cliente |
| O evento sai depois do commit e pode se perder | Padrão Outbox |
| `EnsureCreated` cria o banco | Migrations |
| Sem autenticação | Autenticação e autorização |
| Um único contexto delimitado | Vários, conforme o negócio |

## Licença

[MIT](LICENSE)
