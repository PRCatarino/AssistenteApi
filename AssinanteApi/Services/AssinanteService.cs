using AssinanteApi.Data;
using AssinanteApi.DTOs;
using AssinanteApi.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Diagnostics;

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
            if (string.IsNullOrWhiteSpace(assinanteRequest.NomeCompleto) || string.IsNullOrWhiteSpace(assinanteRequest.Email))
            {
                throw new Exception("Dados inválidos");
            }

            var emailExiste = await _context.Assinantes.AnyAsync(a => a.Email == assinanteRequest.Email);
            if (emailExiste)
            {
                throw new Exception("Já existe um assinante com esse e-mail.");
            }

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
            {

                throw new Exception("Assinante não encontrado.");
            }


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