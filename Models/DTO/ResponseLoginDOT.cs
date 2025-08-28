namespace FrontMVC.Models.DTO
{
    public class ResponseLoginDTO
    {
        public bool IsSuccess { get; set; }
        public UsuarioDTO? User { get; set; }
    }
}