using Microsoft.AspNetCore.Mvc;
using AccesoDatos.Operaciones;
using Microsoft.AspNetCore.Http;
using System;
using System.Linq;

namespace WebApi.Controllers
{
    [Route("api")]
    [ApiController]
    public class GraficasController : ControllerBase
    {
        private readonly AlumnosPorAsignaturaDAO alumnosPorAsignaturaDAO = new AlumnosPorAsignaturaDAO();
        private readonly DistribucionCalificacionesDAO distribucionDAO = new DistribucionCalificacionesDAO();

        // GET api/getAlumnosPorAsignatura
        [HttpGet("getAlumnosPorAsignatura")]
        public IActionResult GetAlumnosPorAsignatura()
        {
            try
            {
                var result = alumnosPorAsignaturaDAO.ObtenerTodos();
                if (result == null || result.Count == 0)
                    return NotFound("No se encontraron datos de alumnos por asignatura.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error interno del servidor: {ex.Message}");
            }
        }

        // GET api/getDistribucionCalificaciones
        [HttpGet("getDistribucionCalificaciones")]
        public IActionResult GetDistribucionCalificaciones()
        {
            try
            {
                var datos = distribucionDAO.ObtenerTodos();

                if (datos == null || !datos.Any())
                    return NotFound("No se encontraron calificaciones.");

                
                var distribucion = new
                {
                    A = datos.Count(d => d.NotaFinal >= 9 && d.NotaFinal <= 10),
                    B = datos.Count(d => d.NotaFinal >= 8 && d.NotaFinal < 9),
                    C = datos.Count(d => d.NotaFinal >= 7 && d.NotaFinal < 8),
                    D = datos.Count(d => d.NotaFinal >= 6 && d.NotaFinal < 7),
                    F = datos.Count(d => d.NotaFinal < 6)
                };

                return Ok(distribucion);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error interno: {ex.Message}");
            }
        }
    }
}
