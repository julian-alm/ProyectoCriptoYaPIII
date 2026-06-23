<template>

<div class="wallet-container">
    <h1>Mi Billetera</h1>

    <div class="saldo-card">
        <h2>Saldo disponible</h2>
        <h3>${{ saldoDisponible }}</h3>
    </div>

    <div class="criptos-grid">
        <div v-for="cripto in criptomonedas" :key="cripto.id" class="tarjeta">
            <div class="header-cripto">
                <h2>{{ cripto.nombre }}</h2>
                <span>{{ cripto.codigo }}</span>
            </div>

            <div class="datos">
                <p><strong>Cantidad:</strong> {{ calcularCantidadCripto(transacciones, cripto.id) }} {{ cripto.codigo }}</p>
                <p><strong>Valor estimado:</strong> ${{ (calcularCantidadCripto(transacciones, cripto.id) * cripto.precioVenta).toFixed(2) }}</p>
            </div>
        </div>
    </div>

    <RouterLink class="volver" to="/compra-venta">← Volver a Compra - Venta</RouterLink>
</div>

</template>

<script setup>
import { ref, onMounted } from "vue"
import { RouterLink } from "vue-router"
import { calcularSaldo, calcularCantidadCripto } from "../utils/saldo"

const usuario = JSON.parse(localStorage.getItem("usuario"))
const saldoDisponible = ref(0)
const criptomonedas = ref([])
const transacciones = ref([])

async function cargarCriptomonedas()
{
    try
    {
        const respuesta = await fetch("https://localhost:7131/api/obtenerCriptoMonedas"
        )

        criptomonedas.value = await respuesta.json()
    }
    catch(error)
    {
        console.log(error)
    }
}

async function cargarTransacciones()
{
    try
    {
        const respuesta = await fetch("https://localhost:7131/Api/ObtenerTransaccionesUsuario/Usuario/" + usuario.id
        )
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
    cargarCriptomonedas()
})

</script>

<style scoped>
.wallet-container {
    max-width: 1200px;
    margin: auto;
    padding: 40px;
}

.wallet-container h1 {
    text-align: center;
    color: #312e81;
    font-size: 2.8rem;
    margin-bottom: 30px;
}

/* TARJETA DE SALDO */

.saldo-card {
    background: linear-gradient(
        135deg,
        #6366f1,
        #8b5cf6
    );
    color: white;
    border-radius: 24px;
    padding: 35px;
    text-align: center;
    margin-bottom: 40px;
    box-shadow: 0 20px 35px rgba(99,102,241,.30);
}

.saldo-card h2 {
    margin: 0;
    opacity: .9;
    font-weight: 500;
}

.saldo-card h3 {
    margin-top: 10px;
    font-size: 3rem;
    font-weight: bold;
}

/* GRID DE CRIPTOS */

.criptos-grid {
    display: grid;
    grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
    gap: 20px;
}

/* TARJETAS */

.tarjeta {
    background: white;
    border-radius: 20px;
    padding: 25px;
    box-shadow: 0 10px 25px rgba(0,0,0,.08);
    transition: .3s;
    border-top: 5px solid #8b5cf6;
}

.tarjeta:hover {
    transform: translateY(-6px);
    box-shadow: 0 15px 35px rgba(0,0,0,.12);
}

.header-cripto {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 20px;
}

.header-cripto h2 {
    margin: 0;
    color: #312e81;
}

.header-cripto span {
    background: #ede9fe;
    color: #7c3aed;
    padding: 6px 12px;
    border-radius: 999px;
    font-weight: bold;
}

/* DATOS */

.datos p {
    color: #475569;
    margin: 12px 0;
    font-size: 1rem;
}

.datos strong {
    color: #312e81;
}

/* BOTÓN VOLVER */

.volver {
    display: block;
    width: fit-content;
    margin: 40px auto 0;
    text-decoration: none;
    background: linear-gradient(
        135deg,
        #6366f1,
        #8b5cf6
    );
    color: white;
    padding: 14px 24px;
    border-radius: 12px;
    font-weight: bold;
    transition: .3s;
}

.volver:hover {
    transform: translateY(-3px);
    box-shadow: 0 10px 20px rgba(99,102,241,.25);
}
</style>