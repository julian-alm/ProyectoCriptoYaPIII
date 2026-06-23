<template>

<div class="historial-container">

    <h1>Historial</h1>

    <RouterLink class="volver" to="/compra-venta">← Volver al mercado</RouterLink>

    <div v-for="transaccion in transacciones" :key="transaccion.id" class="tarjeta">

        <div class="informacion">
            <div class="encabezado">
                <h2>{{ transaccion.criptoMoneda.nombre }}</h2>
                <span :class="transaccion.accion == 'purchase' ? 'badge compra' : 'badge venta'">{{ transaccion.accion == "purchase" ? "Compra" : "Venta" }}</span>
            </div>

            <p><strong>Cantidad:</strong> {{ transaccion.cantidad }} {{ transaccion.criptoMoneda.codigo }}</p>
            <p><strong>Monto:</strong> ${{ transaccion.dinero.toFixed(2) }}</p>
            <p><strong>Fecha:</strong> {{ transaccion.fecha }}</p>

            <div v-if="esAdmin" class="acciones-admin">
                <button @click="editar(transaccion)">Editar</button>
                <button class="eliminar" @click="eliminar(transaccion.id)">Eliminar</button>
            </div>
        </div>

        <div v-if="transaccionEditando != null && transaccionEditando.id == transaccion.id" class="editor">
            <h3>Editar transacción</h3>
            <label>Cantidad</label>
            <input type="number" step="0.000001" v-model="transaccionEditando.cantidad">

            <div class="editor-botones">
                <button @click="guardarCambios">Guardar</button>
                <button class="cancelar" @click="cancelarEdicion">Cancelar</button>
            </div>
        </div>
    </div>
</div>

</template>

<script setup>

import { RouterLink } from "vue-router"
import { ref, onMounted } from "vue"
import { calcularSaldo } from "../utils/saldo"
import { calcularCantidadCripto } from "../utils/saldo"

const transacciones = ref([])
const usuario = JSON.parse(localStorage.getItem("usuario"))
const esAdmin = usuario.esAdmin
const transaccionEditando = ref(null)
const saldoDisponible = ref(0)

async function cargarTransacciones()
{
    const usuario = JSON.parse(localStorage.getItem("usuario"))

    console.log(usuario)
    try
    {
        const respuesta = await fetch("https://localhost:7131/Api/ObtenerTransaccionesUsuario/Usuario/" + usuario.id)
        const datos = await respuesta.json()

        transacciones.value = datos

        datos.forEach(datos => {
    console.log(typeof datos.fecha)
});
    }
    catch(error)
    {
        console.log(error)
    }
}

async function eliminar(id)
{
    if (!confirm("¿Está seguro de eliminar esta transacción?"))
    {
        return
    }

    try
    {
        const respuesta = await fetch("https://localhost:7131/Api/EliminarTransaccion/" + id + "/" + usuario.id,
            {
                method: "DELETE"
            }
        )
        if (!respuesta.ok)
        {
            alert("No se pudo eliminar la transacción.")
            return
        }

        alert("Transacción eliminada.")
        cargarTransacciones()
    }
    catch(error)
    {
        console.log(error)
    }
}

function editar(transaccion)
{
    transaccionEditando.value = { ...transaccion }      // Crea una copia de la transaccion
}

