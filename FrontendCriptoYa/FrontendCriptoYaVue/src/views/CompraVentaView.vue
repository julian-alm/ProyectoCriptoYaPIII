<template>
<div class="dashboard">

    <h1>Compra Venta</h1>

    <div class="menu">
        <RouterLink to="/billetera">Mi billetera</RouterLink>
        <RouterLink to="/historial">Historial</RouterLink>
        <button @click="cerrarSesion">Cerrar sesión</button>
    </div>

    <div class="saldo-card">
        <h2>Saldo disponible</h2>
        <h3>${{ saldoDisponible.toFixed(2) }}</h3>
    </div>

    <div class="criptos-grid">
        <div v-for="cripto in criptomonedas" :key="cripto.id" class="tarjeta">
            <h2>{{ cripto.nombre }}</h2>
            <p class="compra">Compra: ${{ cripto.precioCompra.toFixed(2) }}</p>
            <p class="venta">Venta: ${{ cripto.precioVenta.toFixed(2) }}</p>
            <div class="acciones">
                <button class="btn-comprar" @click="abrirCompra(cripto)">Comprar</button>
                <button class="btn-vender" @click="abrirVenta(cripto)">Vender</button>
            </div>

            <div v-if="criptoSeleccionada != null && criptoSeleccionada.id == cripto.id" class="operacion">
                <h3>{{ accion == 'purchase' ? 'Comprar' : 'Vender' }} {{ cripto.nombre }}</h3>
                <p>Precio: ${{ accion == 'purchase' ? cripto.precioCompra : cripto.precioVenta }}</p>
                <input type="number" step="0.000001" v-model="cantidad" placeholder="Cantidad">
                <div class="acciones">
                    <button @click="confirmarOperacion()">Confirmar</button>
                    <button @click="cancelar()">Cancelar</button>
                </div>
            </div>
        </div>
    </div>
</div>

</template>

<script setup>

import { RouterLink, useRouter } from 'vue-router'
import { ref, onMounted } from 'vue'
import { calcularSaldo } from "../utils/saldo"
import { calcularCantidadCripto } from "../utils/saldo"

const router = useRouter()
const criptomonedas = ref([])
const criptoSeleccionada = ref(null)
const accion = ref("")
const cantidad = ref(0)
const saldoDisponible = ref(0)
const transacciones = ref([])

function cerrarSesion()
{
    localStorage.removeItem("usuario")
    router.push("/")
}

async function cargarCriptomonedas()
{
    try
    {
        const respuesta = await fetch("https://localhost:7131/api/obtenerCriptoMonedas")
        const datos = await respuesta.json()
        criptomonedas.value = datos
    }
    catch(error)
    {
        console.log(error)
    }
}

