export const SALDO_INICIAL = 1000000

export function calcularSaldo(transacciones, idIgnorar = null)
{
    let saldo = SALDO_INICIAL

    for (const transaccion of transacciones)
    {
        if (transaccion.id == idIgnorar)
        {
            continue
        }
        if (transaccion.accion == "purchase")
        {
            saldo -= transaccion.dinero
        }
        else
        {
            saldo += transaccion.dinero
        }
    }

    return saldo
}

export function calcularCantidadCripto(transacciones, idCriptomoneda, idIgnorar = null)
{
    let cantidad = 0

    for (const transaccion of transacciones)
    {
        if (transaccion.id == idIgnorar)
        {
            continue
        }
        if (transaccion.criptoMoneda.id == idCriptomoneda)
        {
            if (transaccion.accion == "purchase")
            {
                cantidad += transaccion.cantidad
            }
            else
            {
                cantidad -= transaccion.cantidad
            }
        }
    }

    return cantidad
}
