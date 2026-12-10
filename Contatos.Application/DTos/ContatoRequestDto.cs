namespace SenacStore.Application.DTOs
{
    public class ContatoRequestDto
    {
        public string Nome { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string? Email { get; set; }
    }
}
