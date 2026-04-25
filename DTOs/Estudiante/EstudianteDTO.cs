namespace LAB5_Albieri.DTOs.Estudiante;

public class EstudianteDTO
{
    public int? IdEstudiante { get; set; } // opcional (GET lo usa, POST no)
    public string Nombre { get; set; } = null!;
    public int Edad { get; set; }
    public string? Direccion { get; set; }
    public string? Telefono { get; set; }
    public string? Correo { get; set; }
}