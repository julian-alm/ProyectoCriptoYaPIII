<template>
    <div class="registro-container">
    <h1>Registro</h1>

    <div>
        <label>Nombre de usuario</label>
        <input type="text" v-model="nombre">
    </div>

    <div>
        <label>Contraseña</label>
        <input type="password" v-model="contraseña">
    </div>

    <button @click="Registrarse">Registrarse</button>

    <p>¿Ya tenés una cuenta?</p>
    <RouterLink to="/">Iniciar sesión</RouterLink>
    </div>
</template>

<script setup>

import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { RouterLink } from 'vue-router'

const router = useRouter()
const nombre = ref("")
const contraseña = ref("")

async function Registrarse()
{
    const usuario = {
        nombre: nombre.value,
        password: contraseña.value
    }

    try
    {
        const respuesta = await fetch(
            "https://localhost:7131/api/RegistroUsuario",
            {
                method: "POST",
                headers:
                {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify(usuario)
            }
        )

        if (!respuesta.ok)
        {
            alert("No se pudo registrar el usuario.")
            return
        }

        alert("Usuario registrado correctamente.")
        router.push("/")

    }
    catch(error)
    {
        console.log(error)
    }
}

</script>

<style scoped>
.registro-container {
    width: 420px;
    padding: 40px;
    margin: 50px auto;
    background: white;
    border-radius: 25px;
    box-shadow:
        0 20px 40px rgba(0,0,0,0.1),
        0 5px 15px rgba(0,0,0,0.05);
}

h1 {
    text-align: center;
    margin-bottom: 35px;
    color: #1e293b;
    font-size: 2rem;
    font-weight: 700;
}

.registro-container div {
    display: flex;
    flex-direction: column;
    margin-bottom: 20px;
}

label {
    margin-bottom: 8px;
    color: #475569;
    font-weight: 600;
}

input {
    padding: 14px;
    border: 2px solid #e2e8f0;
    border-radius: 12px;
    font-size: 15px;
    transition: 0.3s;
}

input:focus {
    outline: none;
    border-color: #6366f1;
    box-shadow: 0 0 15px rgba(99,102,241,0.2);
}

button {
    width: 100%;
    padding: 15px;
    margin-top: 10px;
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
    box-shadow: 0 10px 20px rgba(99,102,241,0.3);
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
}

a:hover {
    color: #4f46e5;
}
</style>