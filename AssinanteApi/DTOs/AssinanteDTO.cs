using AssinanteApi.Domain.Models;

namespace AssinanteApi.DTOs
{
    public record AssinanteRequest(string NomeCompleto, string Email, DateTime DataInicioAssinatura, Planos Plano, decimal ValorMensal);
    public record AssinanteResponse(int Id, string NomeCompleto, string Email, DateTime DataInicioAssinatura, Planos Plano, decimal ValorMensal, bool Ativo, int TempoAssinaturaEmMeses);
}
