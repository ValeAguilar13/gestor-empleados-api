namespace MiWebAPI.Models
{
    public class USUARIO
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Contrasena { get; set; } = string.Empty;
        public DateTime? FechaUltimaModificacion { get; set; }
    }
}