async function guardarCambios()
{
    
    const saldo = calcularSaldo(transacciones.value, transaccionEditando.value.id)      // Calculamos el saldo y las criptomonedas ignorando la transacción que se está editando
    const cantidadDisponible = calcularCantidadCripto(transacciones.value, transaccionEditando.value.criptoMoneda.id, transaccionEditando.value.id)
    const precioUnitario = transaccionEditando.value.dinero / transaccionEditando.value.cantidad        // Precio unitario que tenía la transacción originalmente
    const nuevoDinero = precioUnitario * Number(transaccionEditando.value.cantidad)     // Nuevo importe total

    // Validación para compras
    if (transaccionEditando.value.accion == "purchase")
    {
        if (nuevoDinero > saldo)
        {
            alert("Saldo insuficiente.")
            return
        }
    }

    // Validación para ventas
    if (transaccionEditando.value.accion == "sale")
    {
        if (Number(transaccionEditando.value.cantidad) > cantidadDisponible)
        {
            alert("No posee suficientes criptomonedas.")
            return
        }
    }

    // Actualizamos el importe para mantener coherencia
    transaccionEditando.value.dinero = nuevoDinero

    try
    {
        console.log(JSON.stringify(transaccionEditando.value, null, 2))
        console.log(transaccionEditando.value)
        const respuesta = await fetch("https://localhost:7131/Api/EditarTransaccion/" + transaccionEditando.value.id,
            {
                method: "PATCH",
                headers:
                {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(transaccionEditando.value)
            }
        )

        if (!respuesta.ok)
        {
            alert("No se pudo actualizar la transacción.")
            return
        }

        alert("Transacción actualizada correctamente.")
        transaccionEditando.value = null
        await cargarTransacciones()
        await cargarSaldo()
    }
    catch(error)
    {
        console.log(error)
    }
}

function cancelarEdicion()
{
    transaccionEditando.value = null
}

async function cargarSaldo()
{
    const usuario = JSON.parse(localStorage.getItem("usuario"))

    try
    {
        const respuesta = await fetch("https://localhost:7131/Api/ObtenerTransaccionesUsuario/Usuario/" + usuario.id)
        const datos = await respuesta.json()
        
        transacciones.value = datos 
        saldoDisponible.value = calcularSaldo(datos)
    }
    catch(error)    
    {
        console.log(error)
    }
}

onMounted(() => {
    cargarTransacciones()
    cargarSaldo()
})

</script>

<style scoped>
.historial-container {
    max-width: 1100px;
    margin: auto;
    padding: 40px;
}

.historial-container h1 {
    text-align: center;
    color: #312e81;
    margin-bottom: 25px;
    font-size: 2.5rem;
}

.volver {
    display: inline-block;
    margin-bottom: 25px;
    text-decoration: none;
    background: white;
    color: #6366f1;
    padding: 12px 20px;
    border-radius: 12px;
    font-weight: 600;
    box-shadow: 0 5px 15px rgba(0,0,0,.08);
    transition: .3s;
}

.volver:hover {
    transform: translateY(-2px);
}

.tarjeta {
    background: white;
    border-radius: 20px;
    padding: 25px;
    margin-bottom: 20px;
    box-shadow: 0 10px 25px rgba(0,0,0,.08);
    transition: .3s;
}

.tarjeta:hover {
    transform: translateY(-4px);
}

.encabezado {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 15px;
}

.encabezado h2 {
    margin: 0;
    color: #312e81;
}

/* BADGES */

.badge {
    padding: 8px 15px;
    border-radius: 999px;
    color: white;
    font-size: .85rem;
    font-weight: bold;
}

.compra {
    background: #22c55e;
}

.venta {
    background: #ef4444;
}

/* DATOS */

.informacion p {
    color: #475569;
    margin: 10px 0;
}

/* ADMIN */

.acciones-admin {
    margin-top: 20px;
    display: flex;
    gap: 10px;
}

.acciones-admin button {
    border: none;
    padding: 10px 18px;
    border-radius: 10px;
    cursor: pointer;
    font-weight: bold;
    background: linear-gradient(
        135deg,
        #6366f1,
        #8b5cf6
    );
    color: white;
}

.eliminar {
    background: #ef4444 !important;
}

/* EDITOR */

.editor {
    margin-top: 20px;
    padding-top: 20px;
    border-top: 2px solid #e5e7eb;
}

.editor h3 {
    color: #312e81;
}

.editor label {
    display: block;
    margin-bottom: 8px;
    font-weight: 600;
    color: #475569;
}

.editor input {
    width: 100%;
    box-sizing: border-box;
    padding: 12px;
    border: 2px solid #dbeafe;
    border-radius: 12px;
    margin-bottom: 15px;
}

.editor input:focus {
    outline: none;
    border-color: #6366f1;
}

.editor-botones {
    display: flex;
    gap: 10px;
}

.editor-botones button {
    border: none;
    padding: 12px 20px;
    border-radius: 12px;
    cursor: pointer;
    font-weight: bold;
    background: linear-gradient(
        135deg,
        #6366f1,
        #8b5cf6
    );
    color: white;
}

.cancelar {
    background: #64748b !important;
}
</style>