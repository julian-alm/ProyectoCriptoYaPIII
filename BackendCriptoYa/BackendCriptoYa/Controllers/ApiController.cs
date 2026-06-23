using BackendCriptoYa.Data;
using BackendCriptoYa.Models;
using BackendCriptoYa.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Net.Http;
using System.Text.Json;

namespace BackendCriptoYa.Controllers
{
    public class ApiController : Controller
    {
        private AppDBcontext _contexto;

        public ApiController(AppDBcontext contexto)
        {
            this._contexto = contexto;
        }

        public string Index()
        {
            return "API escuchando...";
        }

        // FUNCIONES DE USUARIOS

        [HttpPost]  // REGISTRO
        public IActionResult RegistroUsuario([FromBody] Usuarios usuario)
        {
            if (!string.IsNullOrEmpty(usuario.Nombre) && !string.IsNullOrEmpty(usuario.Password))
            {
                if (_contexto.usuarios.Where(e => e.Nombre == usuario.Nombre).FirstOrDefault() == null)
                {
                    usuario.EsAdmin = false;
                    _contexto.usuarios.Add(usuario);
                    _contexto.SaveChanges();

                    return Ok(usuario);
                }
            }

            return Ok(new { error = "El nombre del usuario ya existe." });
        }

        [HttpPost]  // LOGIN
        public IActionResult LoginUsuario([FromBody] Usuarios usuario)
        {

            if (!string.IsNullOrEmpty(usuario.Nombre) && !string.IsNullOrEmpty(usuario.Password))
            {
                var datos = _contexto.usuarios.FirstOrDefault(u =>
                u.Nombre == usuario.Nombre &&
                u.Password == usuario.Password);

                if (datos == null)
                {
                    return BadRequest("Nombre o contraseña incorrectos.");
                }

                Usuarios_dto user = new Usuarios_dto();
                user.Id = datos.Id;
                user.Nombre = datos.Nombre;
                user.EsAdmin = datos.EsAdmin;

                return Ok(user);
            }

            return BadRequest("Complete todos los campos.");
        }

        // FUNCIONES DE CRIPTOMONEDAS

        public JsonResult ObtenerCriptoMonedas()
        {
            List<CriptoMoneda_dto> lista = new List<CriptoMoneda_dto>();

            foreach (var item in _contexto.criptoMonedas.ToList())
            {
                lista.Add(new CriptoMoneda_dto
                {
                    Id = item.Id,
                    Codigo = item.Codigo,
                    Nombre = item.Nombre,
                    PrecioCompra = ObtenerPrecio(item.Codigo, "purchase"),
                    PrecioVenta = ObtenerPrecio(item.Codigo, "Venta")
                });
            }

            return Json(lista);
        }

        // FUNCIONES TRANSACCIONES

        [HttpPost]  // COMPRA - VENTA 
        public IActionResult CrearTransaccion([FromBody] Transacciones transaccion)
        {
            try
            {
                CriptoMoneda crypto = _contexto.criptoMonedas.FirstOrDefault(c => c.Id == transaccion.CriptoMonedaId);

                if (crypto == null)
                {
                    return BadRequest("La criptomoneda no existe.");
                }

                double precio = ObtenerPrecio(crypto.Codigo, transaccion.Accion);

                transaccion.Dinero = precio * transaccion.Cantidad;

                _contexto.transacciones.Add(transaccion);

                _contexto.SaveChanges();

                return Ok(transaccion);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("/Api/[action]/Usuario/{id}")]
        public JsonResult ObtenerTransaccionesUsuario(int id)
        {
            var transacciones = _contexto.transacciones
                .Where(t => t.UsuarioId == id)
                .Include(t => t.criptoMoneda)
                .ToList();

            return Json(transacciones);
        }

        // FUNCIONES DEL ADMIN

        [HttpPatch("/Api/[action]/{id}")]
        public IActionResult EditarTransaccion(int id, [FromBody] Transacciones datos)
        {
            var usuario = _contexto.usuarios.Find(datos.UsuarioId);

            if (usuario == null)
                return BadRequest("Usuario inexistente.");

            if (!usuario.EsAdmin)
                return Unauthorized("Solo el administrador puede editar transacciones.");

            var transaccion = _contexto.transacciones.Find(id);

            if (transaccion == null)
                return NotFound();

            transaccion.Cantidad = datos.Cantidad;
            transaccion.Dinero = datos.Dinero;
            transaccion.Fecha = datos.Fecha;

            _contexto.SaveChanges();

            return Ok(transaccion);
        }

        [HttpDelete("/Api/[action]/{id}/{usuarioId}")]
        public IActionResult EliminarTransaccion(int id, int usuarioId)
        {
            var usuario = _contexto.usuarios.Find(usuarioId);

            if (usuario == null)
                return BadRequest("Usuario inexistente.");

            if (!usuario.EsAdmin)
                return Unauthorized("Solo el administrador puede eliminar transacciones.");

            var transaccion = _contexto.transacciones.Find(id);

            if (transaccion == null)
                return NotFound();

            _contexto.transacciones.Remove(transaccion);
            _contexto.SaveChanges();

            return Ok("Transacción eliminada correctamente.");
        }

        private double ObtenerPrecio(string codigo, string accion)
        {
            HttpClient cliente = new HttpClient();

            string url = $"https://criptoya.com/api/lemoncash/{codigo.ToLower()}/ars";

            HttpResponseMessage respuesta = cliente.GetAsync(url).Result;

            if (!respuesta.IsSuccessStatusCode)
            {
                throw new Exception("No se pudo consultar CriptoYa.");
            }

            string json = respuesta.Content.ReadAsStringAsync().Result;

            CriptoYa precio = JsonSerializer.Deserialize<CriptoYa>(json);

            if (accion == "purchase")
            {
                return precio.totalAsk;
            }

            return precio.totalBid;
        }
    }
}
