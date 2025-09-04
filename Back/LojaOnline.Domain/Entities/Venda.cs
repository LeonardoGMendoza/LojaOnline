// LojaOnline.Domain/Entities/Venda.cs
using LojaOnline.Domain.Common;
using System;
using System.Collections.Generic;

namespace LojaOnline.Domain.Entities
{
    public class Venda : EntityBase
    {
        public Guid ClienteId { get; private set; }
        public Cliente Cliente { get; private set; }
        public DateTime DataVenda { get; private set; }
        public decimal ValorTotal { get; private set; }
        public StatusVenda Status { get; private set; }

        private readonly List<ItemVenda> _itens;
        public IReadOnlyCollection<ItemVenda> Itens => _itens.AsReadOnly();

        public Venda(Guid clienteId)
        {
            ClienteId = clienteId;
            DataVenda = DateTime.UtcNow;
            Status = StatusVenda.Pendente;
            _itens = new List<ItemVenda>();
        }

        public void AdicionarItem(ItemVenda item)
        {
            _itens.Add(item);
            CalcularValorTotal();
        }

        private void CalcularValorTotal()
        {
            ValorTotal = 0;
            foreach (var item in _itens)
            {
                ValorTotal += item.Quantidade * item.PrecoUnitario;
            }
        }

        public void Finalizar()
        {
            Status = StatusVenda.Finalizada;
        }

        public void Cancelar()
        {
            Status = StatusVenda.Cancelada;
        }
    }

    public enum StatusVenda
    {
        Pendente = 1,
        Finalizada = 2,
        Cancelada = 3
    }
}