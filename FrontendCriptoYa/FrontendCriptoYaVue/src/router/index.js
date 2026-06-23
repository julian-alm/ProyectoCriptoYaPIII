import { createRouter, createWebHistory } from 'vue-router'

import LoginView from '../views/LoginView.vue'
import RegistroView from '../views/RegistroView.vue'
import HistorialView from '../views/HistorialView.vue'
import CompraVentaView from '../views/CompraVentaView.vue'
import BilleteraView from '../views/BilleteraView.vue'

const router = createRouter({
    history: createWebHistory(import.meta.env.BASE_URL),

    routes: [

        {
            path: '/',                            // Es la URL
            name: 'login',                        // Sirve para navegar por nombre en vez de escribir la URL
            component: LoginView                  // Es el componente que se va a mostrar
        },

        {
            path: '/registro',
            name: 'registro',
            component: RegistroView
        },

        {
            path: '/historial',
            name: 'historial',
            component: HistorialView
        },

        {
            path: '/compra-venta',
            name: 'compraVenta',
            component: CompraVentaView
        },

        {
            path: '/billetera',
            name: 'billetera',
            component: BilleteraView
        }

    ]
})

export default router
