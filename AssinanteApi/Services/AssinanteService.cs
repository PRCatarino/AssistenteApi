using AssinanteApi.Data;
using AssinanteApi.Domain.Models;
using AssinanteApi.DTOs;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace AssinanteApi.Services
{
    public class AssinanteService(AssinantesContext _context)
    {
        public async Task<List<AssinanteResponse>> BuscaTodosAssinante()
        {
            return await _context.Assinantes
                .Where(a => a.StatusAssinatura)
                .Select(a => new AssinanteResponse(
                    a.Id,
                    a.NomeCompleto,
                    a.Email,
                    a.DataInicioAssinatura,
                    a.Plano,
                    a.ValorMensalAssinatura,
                    a.StatusAssinatura,
                    a.TempoAssinaturaEmMeses))
                .ToListAsync();
        }
        public async Task<AssinanteResponse> BuscaAssinante(int id)
        {
            var assinante = await _context.Assinantes.FindAsync(id);

            if (assinante is null || !assinante.StatusAssinatura)
            {
                throw new Exception("Assinante não encontrado.");
            }

            return new AssinanteResponse(
                assinante.Id,
                assinante.NomeCompleto,
                assinante.Email,
                assinante.DataInicioAssinatura,
                assinante.Plano,
                assinante.ValorMensalAssinatura,
                assinante.StatusAssinatura,
                assinante.TempoAssinaturaEmMeses);
        }
        public async Task<AssinanteResponse> CriaAssinante(AssinanteRequest assinanteRequest)
        {
            if (string.IsNullOrWhiteSpace(assinanteRequest.NomeCompleto))
                throw new Exception("Nome completo é obrigatório.");

            if (string.IsNullOrWhiteSpace(assinanteRequest.Email) ||
                !Regex.IsMatch(assinanteRequest.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new Exception("E-mail inválido.");

            if (assinanteRequest.DataInicioAssinatura > DateTime.UtcNow)
                throw new Exception("A data de início não pode ser maior que a data atual.");

            if (assinanteRequest.ValorMensal <= 0)
                throw new Exception("O valor mensal deve ser maior que zero.");

            var hoje = DateTime.UtcNow.Date;
            var dataInicio = assinanteRequest.DataInicioAssinatura.Date;

            var meses = ((hoje.Year - dataInicio.Year) * 12) + hoje.Month - dataInicio.Month;

            if (meses < 0)
                throw new Exception("A data de início da assinatura não pode ser maior que a data atual.");

            var emailExiste = await _context.Assinantes.AnyAsync(a => a.Email == assinanteRequest.Email);
            if (emailExiste)
                throw new Exception("Já existe um assinante com esse e-mail.");

            var assinante = new Assinantes
            {
                NomeCompleto = assinanteRequest.NomeCompleto,
                Email = assinanteRequest.Email,
                DataInicioAssinatura = assinanteRequest.DataInicioAssinatura,
                Plano = assinanteRequest.Plano,
                ValorMensalAssinatura = assinanteRequest.ValorMensal
            };

            _context.Assinantes.Add(assinante);
            await _context.SaveChangesAsync();

            return new AssinanteResponse(
                assinante.Id,
                assinante.NomeCompleto,
                assinante.Email,
                assinante.DataInicioAssinatura,
                assinante.Plano,
                assinante.ValorMensalAssinatura,
                assinante.StatusAssinatura,
                assinante.TempoAssinaturaEmMeses);
        }
        public async Task<AssinanteResponse> AtualizaAssinante(int id, AssinanteRequest assinanteRequest)
        {
            var assinante = await _context.Assinantes.FindAsync(id);
            if (assinante is null || !assinante.StatusAssinatura)
                throw new Exception("Assinante não encontrado.");

            if (string.IsNullOrWhiteSpace(assinanteRequest.NomeCompleto))
                throw new Exception("Nome completo é obrigatório.");

            if (string.IsNullOrWhiteSpace(assinanteRequest.Email) ||
                !Regex.IsMatch(assinanteRequest.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new Exception("E-mail inválido.");

            if (assinanteRequest.DataInicioAssinatura > DateTime.UtcNow)
                throw new Exception("A data de início não pode ser maior que a data atual.");

            if (assinanteRequest.ValorMensal <= 0)
                throw new Exception("O valor mensal deve ser maior que zero.");

            var meses = ((DateTime.UtcNow.Year - assinanteRequest.DataInicioAssinatura.Year) * 12)
                        + DateTime.UtcNow.Month - assinanteRequest.DataInicioAssinatura.Month;
            if (meses == 0)
                throw new Exception("O tempo de assinatura não pode ser zero.");

            var emailExiste = await _context.Assinantes
                .AnyAsync(a => a.Email == assinanteRequest.Email && a.Id != id);
            if (emailExiste)
                throw new Exception("Já existe um assinante com esse e-mail.");

            assinante.NomeCompleto = assinanteRequest.NomeCompleto;
            assinante.Email = assinanteRequest.Email;
            assinante.DataInicioAssinatura = assinanteRequest.DataInicioAssinatura;
            assinante.Plano = assinanteRequest.Plano;
            assinante.ValorMensalAssinatura = assinanteRequest.ValorMensal;

            await _context.SaveChangesAsync();

            return new AssinanteResponse(
                assinante.Id,
                assinante.NomeCompleto,
                assinante.Email,
                assinante.DataInicioAssinatura,
                assinante.Plano,
                assinante.ValorMensalAssinatura,
                assinante.StatusAssinatura,
                assinante.TempoAssinaturaEmMeses);
        }
        public async Task DesativaAssinante(int id)
        {
            var assinante = await _context.Assinantes.FindAsync(id);
            if(assinante == null || !assinante.StatusAssinatura)
            {
                throw new Exception("Assinante não encontrado ou Inativo.");
            }
            assinante.StatusAssinatura = false;
            await _context.SaveChangesAsync();
        }
        public async Task DeletaAssinante(int id)
        {
            var assinante = await _context.Assinantes.FindAsync(id);

            if (assinante is null)
            {
                throw new Exception("Assinante não encontrado.");
            }

            _context.Assinantes.Remove(assinante);
            await _context.SaveChangesAsync();
        }
    }
}