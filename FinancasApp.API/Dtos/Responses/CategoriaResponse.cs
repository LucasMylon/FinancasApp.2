namespace FinancasApp.API.Dtos.Responses
{
    public record CategoriaResponse(
         Guid id,
         string nome,
         string descricao
        );
}
