namespace FrontMVC.Models.DTO
{
    public class UsuarioDTO
    {
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public string? Correo { get; set; }
        public string? Contrasena { get; set; }
        public string? Telefono { get; set; }
        public int RolId { get; set; }
        public Rol? RolUser { get; set; }
    }
}