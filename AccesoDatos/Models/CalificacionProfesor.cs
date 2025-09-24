namespace AccesoDatos.Models
{
    public class CalificacionProfesor
    {
        public int Id { get; set; }
        public string Descripcion { get; set; } = null!;
        public decimal Nota { get; set; }        // ← usa decimal
        public decimal Porcentaje { get; set; }  // ← usa decimal
        public int MatriculaId { get; set; }
        public string AlumnoDni { get; set; } = null!;
        public string AlumnoNombre { get; set; } = null!;
    }
}