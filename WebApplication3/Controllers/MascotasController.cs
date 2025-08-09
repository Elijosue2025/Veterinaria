using Microsoft.AspNetCore.Mvc;
using Veterinaria.Aplicacion.Servicio;
using Veterinaria.Infraestructura.AccesoDatos;

namespace VeterinariaAPIWeb.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MascotasController : ControllerBase
    {
        private IMascotasServicio _mascotasServicio;

        public MascotasController(IMascotasServicio mascotasServicio)
        {
            _mascotasServicio = mascotasServicio;
        }

        [HttpGet("ListaMascotas")]
        public Task<IEnumerable<Mascotas>> ListarMascotasActivas()
        {
            return _mascotasServicio.MascotasGetAllAsync();
        }

        [HttpPost("CrearMascota")]
        public async Task<IActionResult> MascotasAddAsync([FromBody] Mascotas nuevaMascota)
        {
            try
            {
                await _mascotasServicio.MascotasAddAsync(nuevaMascota);
                return Ok(new { message = "Mascota creada exitosamente" });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, new { error = "Error Interno", details = ex.Message });
            }
        }

        [HttpDelete("EliminarMascota/{pk_mascota}")]
        public async Task<IActionResult> EliminarMascota(int pk_mascota)
        {
            try
            {
                if (pk_mascota <= 0)
                {
                    return BadRequest("ID de mascota inválido");
                }

                var mascotaExistente = await _mascotasServicio.MascotasGetByIdAsync(pk_mascota);
                if (mascotaExistente == null)
                {
                    return NotFound($"Mascota con ID {pk_mascota} no encontrada");
                }

                await _mascotasServicio.MascotasDeleteAsync(pk_mascota);
                return Ok(new { message = "Mascota eliminada exitosamente", id = pk_mascota });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al eliminar mascota: {ex.Message}");
                return StatusCode(500, new { error = "Error al eliminar mascota", details = ex.Message });
            }
        }

        [HttpPut("ActualizarMascota/{id}")]
        public async Task<IActionResult> ActualizarMascota(int id, [FromBody] Mascotas mascota)
        {
            try
            {
                if (id != mascota.pk_mascota)
                    return BadRequest("El ID del path no coincide con el del cuerpo.");

                await _mascotasServicio.MascotasUpdateAsync(mascota);
                return Ok(new { mensaje = "Mascota actualizada correctamente." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "Error al actualizar mascota", details = ex.Message });
            }
        }

        [HttpGet("ObtenerMascota/{id}")]
        public async Task<IActionResult> GetMascota(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("ID de mascota inválido");
                }

                var mascota = await _mascotasServicio.MascotasGetByIdAsync(id);

                if (mascota == null)
                {
                    return NotFound($"Mascota con ID {id} no encontrada");
                }

                return Ok(mascota);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, new { error = "Error al obtener mascota", details = ex.Message });
            }
        }

        [HttpGet("BuscarPorCriterio")]
        public async Task<IActionResult> BuscarMascotasPorCriterio([FromQuery] string criterio, [FromQuery] string busqueda)
        {
            try
            {
                // Validación de parámetros de entrada
                if (string.IsNullOrWhiteSpace(criterio))
                {
                    return BadRequest(new { error = "El criterio de búsqueda es requerido" });
                }

                if (string.IsNullOrWhiteSpace(busqueda))
                {
                    return BadRequest(new { error = "El término de búsqueda es requerido" });
                }

                // Trimear los parámetros para eliminar espacios
                criterio = criterio.Trim();
                busqueda = busqueda.Trim();

                // Llamar al servicio
                var mascotas = await _mascotasServicio.BuscarMascotasPorCriterio(criterio, busqueda);

                // Verificar si se encontraron resultados
                if (mascotas == null || !mascotas.Any())
                {
                    return Ok(new
                    {
                        message = "No se encontraron mascotas con los criterios especificados",
                        data = new List<object>(),
                        count = 0
                    });
                }

                // Retornar resultados exitosos
                return Ok(new
                {
                    message = "Búsqueda realizada exitosamente",
                    data = mascotas,
                    count = mascotas.Count
                });
            }
            catch (ArgumentException argEx)
            {
                // Manejar errores de argumentos específicos
                return BadRequest(new { error = "Parámetros inválidos", details = argEx.Message });
            }
            catch (Exception ex)
            {
                // Log del error (considera usar un logger como ILogger en lugar de Console.WriteLine)
                Console.WriteLine($"Error al buscar mascotas: {ex.Message}");
                Console.WriteLine($"StackTrace: {ex.StackTrace}");

                return StatusCode(500, new
                {
                    error = "Error interno del servidor al buscar mascotas",
                    details = ex.Message
                });
            }
        }

        [HttpPatch("CambiarEstado/{pk_mascota}")]
        public async Task<IActionResult> CambiarEstadoMascota(int pk_mascota, [FromBody] bool nuevoEstado)
        {
            try
            {
                if (pk_mascota <= 0)
                {
                    return BadRequest("ID de mascota inválido");
                }

                var resultado = await _mascotasServicio.CambiarEstadoMascota(pk_mascota, nuevoEstado);

                if (!resultado)
                {
                    return NotFound($"Mascota con ID {pk_mascota} no encontrada");
                }

                return Ok(new
                {
                    mensaje = "Estado de la mascota actualizado correctamente",
                    mascotaId = pk_mascota,
                    nuevoEstado = nuevoEstado ? "Activa" : "Inactiva"
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, new { error = "Error al cambiar estado de la mascota", details = ex.Message });
            }
        }

        [HttpGet("MascotasPorDuenio/{fk_duenio}")]
        public async Task<IActionResult> ObtenerMascotasPorDuenio(int fk_duenio)
        {
            try
            {
                if (fk_duenio <= 0)
                {
                    return BadRequest("ID de dueño inválido");
                }

                var mascotas = await _mascotasServicio.ObtenerMascotasPorDuenio(fk_duenio);
                return Ok(new
                {
                    duenioId = fk_duenio,
                    data = mascotas,
                    count = mascotas.Count
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, new { error = "Error al obtener mascotas por dueño", details = ex.Message });
            }
        }

        [HttpGet("MascotasPorEspecie/{especie}")]
        public async Task<IActionResult> ObtenerMascotasPorEspecie(string especie)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(especie))
                {
                    return BadRequest("Especie es requerida");
                }

                var mascotas = await _mascotasServicio.ObtenerMascotasPorEspecie(especie);
                return Ok(new
                {
                    especie = especie,
                    data = mascotas,
                    count = mascotas.Count
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, new { error = "Error al obtener mascotas por especie", details = ex.Message });
            }
        }

        [HttpGet("MascotasPorRaza/{raza}")]
        public async Task<IActionResult> ObtenerMascotasPorRaza(string raza)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(raza))
                {
                    return BadRequest("Raza es requerida");
                }

                var mascotas = await _mascotasServicio.ObtenerMascotasPorRaza(raza);
                return Ok(new
                {
                    raza = raza,
                    data = mascotas,
                    count = mascotas.Count
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return StatusCode(500, new { error = "Error al obtener mascotas por raza", details = ex.Message });
            }
        }
    }
}