async function confirmarOperacion()
{
    const usuario = JSON.parse(localStorage.getItem("usuario"))

    // Obtener el precio según la acción
    let precio
    if (accion.value == "purchase")
    {
        precio = criptoSeleccionada.value.precioCompra
    }
    else
    {
        precio = criptoSeleccionada.value.precioVenta
    }
    const montoTotal = precio * Number(cantidad.value)

    // Validación de saldo para compras
    if (accion.value == "purchase")
    {
        if (montoTotal > saldoDisponible.value)
        {
            alert("Saldo insuficiente para realizar la compra.")
            return
        }
    }

    // Validación de cantidad disponible para ventas
    if (accion.value == "sale")
    {
        const cantidadDisponible = calcularCantidadCripto(transacciones.value, criptoSeleccionada.value.id)
        if (Number(cantidad.value) > cantidadDisponible)
        {
            alert("No posee suficientes criptomonedas para realizar la venta.")
            return
        }
    }

    const transaccion =
    {
        usuarioId: usuario.id,
        criptomonedaId: criptoSeleccionada.value.id,
        accion: accion.value,
        cantidad: Number(cantidad.value),
        fecha: obtenerHoraArgentina()
    }

    try
    {
        const respuesta = await fetch("https://localhost:7131/api/CrearTransaccion",
            {
                method: "POST",
                headers:
                {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(transaccion)
            }
        )

        if (!respuesta.ok)
        {
            alert("No se pudo registrar la transacción.")
            return
        }
        alert("Operación realizada correctamente.")
        cancelar()

        // Actualizar los datos de la pantalla
        cargarSaldo()
        cargarCriptomonedas()
    }
    catch (error)
    {
        console.log(error)
    }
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

function abrirCompra(cripto)
{
    criptoSeleccionada.value = cripto
    accion.value = "purchase"
}

function abrirVenta(cripto)
{
    criptoSeleccionada.value = cripto
    accion.value = "sale"
}

function cancelar()
{
    criptoSeleccionada.value = null
    cantidad.value = 0
    accion.value = ""
}

function obtenerHoraArgentina() {
    let fecha = new Date();

    const milArgs = fecha.getTime() - (3*60*60*1000)
    const fechaHoraGuardada = new Date(milArgs)
    return fechaHoraGuardada;
}

onMounted(() => {
    cargarCriptomonedas()
    cargarSaldo()
})

</script>

<style scoped>
.home-container {
    max-width: 1200px;
    margin: auto;
    padding: 40px;
}

.home-container h1 {
    text-align: center;
    color: #312e81;
    margin-bottom: 30px;
    font-size: 2.5rem;
}

/* MENÚ */

.menu {
    display: flex;
    justify-content: center;
    gap: 15px;
    margin-bottom: 30px;
    flex-wrap: wrap;
}

.menu a {
    text-decoration: none;
    background: white;
    padding: 12px 20px;
    border-radius: 12px;
    color: #6366f1;
    font-weight: 600;
    box-shadow: 0 5px 15px rgba(0,0,0,.08);
    transition: .3s;
}

.menu a:hover {
    transform: translateY(-3px);
}

.menu button {
    background: #ef4444;
    color: white;
    border: none;
    padding: 12px 20px;
    border-radius: 12px;
    cursor: pointer;
    font-weight: bold;
}

/* SALDO */

.saldo-card {
    background: linear-gradient(
        135deg,
        #6366f1,
        #8b5cf6
    );
    color: white;
    border-radius: 20px;
    padding: 30px;
    margin-bottom: 35px;
    text-align: center;
    box-shadow: 0 15px 30px rgba(99,102,241,.3);
}

.saldo-card h2 {
    margin: 0;
    opacity: .9;
}

.saldo-card h3 {
    margin-top: 10px;
    font-size: 2.5rem;
}

/* TARJETAS */

.tarjeta {
    background: white;
    border-radius: 20px;
    padding: 25px;
    margin-bottom: 25px;
    box-shadow: 0 10px 25px rgba(0,0,0,.08);
    transition: .3s;
}

.tarjeta:hover {
    transform: translateY(-5px);
}

.tarjeta h2 {
    color: #312e81;
    margin-top: 0;
}

.precios {
    display: flex;
    justify-content: space-between;
    margin: 15px 0;
}

.precios p:first-child {
    color: #16a34a;
    font-weight: bold;
}

.precios p:last-child {
    color: #dc2626;
    font-weight: bold;
}

/* BOTONES */

.acciones {
    display: flex;
    gap: 10px;
    margin-top: 15px;
}

.btn-comprar,
.btn-vender,
.operacion button {
    border: none;
    padding: 12px 20px;
    border-radius: 12px;
    cursor: pointer;
    font-weight: bold;
    transition: .3s;
}

.btn-comprar {
    background: linear-gradient(
        135deg,
        #6366f1,
        #8b5cf6
    );
    color: white;
}

.btn-vender {
    background: linear-gradient(
        135deg,
        #7c3aed,
        #a855f7
    );
    color: white;
}

.btn-comprar:hover,
.btn-vender:hover,
.operacion button:hover {
    transform: translateY(-2px);
}

/* FORM OPERACIÓN */

.operacion {
    margin-top: 20px;
    padding-top: 15px;
}

.operacion input {
    width: 100%;
    padding: 12px;
    border: 2px solid #dbeafe;
    border-radius: 12px;
    margin-top: 8px;
    box-sizing: border-box;
}

.operacion input:focus {
    outline: none;
    border-color: #6366f1;
}

.cancelar {
    background: #ef4444;
    color: white;
}
</style>