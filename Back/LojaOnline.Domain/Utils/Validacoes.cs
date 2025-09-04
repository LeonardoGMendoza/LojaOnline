// LojaOnline.Domain/Utils/Validacoes.cs
using LojaOnline.Domain.Exceptions;
using System;
using System.Text.RegularExpressions;

namespace LojaOnline.Domain.Utils
{
    public static class Validacoes
    {
        // Métodos que você já tinha
        public static void ValidarSeVazio(string valor, string mensagemErro)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new DomainException(mensagemErro);
        }

        public static void ValidarEmail(string email, string mensagemErro)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException(mensagemErro);

            var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!regex.IsMatch(email))
                throw new DomainException(mensagemErro);
        }

        public static void ValidarSeNulo(object objeto, string mensagemErro)
        {
            if (objeto == null)
                throw new DomainException(mensagemErro);
        }

        // ✅ NOVOS MÉTODOS QUE VOCÊ PRECISA:

        public static void ValidarSeMenorIgualZero(decimal valor, string mensagemErro)
        {
            if (valor <= 0)
                throw new DomainException(mensagemErro);
        }

        public static void ValidarSeMenorIgualZero(int valor, string mensagemErro)
        {
            if (valor <= 0)
                throw new DomainException(mensagemErro);
        }

        public static void ValidarSeMenorQueZero(decimal valor, string mensagemErro)
        {
            if (valor < 0)
                throw new DomainException(mensagemErro);
        }

        public static void ValidarSeMenorQueZero(int valor, string mensagemErro)
        {
            if (valor < 0)
                throw new DomainException(mensagemErro);
        }

        public static void ValidarMinimoMaximo(int valor, int minimo, int maximo, string mensagemErro)
        {
            if (valor < minimo || valor > maximo)
                throw new DomainException(mensagemErro);
        }

        public static void ValidarMinimoMaximo(decimal valor, decimal minimo, decimal maximo, string mensagemErro)
        {
            if (valor < minimo || valor > maximo)
                throw new DomainException(mensagemErro);
        }
    }
}