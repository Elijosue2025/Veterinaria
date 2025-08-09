using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Veterinaria.Aplicacion.Servicio;
using Veterinaria.Dominio.Modelo.Abstracciones;
using Veterinaria.Infraestructura.AccesoDatos;

namespace Veterinaria.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitaController : ControllerBase
    {
        private readonly ICitasServicio _citaServicio;

        public CitaController(ICitasServicio citaServicio)
        {
            _citaServicio = citaServicio;
        }

        // GET: api/Cita
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cita>>> GetTodasLasCitas()
        {
            try
            {
                var citas = await _citaServicio.ObtenerTodasLasCitasAsync();
                return Ok(citas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // GET: api/Cita/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Cita>> GetCitaPorId(int id)
        {
            try
            {
                var cita = await _citaServicio.ObtenerCitaPorIdAsync(id);

                if (cita == null)
                    return NotFound(new { mensaje = $"Cita con ID {id} no encontrada" });

                return Ok(cita);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // POST: api/Cita
        [HttpPost]
        public async Task<ActionResult<Cita>> CrearCita([FromBody] Cita cita)
        {
            try
            {
                if (cita == null)
                    return BadRequest(new { mensaje = "Los datos de la cita son requeridos" });

                var resultado = await _citaServicio.CrearCitaAsync(cita);

                if (!resultado)
                    return BadRequest(new { mensaje = "No se pudo crear la cita. Verifique los datos ingresados." });

                return CreatedAtAction(nameof(GetCitaPorId), new { id = cita.pk_cita }, cita);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // PUT: api/Cita/5
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarCita(int id, [FromBody] Cita cita)
        {
            try
            {
                if (cita == null)
                    return BadRequest(new { mensaje = "Los datos de la cita son requeridos" });

                if (id != cita.pk_cita)
                    return BadRequest(new { mensaje = "El ID de la URL no coincide con el ID de la cita" });

                var resultado = await _citaServicio.ActualizarCitaAsync(cita);

                if (!resultado)
                    return NotFound(new { mensaje = $"Cita con ID {id} no encontrada o no se pudo actualizar" });

                return Ok(new { mensaje = "Cita actualizada exitosamente" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // DELETE: api/Cita/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarCita(int id)
        {
            try
            {
                var resultado = await _citaServicio.EliminarCitaAsync(id);

                if (!resultado)
                    return NotFound(new { mensaje = $"Cita con ID {id} no encontrada" });

                return Ok(new { mensaje = "Cita eliminada exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // GET: api/Cita/buscar?criterio=motivo&busqueda=consulta
        [HttpGet("buscar")]
        public async Task<ActionResult<List<Cita>>> BuscarCitasPorCriterio([FromQuery] string criterio, [FromQuery] string busqueda)
        {
            try
            {
                if (string.IsNullOrEmpty(criterio) || string.IsNullOrEmpty(busqueda))
                    return BadRequest(new { mensaje = "Los parámetros 'criterio' y 'busqueda' son requeridos" });

                var citas = await _citaServicio.BuscarCitasPorCriterioAsync(criterio, busqueda);
                return Ok(citas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // PUT: api/Cita/5/estado?nuevoEstado=true
        [HttpPut("{id}/estado")]
        public async Task<IActionResult> CambiarEstadoCita(int id, [FromQuery] bool nuevoEstado)
        {
            try
            {
                var resultado = await _citaServicio.CambiarEstadoCitaAsync(id, nuevoEstado);

                if (!resultado)
                    return NotFound(new { mensaje = $"Cita con ID {id} no encontrada" });

                string estadoTexto = nuevoEstado ? "activada" : "desactivada";
                return Ok(new { mensaje = $"Cita {estadoTexto} exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // GET: api/Cita/mascota/5
        [HttpGet("mascota/{mascotaId}")]
        public async Task<ActionResult<List<Cita>>> GetCitasPorMascota(int mascotaId)
        {
            try
            {
                var citas = await _citaServicio.ObtenerCitasPorMascotaAsync(mascotaId);
                return Ok(citas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // GET: api/Cita/fecha/2025-08-15
        [HttpGet("fecha/{fecha}")]
        public async Task<ActionResult<List<Cita>>> GetCitasPorFecha(DateTime fecha)
        {
            try
            {
                var citas = await _citaServicio.ObtenerCitasPorFechaAsync(fecha);
                return Ok(citas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // GET: api/Cita/estado/Programada
        [HttpGet("estado/{estadoCita}")]
        public async Task<ActionResult<List<Cita>>> GetCitasPorEstado(string estadoCita)
        {
            try
            {
                var citas = await _citaServicio.ObtenerCitasPorEstadoAsync(estadoCita);
                return Ok(citas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // GET: api/Cita/validar-disponibilidad?mascotaId=1&fechaCita=2025-08-15
        [HttpGet("validar-disponibilidad")]
        public async Task<ActionResult> ValidarDisponibilidadCita([FromQuery] int mascotaId, [FromQuery] DateTime fechaCita)
        {
            try
            {
                var disponible = await _citaServicio.ValidarDisponibilidadCitaAsync(mascotaId, fechaCita);

                return Ok(new
                {
                    disponible = disponible,
                    mensaje = disponible ? "Fecha disponible para la cita" : "Ya existe una cita para esta mascota en la fecha seleccionada"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // GET: api/Cita/estadisticas
        [HttpGet("estadisticas")]
        public async Task<ActionResult> GetEstadisticasCitas()
        {
            try
            {
                var estadisticas = await _citaServicio.ObtenerEstadisticasCitasAsync();
                return Ok(estadisticas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // PUT: api/Cita/5/completar
        [HttpPut("{id}/completar")]
        public async Task<IActionResult> CompletarCita(int id, [FromBody] string observacionesFinal = "")
        {
            try
            {
                var resultado = await _citaServicio.CompletarCitaAsync(id, observacionesFinal);

                if (!resultado)
                    return BadRequest(new { mensaje = "No se pudo completar la cita. Verifique que la cita exista y esté en estado 'Programada'" });

                return Ok(new { mensaje = "Cita completada exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }

        // PUT: api/Cita/5/cancelar
        [HttpPut("{id}/cancelar")]
        public async Task<IActionResult> CancelarCita(int id, [FromBody] string motivoCancelacion = "")
        {
            try
            {
                var resultado = await _citaServicio.CancelarCitaAsync(id, motivoCancelacion);

                if (!resultado)
                    return BadRequest(new { mensaje = "No se pudo cancelar la cita. Verifique que la cita exista y esté en estado 'Programada'" });

                return Ok(new { mensaje = "Cita cancelada exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = "Error interno del servidor", detalle = ex.Message });
            }
        }
    }
}