namespace Store.Application.Abstractions;

public sealed class ConcurrencyException(Exception inner)
    : Exception("O pedido foi alterado por outra operação. Recarregue e tente de novo.", inner);
