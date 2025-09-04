using System;
using System.Collections.Generic;
using LojaOnline.Domain.Common;
using LojaOnline.Domain.Utils;


namespace LojaOnline.Domain.Entities
{
    public class Cliente : EntityBase
    {
        public string Nome { get; private set; }
        public string Email { get; private set; }
        public string Endereco { get; private set; }
        public string Telefone { get; private set; }
        public DateTime DataCadastro { get; private set; }
        public bool Ativo { get; private set; }

        private readonly List<Venda> _vendas;
        public IReadOnlyCollection<Venda> Vendas => _vendas.AsReadOnly();

        public Cliente(string nome, string email, string endereco, string telefone)
        {
            Nome = nome;
            Email = email;
            Endereco = endereco;
            Telefone = telefone;
            DataCadastro = DateTime.UtcNow;
            Ativo = true;
            _vendas = new List<Venda>();

            Validar();
        }

        public void Desativar()
        {
            Ativo = false;
        }

        public void Ativar()
        {
            Ativo = true;
        }

        private void Validar()
        {
            Validacoes.ValidarSeVazio(Nome, "O nome do cliente é obrigatório.");
            Validacoes.ValidarEmail(Email, "Email inválido.");
            Validacoes.ValidarSeVazio(Endereco, "O endereço é obrigatório.");
            Validacoes.ValidarSeVazio(Telefone, "O telefone é obrigatório.");
        }
    }
}