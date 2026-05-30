namespace FinancasApp.API.Dtos.Responses
{
    public record ContaResponse(
        Guid id,
        string nome,
        DateOnly data,
        double valor,
        int tipo,
        bool pago,
        CategoriaResponse categoria
        );
     
   
}
