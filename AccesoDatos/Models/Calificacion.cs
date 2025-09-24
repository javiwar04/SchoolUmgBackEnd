using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AccesoDatos.Models;

public class Calificacion
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Descripcion { get; set; } = null!;

    [Range(0, 10)]
    [Column(TypeName = "decimal(4,2)")]
    public decimal Nota { get; set; }          // ← decimal, igual que SQL

    [Range(0, 100)]
    [Column(TypeName = "decimal(5,2)")]
    public decimal Porcentaje { get; set; }    // ← decimal, igual que SQL

    public int MatriculaId { get; set; }
    public virtual Matricula? Matricula { get; set; }
}