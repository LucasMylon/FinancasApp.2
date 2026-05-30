using System;
using System.Collections.Generic;
using System.Text;

namespace FinancasApp.Domain.Entities
{
    public class Categoria : BaseEntity
    {
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public ICollection<Conta>? Contas { get; set; } 
    }
}
