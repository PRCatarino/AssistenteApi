using AssinanteApi.Domain.Models;
using AssinanteApi.DTOs;
using AssinanteApi.Services;
using System;
using System.Collections.Generic;
using System.Text;
using Xunit;

namespace AssinanteApi.Tests
{
    public class TestesAsssinantes
    {
        [Fact]
        public async Task CriaAssinante_QuandoNomeVazio()
        {
            var request = new AssinanteRequest(
                "",
                "joao@email.com",
                DateTime.UtcNow.AddMonths(-3),
                Planos.Basico,
                29.90m
            );

            var service = new AssinanteService(null!);
            var exception = await Assert.ThrowsAsync<Exception>(() => service.CriaAssinante(request));

            Assert.Equal("Dados inválidos", exception.Message);
        }

        [Fact]
        public async Task CriaAssinante_QuandoEmailVazio()
        {
            var request = new AssinanteRequest(
                "João Silva",
                "",
                DateTime.UtcNow.AddMonths(-3),
                Planos.Basico,
                29.90m
            );

            var service = new AssinanteService(null!);
            var exception = await Assert.ThrowsAsync<Exception>(() => service.CriaAssinante(request));

            Assert.Equal("Dados inválidos", exception.Message);
        }

        [Fact]
        public async Task CriaAssinante_QuandoDadosValidos()
        {
            var request = new AssinanteRequest(
                "João Silva",
                "joao@email.com",
                DateTime.UtcNow.AddMonths(-3),
                Planos.Basico,
                29.90m
            );

            var service = new AssinanteService(null!);
            var exception = await Assert.ThrowsAsync<NullReferenceException>(() => service.CriaAssinante(request));

            Assert.NotNull(exception);
        }
        [Fact]
        public async Task BuscaAssinante_QuandoNaoEncontrado()
        {
            var service = new AssinanteService(null!);
            var exception = await Assert.ThrowsAsync<NullReferenceException>(() => service.BuscaAssinante(999));

            Assert.NotNull(exception);
        }
        [Fact]
        public async Task AtualizaAssinante_QuandoNaoEncontrado()
        {
            var request = new AssinanteRequest(
                "João Silva",
                "joao@email.com",
                DateTime.UtcNow.AddMonths(-3),
                Planos.Basico,
                29.90m
            );

            var service = new AssinanteService(null!);
            var exception = await Assert.ThrowsAsync<NullReferenceException>(() => service.AtualizaAssinante(999, request));

            Assert.NotNull(exception);
        }
        [Fact]
        public async Task DesativaAssinante_QuandoNaoEncontrado()
        {
            var service = new AssinanteService(null!);
            var exception = await Assert.ThrowsAsync<NullReferenceException>(() => service.DesativaAssinante(999));

            Assert.NotNull(exception);
        }
        [Fact]
        public async Task DeletaAssinante_QuandoNaoEncontrado()
        {
            var service = new AssinanteService(null!);
            var exception = await Assert.ThrowsAsync<NullReferenceException>(() => service.DeletaAssinante(999));

            Assert.NotNull(exception);
        }
        [Fact]
        public async Task CriaAssinante_DeveThrow_QuandoEmailInvalido()
        {
            var request = new AssinanteRequest(
                "João Silva",
                "emailinvalido",
                DateTime.UtcNow.AddMonths(-3),
                Planos.Basico,
                29.90m
            );

            var service = new AssinanteService(null!);
            var exception = await Assert.ThrowsAsync<Exception>(() => service.CriaAssinante(request));
            Assert.Equal("E-mail inválido.", exception.Message);
        }

        [Fact]
        public async Task CriaAssinante_DeveThrow_QuandoDataFutura()
        {
            var request = new AssinanteRequest(
                "João Silva",
                "joao@email.com",
                DateTime.UtcNow.AddDays(1),
                Planos.Basico,
                29.90m
            );

            var service = new AssinanteService(null!);
            var exception = await Assert.ThrowsAsync<Exception>(() => service.CriaAssinante(request));
            Assert.Equal("A data de início não pode ser maior que a data atual.", exception.Message);
        }

        [Fact]
        public async Task CriaAssinante_DeveThrow_QuandoValorZero()
        {
            var request = new AssinanteRequest(
                "João Silva",
                "joao@email.com",
                DateTime.UtcNow.AddMonths(-3),
                Planos.Basico,
                0m
            );

            var service = new AssinanteService(null!);
            var exception = await Assert.ThrowsAsync<Exception>(() => service.CriaAssinante(request));
            Assert.Equal("O valor mensal deve ser maior que zero.", exception.Message);
        }

        [Fact]
        public async Task CriaAssinante_DeveThrow_QuandoTempoAssinaturaZero()
        {
            var request = new AssinanteRequest(
                "João Silva",
                "joao@email.com",
                DateTime.UtcNow,
                Planos.Basico,
                29.90m
            );

            var service = new AssinanteService(null!);
            var exception = await Assert.ThrowsAsync<Exception>(() => service.CriaAssinante(request));
            Assert.Equal("O tempo de assinatura não pode ser zero.", exception.Message);
        }
    }
}
