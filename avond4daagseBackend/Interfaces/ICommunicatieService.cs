using Avond4DaagseBackend.DTOs;

namespace Avond4DaagseBackend.Interfaces;

public interface ICommunicatieService
{
    Task<CommunicatieResponse> VerstuurBerichtAsync(
        CommunicatieRequest request
    );

    Task<List<CommunicatieGeschiedenisResponse>>
        GetGeschiedenisAsync();
}