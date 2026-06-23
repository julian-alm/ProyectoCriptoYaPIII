<template>
    <div class="login-container">
        <h1>Iniciar Sesión</h1>

        <div class="input-group">
            <label>Nombre de usuario</label>
            <input type="text" v-model="nombre">
        </div>

        <div class="input-group">
            <label>Contraseña</label>
            <input type="password" v-model="contraseña">
        </div>

        <button @click="iniciarSesion">Ingresar</button>

        <p>¿No tenés una cuenta?</p>
        <RouterLink to="/registro">Registrarse</RouterLink>
    </div>
</template>

<script setup>

import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { RouterLink } from 'vue-router'

const router = useRouter()
const nombre = ref("")
const contraseña = ref("")

async function iniciarSesion()
{
    const usuario = {
        nombre: nombre.value,
        Password: contraseña.value
    }

    try
    {
        const respuesta = await fetch(
            "https://localhost:7131/api/LoginUsuario",
            {
                method: "POST",
                headers:
                {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(usuario)
            }
        )

        if(!respuesta.ok)
        {
            alert("Usuario o contraseña incorrectos.")
            return
        }

        const datos = await respuesta.json()
        localStorage.setItem("usuario", JSON.stringify(datos))
        router.push("/compra-venta")

    }
    catch(error)
    {
        console.log(error)
    }
}

</script>

<style scoped>
.login-container {
    width: 420px;
    margin: 50px auto;
    padding: 40px;
    background: white;
    border-radius: 25px;
    box-shadow:
        0 20px 40px rgba(0,0,0,0.10),
        0 5px 15px rgba(0,0,0,0.05);
    animation: aparecer 0.5s ease;
}

@keyframes aparecer {
    from {
        opacity: 0;
        transform: translateY(20px);
    }
    to {
        opacity: 1;
        transform: translateY(0);
    }
}

.login-container h1 {
    text-align: center;
    color: #1e293b;
    margin-bottom: 35px;
    font-size: 2rem;
}

.input-group {
    display: flex;
    flex-direction: column;
    margin-bottom: 20px;
}

.input-group label {
    margin-bottom: 8px;
    font-weight: 600;
    color: #475569;
}

.input-group input {
    padding: 14px;
    border: 2px solid #e2e8f0;
    border-radius: 12px;
    font-size: 15px;
    transition: all 0.3s ease;
}

.input-group input:focus {
    outline: none;
    border-color: #6366f1;
    box-shadow: 0 0 15px rgba(99,102,241,0.25);
}

button {
    width: 100%;
    padding: 15px;
    border: none;
    border-radius: 12px;
    background: linear-gradient(135deg,#6366f1,#8b5cf6);
    color: white;
    font-size: 16px;
    font-weight: bold;
    cursor: pointer;
    transition: 0.3s;
}

button:hover {
    transform: translateY(-3px);
    box-shadow: 0 12px 25px rgba(99,102,241,0.35);
}

button:active {
    transform: scale(0.98);
}

p {
    text-align: center;
    margin-top: 25px;
    color: #64748b;
}

a {
    display: block;
    text-align: center;
    text-decoration: none;
    color: #6366f1;
    font-weight: 600;
    transition: 0.3s;
}

a:hover {
    color: #4338ca;
}
</style>