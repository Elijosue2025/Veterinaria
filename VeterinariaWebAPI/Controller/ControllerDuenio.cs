using Microsoft.AspNetCore.Mvc;
using Veterinaria.Aplicacion.Servicio;
using Veterinaria.Infraestructura.AccesoDatos;

namespace VeterinariaWebAPI.Controller
{
    public class ControllerDuenio
    {
        [ApiController]
        [Route("api/[controller]")]
        public class DuenioController : ControllerBase
        {
            private IDuenioServicio _duenioServicio;

            public DuenioController(IDuenioServicio duenioServicio)
            {
                _duenioServicio = duenioServicio;
            }

            [HttpGet("ListaDuenios")]
            public Task<IEnumerable<Duenio>> ListarDueniosActivos()
            {
                return _duenioServicio.DuenioGetAllAsync();
            }

            [HttpPost("CrearDuenio")]
            public async Task<IActionResult> DuenioAddAsync([FromBody] Duenio nuevoDuenio)
            {
                try
                {
                    await _duenioServicio.DuenioAddAsync(nuevoDuenio);
                    return Ok(new { message = "Dueño creado exitosamente" });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    return StatusCode(500, new { error = "Error Interno", details = ex.Message });
                }
            }

            [HttpDelete("EliminarDuenio/{pk_duenio}")]
            public async Task<IActionResult> EliminarDuenio(int pk_duenio)
            {
                try
                {
                    if (pk_duenio <= 0)
                    {
                        return BadRequest("ID de dueño inválido");
                    }

                    var duenioExistente = await _duenioServicio.DuenioGetByIdAsync(pk_duenio);
                    if (duenioExistente == null)
                    {
                        return NotFound($"Dueño con ID {pk_duenio} no encontrado");
                    }

                    await _duenioServicio.DuenioDeleteAsync(pk_duenio);
                    return Ok(new { message = "Dueño eliminado exitosamente", id = pk_duenio });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error al eliminar dueño: {ex.Message}");
                    return StatusCode(500, new { error = "Error al eliminar dueño", details = ex.Message });
                }
            }

            [HttpPut("ActualizarDuenio/{id}")]
            public async Task<IActionResult> ActualizarDuenio(int id, [FromBody] Duenio duenio)
            {
                try
                {
                    if (id != duenio.pk_duenio)
                        return BadRequest("El ID del path no coincide con el del cuerpo.");

                    await _duenioServicio.DuenioUpdateAsync(duenio);
                    return Ok(new { mensaje = "Dueño actualizado correctamente." });
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { error = "Error al actualizar dueño", details = ex.Message });
                }
            }

            [HttpGet("ObtenerDuenio/{id}")]
            public async Task<IActionResult> GetDuenio(int id)
            {
                try
                {
                    if (id <= 0)
                    {
                        return BadRequest("ID de dueño inválido");
                    }

                    var duenio = await _duenioServicio.DuenioGetByIdAsync(id);

                    if (duenio == null)
                    {
                        return NotFound($"Dueño con ID {id} no encontrado");
                    }

                    return Ok(duenio);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    return StatusCode(500, new { error = "Error al obtener dueño", details = ex.Message });
                }
            }

            [HttpGet("BuscarPorCriterio")]
            public async Task<IActionResult> BuscarDueniosPorCriterio([FromQuery] string criterio, [FromQuery] string busqueda)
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
                    var duenios = await _duenioServicio.BuscarDueniosPorCriterio(criterio, busqueda);

                    // Verificar si se encontraron resultados
                    if (duenios == null || !duenios.Any())
                    {
                        return Ok(new
                        {
                            message = "No se encontraron dueños con los criterios especificados",
                            data = new List<object>(),
                            count = 0
                        });
                    }

                    // Retornar resultados exitosos
                    return Ok(new
                    {
                        message = "Búsqueda realizada exitosamente",
                        data = duenios,
                        count = duenios.Count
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
                    Console.WriteLine($"Error al buscar dueños: {ex.Message}");
                    Console.WriteLine($"StackTrace: {ex.StackTrace}");

                    return StatusCode(500, new
                    {
                        error = "Error interno del servidor al buscar dueños",
                        details = ex.Message
                    });
                }
            }

            [HttpPatch("CambiarEstado/{pk_duenio}")]
            public async Task<IActionResult> CambiarEstadoDuenio(int pk_duenio, [FromBody] bool nuevoEstado)
            {
                try
                {
                    if (pk_duenio <= 0)
                    {
                        return BadRequest("ID de dueño inválido");
                    }

                    var resultado = await _duenioServicio.CambiarEstadoDuenio(pk_duenio, nuevoEstado);

                    if (!resultado)
                    {
                        return NotFound($"Dueño con ID {pk_duenio} no encontrado");
                    }

                    return Ok(new
                    {
                        mensaje = "Estado del dueño actualizado correctamente",
                        duenioId = pk_duenio,
                        nuevoEstado = nuevoEstado ? "Activo" : "Inactivo"
                    });
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    return StatusCode(500, new { error = "Error al cambiar estado del dueño", details = ex.Message });
                }
            }
        }
    }
}
