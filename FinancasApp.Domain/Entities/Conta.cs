using FinancasApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinancasApp.Domain.Entities
{
    public class Conta : BaseEntity
    {
        public string Nome { get; set; } = string.Empty;
        public DateTime Data { get; set; }
        public double Valor { get; set; }
        public TipoConta Tipo { get; set; }
        public bool Pago { get; set; }
        public Guid CategoriaId { get; set; }
        public Categoria? Categoria { get; set; } 
        
    }
}
