using AccesoDatos.Models;
using AccesoDatos.Operaciones;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace WebApi.Controllers
{
    [Route("api")]
    [ApiController]
    public class CalificacionController : ControllerBase
    {
        // Instancia interna del DAO para interactuar con la base de datos
        private readonly CalificacionDAO _calificacionDAO = new CalificacionDAO();

        // Obtiene todas las calificaciones de una matrícula específica.
        [HttpGet("getCalificacionId/{idMatricula}")]
        public ActionResult<List<Calificacion>> getCalificacionId(int idMatricula)
        {
            try
            {
                var calificaciones = _calificacionDAO.SeleccionarPorMatricula(idMatricula);
                if (calificaciones == null || calificaciones.Count == 0)
                    return NotFound($"No se encontraron calificaciones para la matrícula {idMatricula}");
                return Ok(calificaciones);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.ToString()); // para ver stacktrace completo
            }
        }

        // Inserta una nueva calificación y devuelve un CalificacionProfesor completo.
        [HttpPost("insertCalificacion")]
        public ActionResult<CalificacionProfesor> insertCalificacion([FromBody] Calificacion calificacion)
        {
            if (calificacion == null)
                return BadRequest("La calificación es obligatoria.");

            try
            {
                // Insertar la calificación
                var nueva = _calificacionDAO.AgregarCalificacion(calificacion);

                // Recuperar como CalificacionProfesor (con alumno y profesor)
                var conAlumno = _calificacionDAO.SeleccionarPorProfesor(
                    nueva.Matricula.Asignatura.ProfesorNavigation.Usuario
                ).FirstOrDefault(c => c.Id == nueva.Id);

                if (conAlumno == null)
                {
                    return StatusCode(500, "Error: la calificación se guardó, pero no se pudo mapear al profesor.");
                }

                return Ok(conAlumno);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        // Actualiza una calificación existente.
        [HttpPut("actualizarCalificacion/{id}")]
        public ActionResult<Calificacion> actualizarCalificacion(int id, [FromBody] Calificacion calificacion)
        {
            if (calificacion == null)
                return BadRequest("La calificación es obligatoria.");

            calificacion.Id = id; // Asegurarse de que la calificación tenga el ID correcto

            try
            {
                var actualizado = _calificacionDAO.ActualizarCalificacion(calificacion);
                if (actualizado == null)
                    return NotFound($"No existe la calificación con ID {id}");

                return Ok(actualizado);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno: {ex.Message}");
            }
        }

        // Elimina una calificación por su ID.
        [HttpDelete("eliminarCalificacion/{id}")]
        public IActionResult eliminarCalificacion(int id)
        {
            var eliminado = _calificacionDAO.EliminarCalificacion(id);

            if (!eliminado)
                return NotFound($"No existe la calificación con ID {id}");

            return NoContent(); // Eliminación exitosa
        }

        // Obtiene calificaciones de un profesor según su usuario.
        [HttpGet("calificaciones/profesor/{usuario}")]
        public ActionResult<List<CalificacionProfesor>> GetPorProfesor(string usuario)
        {
            var calificaciones = _calificacionDAO.SeleccionarPorProfesor(usuario);
            return Ok(calificaciones ?? new List<CalificacionProfesor>());
        }
    }
}
