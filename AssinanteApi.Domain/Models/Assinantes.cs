using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Text;

namespace AssinanteApi.Domain.Models
{
    public class Assinantes
    {
        public int Id { get; set; }
        public string NomeCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime DataInicioAssinatura { get; set; }
        public Planos Plano { get; set; }
        public Decimal ValorMensalAssinatura { get; set; }
        public bool StatusAssinatura { get; set; } = true;
        public int TempoAssinaturaEmMeses => ((DateTime.UtcNow.Year - DataInicioAssinatura.Year) * 12) + DateTime.UtcNow.Month - DataInicioAssinatura.Month;

    }
}
