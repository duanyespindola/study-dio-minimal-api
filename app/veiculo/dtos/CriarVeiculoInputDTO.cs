using System.ComponentModel.DataAnnotations;

namespace MinimalApi.Veiculo;

public record CriarVeiculoInputDTO
{
    public string Nome { get; set; } = default!;

    public string Marca { get; set; } = default!;

    public int Ano { get; set; } = default!;

}