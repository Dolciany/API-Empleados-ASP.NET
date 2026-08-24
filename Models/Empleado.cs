namespace Parcial1.Models
{
    public class Empleado
    {
        public int Id { get; set; }

        public string Dpi { get; set; } = string.Empty;

        public string NombreCompleto { get; set; } = string.Empty;

        public DateTime FechaNacimiento { get; set; }

        public DateTime FechaContratacion { get; set; }

        public string Correo { get; set; } = string.Empty;

        public string Telefono { get; set; } = string.Empty;

        public string Puesto { get; set; } = string.Empty;
    }
}
