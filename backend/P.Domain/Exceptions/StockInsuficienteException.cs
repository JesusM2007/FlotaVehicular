namespace P.Domain.Exceptions;

public sealed class StockInsuficienteException(decimal disponible, decimal requerido)
    : BusinessException(
        $"El stock cambió durante la operación. Disponible: {disponible}; requerido: {requerido}.",
        "STOCK_INSUFICIENTE");
