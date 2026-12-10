// Arquivo: Contatos.Domain\Entities\Contato.cs
// Propósito: a entidade Contato — o que é um contato para o sistema.

namespace Contatos.Domain.Entities;

public class Contato
{
    public int Id { get; set; }                                // A API usa número como ID
    public string Nome { get; set; } = string.Empty;           // Obrigatório
    public string Telefone { get; set; } = string.Empty;       // Obrigatório e único
    public string? Email { get; set; }                         // Opcional (pode ser null)
}
